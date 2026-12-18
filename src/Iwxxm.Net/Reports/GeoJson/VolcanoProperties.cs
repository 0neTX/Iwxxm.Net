// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType VONA_VOLCANO.</summary>
    [GeoJsonSchema("VONA_VOLCANO")]
    public sealed class VonaVolcanoProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("VONA_VOLCANO")]
        public string FeatureType { get; init; } = "VONA_VOLCANO";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; init; }
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        [JsonPropertyName("activityStatus"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ActivityStatus { get; init; }
        [JsonPropertyName("sourceElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SourceElevation { get; init; }
        [JsonPropertyName("sourceElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationUom { get; init; }
        [JsonPropertyName("sourceElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationReference { get; init; }
        [JsonPropertyName("sourceElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationSpecialValue { get; init; }
        [JsonPropertyName("sourceElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationNilReason { get; init; }
        [JsonPropertyName("sourceElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationFlightLevel { get; init; }
        [JsonPropertyName("noticeNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? NoticeNumber { get; init; }
        [JsonPropertyName("currentColourCodeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CurrentColourCodeUri { get; init; }
        [JsonPropertyName("previousColourCodeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PreviousColourCodeUri { get; init; }
        [JsonPropertyName("ashCloudElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? AshCloudElevation { get; init; }
        [JsonPropertyName("ashCloudElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationUom { get; init; }
        [JsonPropertyName("ashCloudElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationReference { get; init; }
        [JsonPropertyName("ashCloudElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationSpecialValue { get; init; }
        [JsonPropertyName("ashCloudElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationNilReason { get; init; }
        [JsonPropertyName("ashCloudElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationFlightLevel { get; init; }
    }

    /// <summary>GeoJSON properties of featureType VOLCANO.</summary>
    [GeoJsonSchema("VOLCANO")]
    public sealed class VolcanoProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("VOLCANO")]
        public string FeatureType { get; init; } = "VOLCANO";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; init; }
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        [JsonPropertyName("activityStatus"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ActivityStatus { get; init; }
        [JsonPropertyName("sourceElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SourceElevation { get; init; }
        [JsonPropertyName("sourceElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationUom { get; init; }
        [JsonPropertyName("sourceElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationReference { get; init; }
        [JsonPropertyName("sourceElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationSpecialValue { get; init; }
        [JsonPropertyName("sourceElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationNilReason { get; init; }
        [JsonPropertyName("sourceElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationFlightLevel { get; init; }
        [JsonPropertyName("originatingCentreName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? OriginatingCentreName { get; init; }
        [JsonPropertyName("issuingVaacName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IssuingVaacName { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType ASH_CONCENTRATION_CLOUD.</summary>
    [GeoJsonSchema("ASH_CONCENTRATION_CLOUD")]
    public sealed class AshConcentrationCloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("ASH_CONCENTRATION_CLOUD")]
        public string FeatureType { get; init; } = "ASH_CONCENTRATION_CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("ashDensityEqualsOrExceedsMgPerM3"), JsonRequired] public double AshDensityEqualsOrExceedsMgPerM3 { get; init; }
        [JsonPropertyName("interiorHoleCount"), JsonRequired] public int InteriorHoleCount { get; init; }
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
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType OBSERVED_ASH_CLOUD.</summary>
    [GeoJsonSchema("OBSERVED_ASH_CLOUD")]
    public sealed class ObservedAshCloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("OBSERVED_ASH_CLOUD")]
        public string FeatureType { get; init; } = "OBSERVED_ASH_CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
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
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; init; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; init; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
    }

    /// <summary>GeoJSON properties of featureType FORECAST_ASH_CLOUD.</summary>
    [GeoJsonSchema("FORECAST_ASH_CLOUD")]
    public sealed class ForecastAshCloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("FORECAST_ASH_CLOUD")]
        public string FeatureType { get; init; } = "FORECAST_ASH_CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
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
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DirectionOfMotionDegrees { get; init; }
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? SpeedOfMotion { get; init; }
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
    }

    /// <summary>GeoJSON properties of featureType OBSERVED_ASH_CONDITIONS.</summary>
    [GeoJsonSchema("OBSERVED_ASH_CONDITIONS")]
    public sealed class ObservedAshConditionsProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("OBSERVED_ASH_CONDITIONS")]
        public string FeatureType { get; init; } = "OBSERVED_ASH_CONDITIONS";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
    }

    /// <summary>GeoJSON properties of featureType FORECAST_ASH_CONDITIONS.</summary>
    [GeoJsonSchema("FORECAST_ASH_CONDITIONS")]
    public sealed class ForecastAshConditionsProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("FORECAST_ASH_CONDITIONS")]
        public string FeatureType { get; init; } = "FORECAST_ASH_CONDITIONS";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
    }

    /// <summary>GeoJSON properties of featureType ERUPTING_VOLCANO.</summary>
    [GeoJsonSchema("ERUPTING_VOLCANO")]
    public sealed class EruptingVolcanoProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("ERUPTING_VOLCANO")]
        public string FeatureType { get; init; } = "ERUPTING_VOLCANO";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; init; }
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
