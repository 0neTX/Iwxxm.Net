using System;
using System.Collections.Generic;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>
    /// Reads the data a GeoPackage is written from out of an IWXXM document. The features are not rebuilt here: they come
    /// from the typed feature collection of the core (<see cref="IwxxmGeoJsonExporter.ToFeatureCollection"/>), so a GeoPackage
    /// row carries the same properties and the same (antimeridian-split) geometry as the GeoJSON feature of the same document.
    /// </summary>
    internal static class GeoPackageFeatureSource
    {
        /// <summary>Reads the document-level information, the report records and the features of <paramref name="document"/>.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public static GeoPackageDocumentModel Read(IwxxmDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            var bulletin = document as MeteorologicalBulletin;
            // The GeoJSON exporter omits a blank bulletin identifier; the tables do the same.
            string? bulletinIdentifier = string.IsNullOrWhiteSpace(bulletin?.BulletinIdentifier) ? null : bulletin!.BulletinIdentifier;

            Result<GeoJsonFeatureCollectionDto> collected = IwxxmGeoJsonExporter.ToFeatureCollection(document);
            if (!collected.IsSuccess)
                throw new InvalidOperationException("The features of the document could not be built: " + string.Join(" | ", collected.Errors));

            // The vertical bounds of a SIGWX chart come from the metadata member of the collection (the value IwxxmGeoJsonExporter.ToMetadata
            // returns): the root for a standalone chart, one entry per chart of a bulletin, in report order.
            MetadataProperties metadata = collected.Value.Metadata;
            var reports = new List<GeoPackageReportRecord>();
            if (bulletin != null)
            {
                int sigwxIndex = 0;
                foreach (IwxxmReport report in bulletin.Reports)
                {
                    SigwxReportMetadata? chart = report is Sigwx && metadata.SigwxReports != null && sigwxIndex < metadata.SigwxReports.Count
                        ? metadata.SigwxReports[sigwxIndex++]
                        : null;
                    reports.Add(RecordOf(report, bulletinIdentifier, chart == null ? null : GeoPackageElevation.Lower(chart), chart == null ? null : GeoPackageElevation.Upper(chart)));
                }
            }
            else
            {
                bool chartRoot = document is Sigwx;
                reports.Add(RecordOf(document, null, chartRoot ? GeoPackageElevation.Lower(metadata) : null, chartRoot ? GeoPackageElevation.Upper(metadata) : null));
            }

            var features = new List<GeoPackageFeature>(collected.Value.Features.Count);
            foreach (GeoJsonFeatureDto feature in collected.Value.Features)
                features.Add(new GeoPackageFeature(feature, ConvertGeometry(feature.Geometry)));

            return new GeoPackageDocumentModel(document.Id, document.ReportType, bulletinIdentifier, reports, features);
        }

        /// <summary>
        /// Fills the neutral geometry from the geometry DTO of the typed feature collection. The kinds are promoted to the
        /// ones a feature table stores: a <c>Point</c> stays a point, a <c>LineString</c> becomes a
        /// <c>MultiLineString</c> of one member, a <c>Polygon</c> becomes a <c>MultiPolygon</c> of one member and the
        /// <c>Multi*</c> kinds stay as they are. The core emits no other kind (no <c>GeometryCollection</c>). The
        /// coordinates are copied as they are (x = longitude, y = latitude, 2D): the core already applied the RFC 7946
        /// ring orientation, the antimeridian split and the polar caps, so nothing is re-oriented, re-split or re-closed.
        /// </summary>
        /// <returns>The neutral geometry, or <c>null</c> when <paramref name="geometry"/> is <c>null</c> (a feature without geometry).</returns>
        internal static GeoPackageGeometry? ConvertGeometry(GeoJsonGeometryDto? geometry)
        {
            switch (geometry)
            {
                case null:
                    return null;

                case GeoJsonPointGeometryDto point:
                    return GeoPackageGeometry.ForPoint(ConvertPosition(point.Coordinates));

                case GeoJsonLineStringGeometryDto line:
                    return GeoPackageGeometry.ForMultiLineString(new[] { ConvertPositions(line.Coordinates) });

                case GeoJsonMultiLineStringGeometryDto lines:
                    return ConvertLine(lines.Coordinates);

                case GeoJsonPolygonGeometryDto polygon:
                    return ConvertPolygon(new[] { polygon.Coordinates });

                case GeoJsonMultiPolygonGeometryDto polygons:
                    return ConvertPolygon(polygons.Coordinates);

                default:
                    throw new InvalidOperationException($"Unsupported geometry type: {geometry.GetType().Name}.");
            }
        }

        private static GeoPackageGeometry ConvertLine(IReadOnlyList<IReadOnlyList<GeoJsonPosition>> source)
        {
            var lines = new List<IReadOnlyList<GeoPackagePosition>>(source.Count);
            foreach (IReadOnlyList<GeoJsonPosition> line in source)
                lines.Add(ConvertPositions(line));
            return GeoPackageGeometry.ForMultiLineString(lines);
        }

        private static GeoPackageGeometry ConvertPolygon(IReadOnlyList<IReadOnlyList<IReadOnlyList<GeoJsonPosition>>> source)
        {
            var polygons = new List<IReadOnlyList<IReadOnlyList<GeoPackagePosition>>>(source.Count);
            foreach (IReadOnlyList<IReadOnlyList<GeoJsonPosition>> polygon in source)
            {
                var rings = new List<IReadOnlyList<GeoPackagePosition>>(polygon.Count);
                foreach (IReadOnlyList<GeoJsonPosition> ring in polygon)
                    rings.Add(ConvertPositions(ring));
                polygons.Add(rings);
            }

            return GeoPackageGeometry.ForMultiPolygon(polygons);
        }

        private static GeoPackagePosition ConvertPosition(GeoJsonPosition position) => new GeoPackagePosition(position.Lon, position.Lat);

        private static IReadOnlyList<GeoPackagePosition> ConvertPositions(IReadOnlyList<GeoJsonPosition> positions)
        {
            var result = new GeoPackagePosition[positions.Count];
            for (int i = 0; i < result.Length; i++)
                result[i] = ConvertPosition(positions[i]);
            return result;
        }

        private static GeoPackageReportRecord RecordOf(IwxxmDocument report, string? bulletinIdentifier, GeoPackageElevation? lower, GeoPackageElevation? upper)
        {
            (DateTimeOffset? validFrom, DateTimeOffset? validUntil) = ValidityOf(report);
            return new GeoPackageReportRecord(
                report.Id,
                report.ReportType,
                CodeOf(report.ReportStatus),
                CodeOf(report.PermissibleUsage),
                report.PermissibleUsageReason.HasValue ? CodeOf(report.PermissibleUsageReason.Value) : null,
                (report as IwxxmReport)?.PermissibleUsageSupplementary,
                report.IssueTimeUtc,
                validFrom,
                validUntil,
                bulletinIdentifier,
                lower,
                upper);
        }

        // The codes the GeoJSON exporter writes for the status and usage of a report (the metadata of a bulletin member is not exposed).
        // GeoPackageReportCodesTests proves them equal to the metadata of a standalone report for every enum member.
        internal static string CodeOf(ReportStatus status) => status switch
        {
            ReportStatus.Normal => "NORMAL",
            ReportStatus.Amendment => "AMENDMENT",
            ReportStatus.Correction => "CORRECTION",
            _ => status.ToString()
        };

        internal static string CodeOf(PermissibleUsage usage) => usage switch
        {
            PermissibleUsage.Operational => "OPERATIONAL",
            PermissibleUsage.NonOperational => "NON-OPERATIONAL",
            _ => usage.ToString()
        };

        internal static string CodeOf(PermissibleUsageReason reason) => reason switch
        {
            PermissibleUsageReason.Test => "TEST",
            PermissibleUsageReason.Exercise => "EXERCISE",
            _ => reason.ToString()
        };

        /// <summary>
        /// The validity period the domain states for a report, the same values the core GeoJSON writes as <c>validFromUtc</c> and
        /// <c>validUntilUtc</c>: SIGWX, SIGMET, AIRMET and TAF. No other report type has one in the model (their phenomenon, next
        /// advisory and model initialisation times are not validity periods), so no period is made up for them.
        /// </summary>
        private static (DateTimeOffset? From, DateTimeOffset? Until) ValidityOf(IwxxmDocument report)
        {
            switch (report)
            {
                case Sigwx sigwx:
                    return (sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                case Sigmet sigmet:
                    return (sigmet.ValidFromUtc, sigmet.ValidUntilUtc);
                case Airmet airmet:
                    return (airmet.ValidFromUtc, airmet.ValidUntilUtc);
                case Taf taf:
                    return (taf.ValidFromUtc, taf.ValidUntilUtc);
                default:
                    return (null, null);
            }
        }
    }
}
