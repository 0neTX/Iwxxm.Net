// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType METAR_OBSERVATION.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.MetarObservation)]
    public sealed class MetarObservationProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.MetarObservation)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.MetarObservation; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.MetarObservation, value); }

        /// <summary>Number of interior rings that could not be represented at the antimeridian and were left out of the geometry; absent when none was dropped.</summary>
        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        /// <summary>Identifier (<c>gml:id</c>) of the report the feature belongs to.</summary>
        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        /// <summary>Name of the report type (the <c>IwxxmReportType</c> member, for example <c>Metar</c>).</summary>
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        /// <summary>Issue time of the report, as an instant with its offset.</summary>
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        /// <summary>Identifier of the bulletin that carries the report; absent for a standalone report.</summary>
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        /// <summary>ICAO location indicator of the aerodrome.</summary>
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        /// <summary>Time of the observation, as an instant with its offset.</summary>
        [JsonPropertyName("observationTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset ObservationTimeUtc { get; init; }
        /// <summary>True when the report comes from an automated station.</summary>
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; init; }
        /// <summary>True when the observation is reported as nil (missing).</summary>
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; init; }
        /// <summary>True when the report states CAVOK.</summary>
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; init; }
        /// <summary>Name of the aerodrome as reported.</summary>
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        /// <summary>Air temperature in degrees Celsius.</summary>
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? AirTemperatureCelsius { get; init; }
        /// <summary>Dewpoint temperature in degrees Celsius.</summary>
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? DewpointTemperatureCelsius { get; init; }
        /// <summary>QNH altimeter setting in hectopascals.</summary>
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? QnhHpa { get; init; }
        /// <summary>Prevailing visibility in meters.</summary>
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? PrevailingVisibilityMeters { get; init; }
        /// <summary>Wind direction in degrees, as reported.</summary>
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindDirectionDegrees { get; init; }
        /// <summary>Wind speed as reported, in the unit given by <c>windSpeedUom</c>.</summary>
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindSpeed { get; init; }
        /// <summary>Unit of measure of <c>windSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        /// <summary>Wind gust speed as reported, in the unit given by <c>windGustUom</c>.</summary>
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindGust { get; init; }
        /// <summary>Unit of measure of <c>windGust</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; init; }
        /// <summary>URIs of the present weather phenomena in the WMO code register.</summary>
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<string>? PresentWeatherUris { get => _presentWeatherUris; init => _presentWeatherUris = GeoJsonLists.FreezeOrNull(value, "presentWeatherUris"); }
        private IReadOnlyList<string>? _presentWeatherUris;
    }

    /// <summary>GeoJSON properties of featureType SPECI_OBSERVATION.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.SpeciObservation)]
    public sealed class SpeciObservationProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.SpeciObservation)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.SpeciObservation; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.SpeciObservation, value); }

        /// <summary>Number of interior rings that could not be represented at the antimeridian and were left out of the geometry; absent when none was dropped.</summary>
        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        /// <summary>Identifier (<c>gml:id</c>) of the report the feature belongs to.</summary>
        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        /// <summary>Name of the report type (the <c>IwxxmReportType</c> member, for example <c>Metar</c>).</summary>
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        /// <summary>Issue time of the report, as an instant with its offset.</summary>
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        /// <summary>Identifier of the bulletin that carries the report; absent for a standalone report.</summary>
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        /// <summary>ICAO location indicator of the aerodrome.</summary>
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        /// <summary>Time of the observation, as an instant with its offset.</summary>
        [JsonPropertyName("observationTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset ObservationTimeUtc { get; init; }
        /// <summary>True when the report comes from an automated station.</summary>
        [JsonPropertyName("isAutomatedStation"), JsonRequired] public bool IsAutomatedStation { get; init; }
        /// <summary>True when the observation is reported as nil (missing).</summary>
        [JsonPropertyName("isNilObservation"), JsonRequired] public bool IsNilObservation { get; init; }
        /// <summary>True when the report states CAVOK.</summary>
        [JsonPropertyName("cloudAndVisibilityOk"), JsonRequired] public bool CloudAndVisibilityOk { get; init; }
        /// <summary>Name of the aerodrome as reported.</summary>
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        /// <summary>Air temperature in degrees Celsius.</summary>
        [JsonPropertyName("airTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? AirTemperatureCelsius { get; init; }
        /// <summary>Dewpoint temperature in degrees Celsius.</summary>
        [JsonPropertyName("dewpointTemperatureCelsius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? DewpointTemperatureCelsius { get; init; }
        /// <summary>QNH altimeter setting in hectopascals.</summary>
        [JsonPropertyName("qnhHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? QnhHpa { get; init; }
        /// <summary>Prevailing visibility in meters.</summary>
        [JsonPropertyName("prevailingVisibilityMeters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? PrevailingVisibilityMeters { get; init; }
        /// <summary>Wind direction in degrees, as reported.</summary>
        [JsonPropertyName("windDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindDirectionDegrees { get; init; }
        /// <summary>Wind speed as reported, in the unit given by <c>windSpeedUom</c>.</summary>
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindSpeed { get; init; }
        /// <summary>Unit of measure of <c>windSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        /// <summary>Wind gust speed as reported, in the unit given by <c>windGustUom</c>.</summary>
        [JsonPropertyName("windGust"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindGust { get; init; }
        /// <summary>Unit of measure of <c>windGust</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("windGustUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindGustUom { get; init; }
        /// <summary>URIs of the present weather phenomena in the WMO code register.</summary>
        [JsonPropertyName("presentWeatherUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<string>? PresentWeatherUris { get => _presentWeatherUris; init => _presentWeatherUris = GeoJsonLists.FreezeOrNull(value, "presentWeatherUris"); }
        private IReadOnlyList<string>? _presentWeatherUris;
    }

    /// <summary>GeoJSON properties of featureType TAF_FORECAST.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TafForecast)]
    public sealed class TafForecastProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TafForecast)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TafForecast; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TafForecast, value); }

        /// <summary>Number of interior rings that could not be represented at the antimeridian and were left out of the geometry; absent when none was dropped.</summary>
        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        /// <summary>Identifier (<c>gml:id</c>) of the report the feature belongs to.</summary>
        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        /// <summary>Name of the report type (the <c>IwxxmReportType</c> member, for example <c>Metar</c>).</summary>
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        /// <summary>Issue time of the report, as an instant with its offset.</summary>
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        /// <summary>Identifier of the bulletin that carries the report; absent for a standalone report.</summary>
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        /// <summary>ICAO location indicator of the aerodrome.</summary>
        [JsonPropertyName("aerodromeDesignator"), JsonRequired] public string AerodromeDesignator { get; init; } = "";
        /// <summary>Name of the aerodrome as reported.</summary>
        [JsonPropertyName("aerodromeName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AerodromeName { get; init; }
        /// <summary>True when the report cancels an earlier one.</summary>
        [JsonPropertyName("isCancelReport"), JsonRequired] public bool IsCancelReport { get; init; }
        /// <summary>True when the forecast is reported as nil (missing).</summary>
        [JsonPropertyName("isNilForecast"), JsonRequired] public bool IsNilForecast { get; init; }
        /// <summary>Number of change forecast groups of the report.</summary>
        [JsonPropertyName("changeForecastCount"), JsonRequired] public int ChangeForecastCount { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
