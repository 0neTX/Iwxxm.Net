// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>The root <c>metadata</c> object of a GeoJSON document.</summary>
    [GeoJsonSchema("metadata")]
    public sealed class MetadataProperties : IGeoJsonProperties
    {
        [JsonPropertyName("id"), JsonRequired] public string Id { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("reportStatus"), JsonRequired] public string ReportStatus { get; set; } = "";
        [JsonPropertyName("permissibleUsage"), JsonRequired] public string PermissibleUsage { get; set; } = "";
        [JsonPropertyName("permissibleUsageReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageReason { get; set; }
        [JsonPropertyName("permissibleUsageSupplementary"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageSupplementary { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("reportCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? ReportCount { get; set; }
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerElevation { get; set; }
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; set; }
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; set; }
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; set; }
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; set; }
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; set; }
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperElevation { get; set; }
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; set; }
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; set; }
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; set; }
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; set; }
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; set; }
        [JsonPropertyName("sigwxReports"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public SigwxReportMetadata[]? SigwxReports { get; set; }
    }

    /// <summary>One entry of <c>metadata.sigwxReports</c>: one SIGWX chart of a bulletin.</summary>
    public sealed class SigwxReportMetadata : IGeoJsonProperties
    {
        [JsonPropertyName("id"), JsonRequired] public string Id { get; set; } = "";
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerElevation { get; set; }
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; set; }
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; set; }
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; set; }
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; set; }
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; set; }
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperElevation { get; set; }
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; set; }
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; set; }
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; set; }
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; set; }
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; set; }
    }
}
