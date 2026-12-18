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
        public string FeatureType { get; init; } = "METAR_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        [JsonPropertyName("observationTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset ObservationTimeUtc { get; init; }
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; init; }
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; init; }
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; init; }
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? AirTemperatureCelsius { get; init; }
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DewpointTemperatureCelsius { get; init; }
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? QnhHpa { get; init; }
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? PrevailingVisibilityMeters { get; init; }
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindDirectionDegrees { get; init; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; init; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindGust { get; init; }
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; init; }
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? PresentWeatherUris { get; init; }
    }

    /// <summary>GeoJSON properties of featureType SPECI_OBSERVATION.</summary>
    [GeoJsonSchema("SPECI_OBSERVATION")]
    public sealed class SpeciObservationProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SPECI_OBSERVATION")]
        public string FeatureType { get; init; } = "SPECI_OBSERVATION";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        [JsonPropertyName("observationTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset ObservationTimeUtc { get; init; }
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; init; }
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; init; }
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; init; }
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? AirTemperatureCelsius { get; init; }
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? DewpointTemperatureCelsius { get; init; }
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? QnhHpa { get; init; }
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? PrevailingVisibilityMeters { get; init; }
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindDirectionDegrees { get; init; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; init; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindGust { get; init; }
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; init; }
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string[]? PresentWeatherUris { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TAF_FORECAST.</summary>
    [GeoJsonSchema("TAF_FORECAST")]
    public sealed class TafForecastProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TAF_FORECAST")]
        public string FeatureType { get; init; } = "TAF_FORECAST";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        [JsonPropertyName("isCancelReport"), JsonRequired] public bool IsCancelReport { get; init; }
        [JsonPropertyName("isNilForecast"), JsonRequired] public bool IsNilForecast { get; init; }
        [JsonPropertyName("changeForecastCount"), JsonRequired] public int ChangeForecastCount { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
