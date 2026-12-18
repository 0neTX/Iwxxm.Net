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
        public string FeatureType { get; init; } = "SIGMET_EVOLVING_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; init; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; init; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; init; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; init; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; init; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; init; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; init; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; init; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; init; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; init; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; init; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; init; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; init; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; init; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType SIGMET_FORECAST_VOLUME.</summary>
    [GeoJsonSchema("SIGMET_FORECAST_VOLUME")]
    public sealed class SigmetForecastVolumeProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SIGMET_FORECAST_VOLUME")]
        public string FeatureType { get; init; } = "SIGMET_FORECAST_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; init; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; init; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; init; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; init; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; init; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; init; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; init; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; init; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; init; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; init; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; init; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; init; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; init; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; init; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType AIRMET_EVOLVING_VOLUME.</summary>
    [GeoJsonSchema("AIRMET_EVOLVING_VOLUME")]
    public sealed class AirmetEvolvingVolumeProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("AIRMET_EVOLVING_VOLUME")]
        public string FeatureType { get; init; } = "AIRMET_EVOLVING_VOLUME";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerLimit { get; init; }
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; init; }
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; init; }
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; init; }
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; init; }
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; init; }
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperLimit { get; init; }
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; init; }
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; init; }
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; init; }
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; init; }
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; init; }
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; init; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; init; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
        [JsonPropertyName("cloudBase"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CloudBase { get; init; }
        [JsonPropertyName("cloudBaseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseUom { get; init; }
        [JsonPropertyName("cloudBaseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseReference { get; init; }
        [JsonPropertyName("cloudBaseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseSpecialValue { get; init; }
        [JsonPropertyName("cloudBaseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseNilReason { get; init; }
        [JsonPropertyName("cloudBaseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseFlightLevel { get; init; }
        [JsonPropertyName("cloudTop"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CloudTop { get; init; }
        [JsonPropertyName("cloudTopUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopUom { get; init; }
        [JsonPropertyName("cloudTopReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopReference { get; init; }
        [JsonPropertyName("cloudTopSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopSpecialValue { get; init; }
        [JsonPropertyName("cloudTopNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopNilReason { get; init; }
        [JsonPropertyName("cloudTopFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopFlightLevel { get; init; }
        [JsonPropertyName("cloudTopAbove"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public bool? CloudTopAbove { get; init; }
        [JsonPropertyName("surfaceVisibility"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceVisibility { get; init; }
        [JsonPropertyName("surfaceVisibilityUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceVisibilityUom { get; init; }
        [JsonPropertyName("surfaceVisibilityCauseUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? SurfaceVisibilityCauseUris { get; init; }
        [JsonPropertyName("surfaceWindDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceWindDirectionDegrees { get; init; }
        [JsonPropertyName("surfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SurfaceWindSpeed { get; init; }
        [JsonPropertyName("surfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceWindSpeedUom { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE_CENTRE.</summary>
    [GeoJsonSchema("TROPICAL_CYCLONE_CENTRE")]
    public sealed class TropicalCycloneCentreProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPICAL_CYCLONE_CENTRE")]
        public string FeatureType { get; init; } = "TROPICAL_CYCLONE_CENTRE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
