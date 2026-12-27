using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Infrastructure.Mapping;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>
    /// Writes an RFC 7946 <c>FeatureCollection</c>. The builders produce the feature entries; this class binds them to the
    /// public DTOs of the contract (properties per <c>featureType</c>, geometry, metadata) and serializes the DTOs. The
    /// DTOs decide the members, their order and their types; the text format is decided by <see cref="GeoJsonSerializer"/>.
    /// </summary>
    internal static class GeoJsonFeatureCollectionWriter
    {
        /// <summary>Writes the collection of a document.</summary>
        public static string Write(IwxxmDocument document, IReadOnlyList<GeoJsonFeature> features, GeoJsonExportOptions options)
        {
            GeoJsonBoundingBox bbox = GeoJsonBoundingBox.Of(features);
            var collection = new GeoJsonFeatureCollectionDto
            {
                BoundingBox = options.IncludeBoundingBox && bbox.HasCoordinates
                    ? new[] { bbox.MinLon, bbox.MinLat, bbox.MaxLon, bbox.MaxLat }
                    : null,
                Metadata = MetadataOf(document),
                Features = features.Select(FeatureOf).ToArray(),
            };

            return GeoJsonSerializer.Serialize(collection, options.Indented);
        }

        /// <summary>The properties DTO of a feature, bound from its entries; the entries name the featureType.</summary>
        /// <exception cref="InvalidOperationException">The entries do not name a featureType, or a key is not in its contract.</exception>
        internal static IGeoJsonProperties PropertiesOf(IReadOnlyList<(string Key, object? Value)> entries)
        {
            object? featureType = entries.FirstOrDefault(e => e.Key == "featureType").Value;
            if (!(featureType is string name))
            {
                throw new InvalidOperationException("A GeoJSON feature has no featureType.");
            }

            return (IGeoJsonProperties)GeoJsonPropertyBinder.Bind(GeoJsonPropertyTypes.For(name), entries);
        }

        internal static GeoJsonFeatureDto FeatureOf(GeoJsonFeature feature) => new GeoJsonFeatureDto
        {
            Id = string.IsNullOrWhiteSpace(feature.Id) ? null : feature.Id,
            Geometry = feature.Geometry == null ? null : GeometryOf(feature.Geometry),
            Properties = feature.TypedProperties ?? PropertiesOf(feature.Properties),
        };

        private static GeoJsonGeometryDto GeometryOf(GeoJsonGeometry geometry)
        {
            switch (geometry.Type)
            {
                case GeoJsonGeometryType.Point:
                    return new GeoJsonPointGeometryDto { Coordinates = geometry.Point };
                case GeoJsonGeometryType.LineString:
                    return new GeoJsonLineStringGeometryDto { Coordinates = geometry.Lines![0].ToArray() };
                case GeoJsonGeometryType.MultiLineString:
                    return new GeoJsonMultiLineStringGeometryDto { Coordinates = geometry.Lines!.Select(line => line.ToArray()).ToArray() };
                case GeoJsonGeometryType.Polygon:
                    return new GeoJsonPolygonGeometryDto { Coordinates = Rings(geometry.Polygons![0]) };
                case GeoJsonGeometryType.MultiPolygon:
                    return new GeoJsonMultiPolygonGeometryDto { Coordinates = geometry.Polygons!.Select(Rings).ToArray() };
                default:
                    throw new InvalidOperationException("Unknown GeoJSON geometry type: " + geometry.Type + ".");
            }
        }

        private static GeoJsonPosition[][] Rings(IReadOnlyList<IReadOnlyList<GeoJsonPosition>> rings) =>
            rings.Select(ring => ring.ToArray()).ToArray();

        /// <summary>The metadata of a document: the report identification and, for a bulletin, one entry per SIGWX chart.</summary>
        private static MetadataProperties MetadataOf(IwxxmDocument document)
        {
            var entries = new List<(string Key, object? Value)>
            {
                ("id", document.Id),
                ("reportType", document.ReportType.ToString()),
                ("issueTimeUtc", GeoJsonProperties.FormatInstant(document.IssueTimeUtc)),
                ("reportStatus", ReportMetadataCodes.ToCode(document.ReportStatus)),
                ("permissibleUsage", ReportMetadataCodes.ToCode(document.PermissibleUsage)),
                ("permissibleUsageReason", document.PermissibleUsageReason.HasValue
                    ? ReportMetadataCodes.ToCode(document.PermissibleUsageReason.Value)
                    : null),
            };

            // Branch-specific metadata of the closed document hierarchy (two-way refinement, not a report-type dispatch):
            // only reports carry supplementary usage text, only bulletins carry an identifier and a report count.
            if (document is IwxxmReport report)
            {
                entries.Add(("permissibleUsageSupplementary", report.PermissibleUsageSupplementary));
            }

            if (document is MeteorologicalBulletin bulletin)
            {
                entries.Add(("bulletinIdentifier", bulletin.BulletinIdentifier));
                entries.Add(("reportCount", bulletin.Reports.Count));
            }

            // A SIGWX chart states its vertical extent even when it has no feature (a NO DATA chart), so it is part of the metadata.
            if (document is Sigwx sigwx)
            {
                entries.AddRange(SigwxBounds(sigwx));
            }

            if (document is MeteorologicalBulletin members)
            {
                entries.Add(("sigwxReports", SigwxSummaries(members)));
            }

            return GeoJsonPropertyBinder.Bind<MetadataProperties>(entries);
        }

        /// <summary>
        /// The vertical bounds of a SIGWX chart (<c>boundingVolume/ElevatedEnvelope</c> or the compact <c>lowerLimit</c> /
        /// <c>upperLimit</c>) as reported: <c>lowerElevation</c> and <c>upperElevation</c> with the unit, the vertical reference
        /// (only when reported), and the derived flight level when it applies.
        /// </summary>
        private static List<(string Key, object? Value)> SigwxBounds(Sigwx sigwx)
        {
            var bounds = new List<(string Key, object? Value)>();
            GeoJsonProperties.AddVerticalLimit(bounds, "lowerElevation", sigwx.LowerLimit);
            GeoJsonProperties.AddVerticalLimit(bounds, "upperElevation", sigwx.UpperLimit);
            return bounds;
        }

        /// <summary>
        /// For a bulletin that contains SIGWX charts (a bulletin has no vertical extent of its own), one summary per chart:
        /// its identifier, validity period and vertical bounds. Null when the bulletin has no SIGWX chart.
        /// </summary>
        private static IReadOnlyList<SigwxReportMetadata>? SigwxSummaries(MeteorologicalBulletin bulletin)
        {
            var summaries = new List<SigwxReportMetadata>();
            foreach (IwxxmReport member in bulletin.Reports)
            {
                if (!(member is Sigwx sigwx))
                {
                    continue;
                }

                var entries = new List<(string Key, object? Value)>
                {
                    ("id", sigwx.Id),
                    ("validFromUtc", GeoJsonProperties.FormatInstant(sigwx.ValidFromUtc)),
                    ("validUntilUtc", GeoJsonProperties.FormatInstant(sigwx.ValidUntilUtc)),
                };
                entries.AddRange(SigwxBounds(sigwx));
                summaries.Add(GeoJsonPropertyBinder.Bind<SigwxReportMetadata>(entries));
            }

            return summaries.Count == 0 ? null : summaries.ToArray();
        }
    }
}
