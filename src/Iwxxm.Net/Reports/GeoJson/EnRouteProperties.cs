// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType SIGMET_EVOLVING_VOLUME.</summary>
    [GeoJsonSchema("SIGMET_EVOLVING_VOLUME")]
    public sealed class SigmetEvolvingVolumeProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SIGMET_EVOLVING_VOLUME")]
        public string FeatureType { get; set; } = "SIGMET_EVOLVING_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; set; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; set; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; set; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; set; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? PhenomenonTimeUtc { get; set; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; set; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; set; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; set; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; set; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; set; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; set; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; set; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; set; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; set; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; set; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; set; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; set; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; set; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; set; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; set; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType SIGMET_FORECAST_VOLUME.</summary>
    [GeoJsonSchema("SIGMET_FORECAST_VOLUME")]
    public sealed class SigmetForecastVolumeProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SIGMET_FORECAST_VOLUME")]
        public string FeatureType { get; set; } = "SIGMET_FORECAST_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; set; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; set; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; set; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; set; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? PhenomenonTimeUtc { get; set; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; set; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; set; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; set; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; set; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; set; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; set; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; set; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; set; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; set; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; set; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; set; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; set; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; set; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; set; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; set; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType AIRMET_EVOLVING_VOLUME.</summary>
    [GeoJsonSchema("AIRMET_EVOLVING_VOLUME")]
    public sealed class AirmetEvolvingVolumeProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("AIRMET_EVOLVING_VOLUME")]
        public string FeatureType { get; set; } = "AIRMET_EVOLVING_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; set; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; set; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; set; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; set; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? PhenomenonTimeUtc { get; set; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; set; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; set; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; set; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; set; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; set; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; set; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; set; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; set; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; set; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; set; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; set; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; set; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; set; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; set; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; set; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
        [JsonPropertyName("cloudBase"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CloudBase { get; set; }
        [JsonPropertyName("cloudBaseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseUom { get; set; }
        [JsonPropertyName("cloudBaseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseReference { get; set; }
        [JsonPropertyName("cloudBaseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseSpecialValue { get; set; }
        [JsonPropertyName("cloudBaseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseNilReason { get; set; }
        [JsonPropertyName("cloudBaseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseFlightLevel { get; set; }
        [JsonPropertyName("cloudTop"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CloudTop { get; set; }
        [JsonPropertyName("cloudTopUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopUom { get; set; }
        [JsonPropertyName("cloudTopReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopReference { get; set; }
        [JsonPropertyName("cloudTopSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopSpecialValue { get; set; }
        [JsonPropertyName("cloudTopNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopNilReason { get; set; }
        [JsonPropertyName("cloudTopFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopFlightLevel { get; set; }
        [JsonPropertyName("cloudTopAbove"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public bool? CloudTopAbove { get; set; }
        [JsonPropertyName("surfaceVisibility"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceVisibility { get; set; }
        [JsonPropertyName("surfaceVisibilityUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceVisibilityUom { get; set; }
        [JsonPropertyName("surfaceVisibilityCauseUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? SurfaceVisibilityCauseUris { get; set; }
        [JsonPropertyName("surfaceWindDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceWindDirectionDegrees { get; set; }
        [JsonPropertyName("surfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceWindSpeed { get; set; }
        [JsonPropertyName("surfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceWindSpeedUom { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE_CENTRE.</summary>
    [GeoJsonSchema("TROPICAL_CYCLONE_CENTRE")]
    public sealed class TropicalCycloneCentreProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPICAL_CYCLONE_CENTRE")]
        public string FeatureType { get; set; } = "TROPICAL_CYCLONE_CENTRE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; set; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; set; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }
}
