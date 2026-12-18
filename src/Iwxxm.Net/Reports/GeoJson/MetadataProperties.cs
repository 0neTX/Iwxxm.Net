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
        [JsonPropertyName("id"), JsonRequired] public string Id { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("reportStatus"), JsonRequired] public string ReportStatus { get; init; } = "";
        [JsonPropertyName("permissibleUsage"), JsonRequired] public string PermissibleUsage { get; init; } = "";
        [JsonPropertyName("permissibleUsageReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageReason { get; init; }
        [JsonPropertyName("permissibleUsageSupplementary"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageSupplementary { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("reportCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? ReportCount { get; init; }
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerElevation { get; init; }
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; init; }
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; init; }
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; init; }
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; init; }
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; init; }
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperElevation { get; init; }
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; init; }
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; init; }
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; init; }
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; init; }
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; init; }
        [JsonPropertyName("sigwxReports"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public SigwxReportMetadata[]? SigwxReports { get; internal set; }
    }

    /// <summary>One entry of <c>metadata.sigwxReports</c>: one SIGWX chart of a bulletin.</summary>
    public sealed class SigwxReportMetadata : IGeoJsonProperties
    {
        [JsonPropertyName("id"), JsonRequired] public string Id { get; init; } = "";
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerElevation { get; init; }
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; init; }
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; init; }
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; init; }
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; init; }
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; init; }
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperElevation { get; init; }
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; init; }
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; init; }
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; init; }
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; init; }
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; init; }
    }
}
