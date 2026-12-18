// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType TC_OBSERVATION.</summary>
    [GeoJsonSchema("TC_OBSERVATION")]
    public sealed class TcObservationProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_OBSERVATION")]
        public string FeatureType { get; init; } = "TC_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxSurfaceWindSpeed { get; init; }
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; init; }
        [JsonPropertyName("centralPressureHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CentralPressureHpa { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_FORECAST.</summary>
    [GeoJsonSchema("TC_FORECAST")]
    public sealed class TcForecastProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_FORECAST")]
        public string FeatureType { get; init; } = "TC_FORECAST";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxSurfaceWindSpeed { get; init; }
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; init; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_CUMULONIMBUS_CLOUD.</summary>
    [GeoJsonSchema("TC_CUMULONIMBUS_CLOUD")]
    public sealed class TcCumulonimbusCloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_CUMULONIMBUS_CLOUD")]
        public string FeatureType { get; init; } = "TC_CUMULONIMBUS_CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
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
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_TRACK.</summary>
    [GeoJsonSchema("TC_TRACK")]
    public sealed class TcTrackProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_TRACK")]
        public string FeatureType { get; init; } = "TC_TRACK";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
    }
}
