using System;
using System.Collections.Generic;
using System.Text;
using Iwxxm.Net.Infrastructure.Mapping;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>
    /// Writes an RFC 7946 <c>FeatureCollection</c>: optional <c>bbox</c>, report <c>metadata</c> and the features
    /// (geometry in <c>[longitude, latitude]</c> order and non-null properties in insertion order).
    /// </summary>
    internal static class GeoJsonFeatureCollectionWriter
    {
        public static string Write(IwxxmDocument document, IReadOnlyList<GeoJsonFeature> features, GeoJsonExportOptions options) =>
            Write(document, features, options, (sb, indented) => new Utf8GeoJsonWriter(sb, indented));

        /// <summary>
        /// Writes the collection with the writer created by <paramref name="createWriter"/>. The production path uses
        /// <see cref="Utf8GeoJsonWriter"/>; the comparison test runs the reference <see cref="Rfc8259JsonWriter"/> on the same features.
        /// </summary>
        internal static string Write(
            IwxxmDocument document,
            IReadOnlyList<GeoJsonFeature> features,
            GeoJsonExportOptions options,
            Func<StringBuilder, bool, IGeoJsonWriter> createWriter)
        {
            var sb = new StringBuilder(Math.Max(512, features.Count * 256));
            IGeoJsonWriter writer = createWriter(sb, options.Indented);

            writer.BeginObject();
            writer.WriteProperty("type", "FeatureCollection");

            GeoJsonBoundingBox bbox = GeoJsonBoundingBox.Of(features);
            if (options.IncludeBoundingBox && bbox.HasCoordinates)
            {
                writer.WritePropertyName("bbox");
                writer.BeginInlineArray();
                writer.WriteInlineNumber(bbox.MinLon);
                writer.WriteInlineNumber(bbox.MinLat);
                writer.WriteInlineNumber(bbox.MaxLon);
                writer.WriteInlineNumber(bbox.MaxLat);
                writer.EndInlineArray();
            }

            WriteMetadata(writer, document);

            writer.WritePropertyName("features");
            writer.BeginArray();
            for (int i = 0; i < features.Count; i++)
            {
                WriteFeature(writer, features[i]);
            }
            writer.EndArray();
            writer.EndObject();

            writer.Complete();
            return sb.ToString();
        }

        private static void WriteMetadata(IGeoJsonWriter writer, IwxxmDocument document)
        {
            writer.WritePropertyName("metadata");
            writer.BeginObject();
            writer.WriteProperty("id", document.Id);
            writer.WriteProperty("reportType", document.ReportType.ToString());
            writer.WriteProperty("issueTimeUtc", GeoJsonProperties.FormatInstant(document.IssueTimeUtc));
            writer.WriteProperty("reportStatus", ReportMetadataCodes.ToCode(document.ReportStatus));
            writer.WriteProperty("permissibleUsage", ReportMetadataCodes.ToCode(document.PermissibleUsage));
            if (document.PermissibleUsageReason.HasValue)
            {
                writer.WriteProperty("permissibleUsageReason", ReportMetadataCodes.ToCode(document.PermissibleUsageReason.Value));
            }

            // Branch-specific metadata of the closed document hierarchy (two-way refinement, not a report-type dispatch):
            // only reports carry supplementary usage text, only bulletins carry an identifier and a report count.
            if (document is IwxxmReport report && report.PermissibleUsageSupplementary != null)
            {
                writer.WriteProperty("permissibleUsageSupplementary", report.PermissibleUsageSupplementary);
            }

            if (document is MeteorologicalBulletin bulletin)
            {
                writer.WriteProperty("bulletinIdentifier", bulletin.BulletinIdentifier);
                writer.WriteProperty("reportCount", bulletin.Reports.Count);
                WriteSigwxSummaries(writer, bulletin);
            }

            // A SIGWX chart states its vertical extent even when it has no feature (a NO DATA chart), so it is part of the metadata.
            if (document is Sigwx sigwx)
            {
                WritePropertyEntries(writer, SigwxBounds(sigwx));
            }
            writer.EndObject();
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
        /// its identifier, validity period and vertical bounds. Omitted when the bulletin has no SIGWX chart.
        /// </summary>
        private static void WriteSigwxSummaries(IGeoJsonWriter writer, MeteorologicalBulletin bulletin)
        {
            bool opened = false;
            foreach (IwxxmReport member in bulletin.Reports)
            {
                if (!(member is Sigwx sigwx))
                    continue;

                if (!opened)
                {
                    writer.WritePropertyName("sigwxReports");
                    writer.BeginArray();
                    opened = true;
                }

                var summary = new List<(string Key, object? Value)>()
                {
                    ("id", sigwx.Id),
                    ("validFromUtc", GeoJsonProperties.FormatInstant(sigwx.ValidFromUtc)),
                    ("validUntilUtc", GeoJsonProperties.FormatInstant(sigwx.ValidUntilUtc))
                };
                summary.AddRange(SigwxBounds(sigwx));
                WriteProperties(writer, summary);
            }

            if (opened)
            {
                writer.EndArray();
            }
        }

        private static void WriteFeature(IGeoJsonWriter writer, GeoJsonFeature feature)
        {
            writer.BeginObject();
            writer.WriteProperty("type", "Feature");
            if (!string.IsNullOrWhiteSpace(feature.Id))
            {
                writer.WriteProperty("id", feature.Id);
            }

            writer.WritePropertyName("geometry");
            if (feature.Geometry == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                WriteGeometry(writer, feature.Geometry);
            }

            writer.WritePropertyName("properties");
            WriteProperties(writer, feature.Properties);
            writer.EndObject();
        }

        /// <summary>
        /// Writes the <c>properties</c> object of a feature: the entries with a non-null value, in insertion order. Also used
        /// by the GeoPackage add-on, so that both formats carry the same JSON text.
        /// </summary>
        internal static void WriteProperties(IGeoJsonWriter writer, IReadOnlyList<(string Key, object? Value)> properties)
        {
            writer.BeginObject();
            WritePropertyEntries(writer, properties);
            writer.EndObject();
        }

        private static void WritePropertyEntries(IGeoJsonWriter writer, IReadOnlyList<(string Key, object? Value)> properties)
        {
            for (int i = 0; i < properties.Count; i++)
            {
                var prop = properties[i];
                if (prop.Value != null)
                {
                    writer.WriteDynamicProperty(prop.Key, prop.Value);
                }
            }
        }

        private static void WriteGeometry(IGeoJsonWriter writer, GeoJsonGeometry geometry)
        {
            writer.BeginObject();
            writer.WriteProperty("type", geometry.TypeName);
            writer.WritePropertyName("coordinates");
            switch (geometry.Type)
            {
                case GeoJsonGeometryType.Point:
                    writer.WritePosition(geometry.Point);
                    break;
                case GeoJsonGeometryType.LineString:
                    writer.WritePositionSequence(geometry.Lines![0]);
                    break;
                case GeoJsonGeometryType.MultiLineString:
                    writer.BeginArray();
                    foreach (IReadOnlyList<GeoJsonPosition> line in geometry.Lines!)
                    {
                        writer.WritePositionSequenceElement(line);
                    }
                    writer.EndArray();
                    break;
                case GeoJsonGeometryType.Polygon:
                    WriteRings(writer, geometry.Polygons![0]);
                    break;
                case GeoJsonGeometryType.MultiPolygon:
                    writer.BeginArray();
                    foreach (IReadOnlyList<IReadOnlyList<GeoJsonPosition>> polygon in geometry.Polygons!)
                    {
                        writer.BeginArrayElement();
                        WriteRingElements(writer, polygon);
                        writer.EndArray();
                    }
                    writer.EndArray();
                    break;
            }
            writer.EndObject();
        }

        private static void WriteRings(IGeoJsonWriter writer, IReadOnlyList<IReadOnlyList<GeoJsonPosition>> rings)
        {
            writer.BeginArray();
            WriteRingElements(writer, rings);
            writer.EndArray();
        }

        private static void WriteRingElements(IGeoJsonWriter writer, IReadOnlyList<IReadOnlyList<GeoJsonPosition>> rings)
        {
            for (int r = 0; r < rings.Count; r++)
            {
                writer.WritePositionSequenceElement(rings[r]);
            }
        }
    }
}
