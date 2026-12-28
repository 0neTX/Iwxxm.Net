using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.GeoJson.Features;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Infrastructure.Mapping;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>
    /// Writes an RFC 7946 <c>FeatureCollection</c>. The builders produce the feature entries; this class binds them to the
    /// public DTOs of the contract (properties per <c>featureType</c>, geometry, metadata) and builds the DTOs. The
    /// DTOs decide the members, their order and their types; the text format is decided by <see cref="GeoJsonSerializer"/>.
    /// </summary>
    internal static class GeoJsonFeatureCollectionWriter
    {
        /// <summary>Builds the typed collection of a document; the exporter serializes it.</summary>
        public static GeoJsonFeatureCollectionDto Build(IwxxmDocument document, IReadOnlyList<GeoJsonFeature> features, GeoJsonExportOptions options)
        {
            GeoJsonBoundingBox bbox = GeoJsonBoundingBox.Of(features);
            return new GeoJsonFeatureCollectionDto
            {
                BoundingBox = options.IncludeBoundingBox && bbox.HasCoordinates
                    ? new[] { bbox.MinLon, bbox.MinLat, bbox.MaxLon, bbox.MaxLat }
                    : null,
                Metadata = MetadataOf(document),
                Features = features.Select(FeatureOf).ToArray(),
            };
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
            // A SIGWX chart states its vertical extent even when it has no feature (a NO DATA chart), so it is part of the metadata.
            var sigwx = document as Sigwx;
            VerticalLimitParts lower = VerticalLimitParts.Of(sigwx?.LowerLimit);
            VerticalLimitParts upper = VerticalLimitParts.Of(sigwx?.UpperLimit);

            // Branch-specific metadata of the closed document hierarchy (two-way refinement, not a report-type dispatch):
            // only reports carry supplementary usage text, only bulletins carry an identifier and a report count.
            var bulletin = document as MeteorologicalBulletin;
            return new MetadataProperties
            {
                Id = document.Id,
                ReportType = document.ReportType.ToString(),
                IssueTimeUtc = document.IssueTimeUtc,
                ReportStatus = ReportMetadataCodes.ToCode(document.ReportStatus),
                PermissibleUsage = ReportMetadataCodes.ToCode(document.PermissibleUsage),
                PermissibleUsageReason = document.PermissibleUsageReason.HasValue
                    ? ReportMetadataCodes.ToCode(document.PermissibleUsageReason.Value)
                    : null,
                PermissibleUsageSupplementary = (document as IwxxmReport)?.PermissibleUsageSupplementary,
                BulletinIdentifier = bulletin?.BulletinIdentifier,
                ReportCount = bulletin?.Reports.Count,
                LowerElevation = lower.Value,
                LowerElevationUom = lower.Uom,
                LowerElevationReference = lower.Reference,
                LowerElevationSpecialValue = lower.SpecialValue,
                LowerElevationNilReason = lower.NilReason,
                LowerElevationFlightLevel = lower.FlightLevel,
                UpperElevation = upper.Value,
                UpperElevationUom = upper.Uom,
                UpperElevationReference = upper.Reference,
                UpperElevationSpecialValue = upper.SpecialValue,
                UpperElevationNilReason = upper.NilReason,
                UpperElevationFlightLevel = upper.FlightLevel,
                SigwxReports = bulletin == null ? null : SigwxSummaries(bulletin),
            };
        }

        /// <summary>
        /// For a bulletin that contains SIGWX charts (a bulletin has no vertical extent of its own), one summary per chart:
        /// its identifier, validity period and vertical bounds (<c>boundingVolume/ElevatedEnvelope</c> or the compact
        /// <c>lowerLimit</c> / <c>upperLimit</c>, as reported). Null when the bulletin has no SIGWX chart.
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

                VerticalLimitParts lower = VerticalLimitParts.Of(sigwx.LowerLimit);
                VerticalLimitParts upper = VerticalLimitParts.Of(sigwx.UpperLimit);
                summaries.Add(new SigwxReportMetadata
                {
                    Id = sigwx.Id,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc,
                    LowerElevation = lower.Value,
                    LowerElevationUom = lower.Uom,
                    LowerElevationReference = lower.Reference,
                    LowerElevationSpecialValue = lower.SpecialValue,
                    LowerElevationNilReason = lower.NilReason,
                    LowerElevationFlightLevel = lower.FlightLevel,
                    UpperElevation = upper.Value,
                    UpperElevationUom = upper.Uom,
                    UpperElevationReference = upper.Reference,
                    UpperElevationSpecialValue = upper.SpecialValue,
                    UpperElevationNilReason = upper.NilReason,
                    UpperElevationFlightLevel = upper.FlightLevel,
                });
            }

            return summaries.Count == 0 ? null : summaries.ToArray();
        }
    }
}
