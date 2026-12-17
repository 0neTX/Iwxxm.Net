// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType METAR_OBSERVATION.</summary>
    [GeoJsonSchema("METAR_OBSERVATION")]
    public sealed class MetarObservationProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("METAR_OBSERVATION")]
        public string FeatureType { get; set; } = "METAR_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; set; } = "";
        [JsonPropertyName("observationTimeUtc"), JsonRequired] public DateTimeOffset ObservationTimeUtc { get; set; }
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; set; }
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; set; }
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; set; }
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; set; }
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? AirTemperatureCelsius { get; set; }
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DewpointTemperatureCelsius { get; set; }
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? QnhHpa { get; set; }
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? PrevailingVisibilityMeters { get; set; }
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindDirectionDegrees { get; set; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; set; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; set; }
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindGust { get; set; }
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; set; }
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? PresentWeatherUris { get; set; }
    }

    /// <summary>GeoJSON properties of featureType SPECI_OBSERVATION.</summary>
    [GeoJsonSchema("SPECI_OBSERVATION")]
    public sealed class SpeciObservationProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SPECI_OBSERVATION")]
        public string FeatureType { get; set; } = "SPECI_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; set; } = "";
        [JsonPropertyName("observationTimeUtc"), JsonRequired] public DateTimeOffset ObservationTimeUtc { get; set; }
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; set; }
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; set; }
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; set; }
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; set; }
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? AirTemperatureCelsius { get; set; }
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DewpointTemperatureCelsius { get; set; }
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? QnhHpa { get; set; }
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? PrevailingVisibilityMeters { get; set; }
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindDirectionDegrees { get; set; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; set; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; set; }
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindGust { get; set; }
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; set; }
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? PresentWeatherUris { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TAF_FORECAST.</summary>
    [GeoJsonSchema("TAF_FORECAST")]
    public sealed class TafForecastProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TAF_FORECAST")]
        public string FeatureType { get; set; } = "TAF_FORECAST";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; set; } = "";
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; set; }
        [JsonPropertyName("isCancelReport"), JsonRequired] public bool IsCancelReport { get; set; }
        [JsonPropertyName("isNilForecast"), JsonRequired] public bool IsNilForecast { get; set; }
        [JsonPropertyName("changeForecastCount"), JsonRequired] public int ChangeForecastCount { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }
}
