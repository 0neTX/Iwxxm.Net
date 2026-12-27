using System;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    // Typed counterparts of the bag helpers of GeoJsonProperties: each part holds exactly the values the helper put in
    // the (string, object) bag, so a builder can copy them into a typed DTO member by member.

    /// <summary>The report identification every feature carries (the typed <c>CreateBase</c>).</summary>
    internal readonly struct ReportHeader
    {
        private ReportHeader(string reportId, string reportType, DateTimeOffset issueTimeUtc, string? bulletinIdentifier)
        {
            ReportId = reportId;
            ReportType = reportType;
            IssueTimeUtc = issueTimeUtc;
            BulletinIdentifier = bulletinIdentifier;
        }

        public string ReportId { get; }
        public string ReportType { get; }
        public DateTimeOffset IssueTimeUtc { get; }

        /// <summary>The bulletin identifier; <c>null</c> when it is absent or blank.</summary>
        public string? BulletinIdentifier { get; }

        public static ReportHeader Of(IwxxmReport report, string? bulletinId) =>
            new ReportHeader(
                report.Id,
                report.ReportType.ToString(),
                report.IssueTimeUtc,
                string.IsNullOrWhiteSpace(bulletinId) ? null : bulletinId);
    }

    /// <summary>A speed or a length as reported: the value and the UCUM unit, both <c>null</c> when absent (no conversion).</summary>
    internal readonly struct MeasureParts
    {
        private MeasureParts(double? value, string? uom)
        {
            Value = value;
            Uom = uom;
        }

        public double? Value { get; }
        public string? Uom { get; }

        public static MeasureParts Of(Speed? speed) => new MeasureParts(speed?.Amount, speed?.UnitOfMeasure);

        public static MeasureParts Of(Length? length) => new MeasureParts(length?.Amount, length?.UnitOfMeasure);
    }

    /// <summary>A vertical limit as reported (the typed <c>AddVerticalLimit</c>); every member is <c>null</c> when the limit is absent.</summary>
    internal readonly struct VerticalLimitParts
    {
        private VerticalLimitParts(double? value, string? uom, string? reference, string? specialValue, string? nilReason, string? flightLevel)
        {
            Value = value;
            Uom = uom;
            Reference = reference;
            SpecialValue = specialValue;
            NilReason = nilReason;
            FlightLevel = flightLevel;
        }

        public double? Value { get; }
        public string? Uom { get; }
        public string? Reference { get; }
        public string? SpecialValue { get; }
        public string? NilReason { get; }
        public string? FlightLevel { get; }

        public static VerticalLimitParts Of(VerticalLimit? limit)
        {
            if (!limit.HasValue)
                return default;

            VerticalLimit value = limit.Value;
            return new VerticalLimitParts(
                value.Amount,
                value.UnitOfMeasure,
                value.ReferenceCode,
                value.SpecialValueCode,
                value.IsNil ? (GeoJsonProperties.NilReasonText(value.NilReason) ?? "nil") : null,
                value.AsFlightLevel()?.ToString());
        }
    }

    /// <summary>The geometry-derived properties of a feature; a member is <c>null</c> when it does not apply to the geometry.</summary>
    internal readonly struct GeometryParts
    {
        private GeometryParts(int? droppedInteriorRings, double[]? center, double? radius, string? radiusUom, int? circleSegments, int? patchCount)
        {
            DroppedInteriorRings = droppedInteriorRings;
            Center = center;
            Radius = radius;
            RadiusUom = radiusUom;
            CircleSegments = circleSegments;
            PatchCount = patchCount;
        }

        /// <summary>The number of interior rings left out of the geometry; <c>null</c> when none was.</summary>
        public int? DroppedInteriorRings { get; }

        /// <summary><c>[longitude, latitude]</c> of a circle.</summary>
        public double[]? Center { get; }
        public double? Radius { get; }
        public string? RadiusUom { get; }
        public int? CircleSegments { get; }

        /// <summary>The number of patches of a multi-patch surface.</summary>
        public int? PatchCount { get; }

        /// <summary>The parts of a geometry that has no circle and no patches (point, line, polygon, none).</summary>
        public static GeometryParts Of(GeoJsonGeometry? geometry) => new GeometryParts(Dropped(geometry), null, null, null, null, null);

        /// <summary>The parts of one surface: a circle adds its centre, radius and segment count.</summary>
        public static GeometryParts Of(GeoSurface surface, GeoJsonGeometry geometry)
        {
            if (surface is GeoCircle circle)
            {
                return new GeometryParts(
                    Dropped(geometry),
                    new[] { circle.Centre.Lon, circle.Centre.Lat },
                    circle.Radius.Amount,
                    circle.Radius.UnitOfMeasure,
                    GeodesicCircle.SegmentCount,
                    null);
            }

            return Of(geometry);
        }

        /// <summary>The parts of a multi-patch surface.</summary>
        public static GeometryParts OfPatches(int patchCount, GeoJsonGeometry geometry) =>
            new GeometryParts(Dropped(geometry), null, null, null, null, patchCount);

        private static int? Dropped(GeoJsonGeometry? geometry) =>
            geometry != null && geometry.DroppedInteriorRings > 0 ? geometry.DroppedInteriorRings : (int?)null;
    }
}
