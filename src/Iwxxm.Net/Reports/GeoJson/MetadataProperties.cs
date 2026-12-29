// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>The root <c>metadata</c> object of a GeoJSON document.</summary>
    [GeoJsonSchema("metadata")]
    public sealed class MetadataProperties : GeoJsonPropertiesBase
    {
        /// <summary>Identifier (<c>gml:id</c>) of the document: the report, or the bulletin that contains the reports.</summary>
        [JsonPropertyName("id"), JsonRequired] public string Id { get; init; } = "";
        /// <summary>Name of the report type (the <c>IwxxmReportType</c> member, for example <c>Metar</c>).</summary>
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        /// <summary>Issue time of the report, as an instant with its offset.</summary>
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        /// <summary>Status of the report: <c>NORMAL</c>, <c>AMENDMENT</c> or <c>CORRECTION</c>.</summary>
        [JsonPropertyName("reportStatus"), JsonRequired] public string ReportStatus { get; init; } = "";
        /// <summary>Permissible usage of the report: <c>OPERATIONAL</c> or <c>NON-OPERATIONAL</c>.</summary>
        [JsonPropertyName("permissibleUsage"), JsonRequired] public string PermissibleUsage { get; init; } = "";
        /// <summary>Reason of the permissible usage (<c>TEST</c> or <c>EXERCISE</c>); absent for operational use.</summary>
        [JsonPropertyName("permissibleUsageReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageReason { get; init; }
        /// <summary>Supplementary text of the permissible usage; absent for a bulletin and when not reported.</summary>
        [JsonPropertyName("permissibleUsageSupplementary"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PermissibleUsageSupplementary { get; init; }
        /// <summary>Identifier of the bulletin that carries the report; absent for a standalone report.</summary>
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        /// <summary>Number of reports the bulletin contains; absent for a standalone report.</summary>
        [JsonPropertyName("reportCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? ReportCount { get; init; }
        /// <summary>Centre that issued the SIGWX chart, as the domain reports it: the <c>WorldAreaForecastCentre</c> value of <c>iwxxm:originatingCentre</c> (<c>London</c> or <c>Washington</c>) for a WAFS chart, the free <c>iwxxm:issuingCentre</c> text (for example <c>EGRR</c>) for a compact SIGWX report; written only for a SIGWX chart.</summary>
        [JsonPropertyName("originatingCentre"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? OriginatingCentre { get; init; }
        /// <summary>Base time of the forecast phenomena (<c>iwxxm:phenomenonBaseTime</c>) of a SIGWX chart, as an instant with its offset; absent when the chart does not state it.</summary>
        [JsonPropertyName("phenomenonBaseTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonBaseTimeUtc { get; init; }
        /// <summary>The lower vertical bound as reported, in the unit given by <c>lowerElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? LowerElevation { get; init; }
        /// <summary>Unit of measure of <c>lowerElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>lowerElevation</c> is.</summary>
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; init; }
        /// <summary>Vertical reference of <c>lowerElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>lowerElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>lowerElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; init; }
        /// <summary>Flight level of <c>lowerElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; init; }
        /// <summary>The upper vertical bound as reported, in the unit given by <c>upperElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? UpperElevation { get; init; }
        /// <summary>Unit of measure of <c>upperElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>upperElevation</c> is.</summary>
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; init; }
        /// <summary>Vertical reference of <c>upperElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>upperElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>upperElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; init; }
        /// <summary>Flight level of <c>upperElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; init; }
        /// <summary>One entry per SIGWX chart of a bulletin; absent when the bulletin has no SIGWX chart.</summary>
        [JsonPropertyName("sigwxReports"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<SigwxReportMetadata>? SigwxReports { get => _sigwxReports; init => _sigwxReports = GeoJsonLists.FreezeOrNull(value, "sigwxReports"); }
        private IReadOnlyList<SigwxReportMetadata>? _sigwxReports;
    }

    /// <summary>One entry of <c>metadata.sigwxReports</c>: one SIGWX chart of a bulletin.</summary>
    public sealed class SigwxReportMetadata : GeoJsonPropertiesBase
    {
        /// <summary>Identifier (<c>gml:id</c>) of the SIGWX report this entry summarizes.</summary>
        [JsonPropertyName("id"), JsonRequired] public string Id { get; init; } = "";
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
        /// <summary>Centre that issued the SIGWX chart, as the domain reports it: the <c>WorldAreaForecastCentre</c> value of <c>iwxxm:originatingCentre</c> (<c>London</c> or <c>Washington</c>) for a WAFS chart, the free <c>iwxxm:issuingCentre</c> text (for example <c>EGRR</c>) for a compact SIGWX report; written only for a SIGWX chart.</summary>
        [JsonPropertyName("originatingCentre"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? OriginatingCentre { get; init; }
        /// <summary>Base time of the forecast phenomena (<c>iwxxm:phenomenonBaseTime</c>) of a SIGWX chart, as an instant with its offset; absent when the chart does not state it.</summary>
        [JsonPropertyName("phenomenonBaseTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonBaseTimeUtc { get; init; }
        /// <summary>The lower vertical bound as reported, in the unit given by <c>lowerElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("lowerElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? LowerElevation { get; init; }
        /// <summary>Unit of measure of <c>lowerElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>lowerElevation</c> is.</summary>
        [JsonPropertyName("lowerElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationUom { get; init; }
        /// <summary>Vertical reference of <c>lowerElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("lowerElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>lowerElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("lowerElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>lowerElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("lowerElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationNilReason { get; init; }
        /// <summary>Flight level of <c>lowerElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("lowerElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerElevationFlightLevel { get; init; }
        /// <summary>The upper vertical bound as reported, in the unit given by <c>upperElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("upperElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? UpperElevation { get; init; }
        /// <summary>Unit of measure of <c>upperElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>upperElevation</c> is.</summary>
        [JsonPropertyName("upperElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationUom { get; init; }
        /// <summary>Vertical reference of <c>upperElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("upperElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>upperElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("upperElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>upperElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("upperElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationNilReason { get; init; }
        /// <summary>Flight level of <c>upperElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("upperElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperElevationFlightLevel { get; init; }
    }
}
