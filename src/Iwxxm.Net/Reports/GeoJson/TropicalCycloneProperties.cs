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
        public string FeatureType { get; set; } = "TC_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; set; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; set; }
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxSurfaceWindSpeed { get; set; }
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; set; }
        [JsonPropertyName("centralPressureHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CentralPressureHpa { get; set; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? PhenomenonTimeUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TC_FORECAST.</summary>
    [GeoJsonSchema("TC_FORECAST")]
    public sealed class TcForecastProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_FORECAST")]
        public string FeatureType { get; set; } = "TC_FORECAST";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; set; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; set; }
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxSurfaceWindSpeed { get; set; }
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; set; }
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? PhenomenonTimeUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TC_CUMULONIMBUS_CLOUD.</summary>
    [GeoJsonSchema("TC_CUMULONIMBUS_CLOUD")]
    public sealed class TcCumulonimbusCloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_CUMULONIMBUS_CLOUD")]
        public string FeatureType { get; set; } = "TC_CUMULONIMBUS_CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; set; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; set; }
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
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TC_TRACK.</summary>
    [GeoJsonSchema("TC_TRACK")]
    public sealed class TcTrackProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TC_TRACK")]
        public string FeatureType { get; set; } = "TC_TRACK";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; set; }
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; set; }
    }
}
