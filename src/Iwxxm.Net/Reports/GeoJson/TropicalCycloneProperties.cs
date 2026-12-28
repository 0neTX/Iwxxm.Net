// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType TC_OBSERVATION.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TcObservation)]
    public sealed class TcObservationProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TcObservation)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TcObservation; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TcObservation, value); }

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
        /// <summary>Name of the tropical cyclone.</summary>
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Maximum surface wind speed as reported, in the unit given by <c>maxSurfaceWindSpeedUom</c>.</summary>
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? MaxSurfaceWindSpeed { get; init; }
        /// <summary>Unit of measure of <c>maxSurfaceWindSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; init; }
        /// <summary>Central pressure of the cyclone in hectopascals.</summary>
        [JsonPropertyName("centralPressureHpa"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? CentralPressureHpa { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_FORECAST.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TcForecast)]
    public sealed class TcForecastProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TcForecast)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TcForecast; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TcForecast, value); }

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
        /// <summary>Name of the tropical cyclone.</summary>
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Maximum surface wind speed as reported, in the unit given by <c>maxSurfaceWindSpeedUom</c>.</summary>
        [JsonPropertyName("maxSurfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? MaxSurfaceWindSpeed { get; init; }
        /// <summary>Unit of measure of <c>maxSurfaceWindSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("maxSurfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxSurfaceWindSpeedUom { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_CUMULONIMBUS_CLOUD.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TcCumulonimbusCloud)]
    public sealed class TcCumulonimbusCloudProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TcCumulonimbusCloud)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TcCumulonimbusCloud; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TcCumulonimbusCloud, value); }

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
        /// <summary>Name of the tropical cyclone.</summary>
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>The lower vertical limit of the phenomenon as reported, in the unit given by <c>lowerLimitUom</c>; absent when not reported.</summary>
        [JsonPropertyName("lowerLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? LowerLimit { get; init; }
        /// <summary>Unit of measure of <c>lowerLimit</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>lowerLimit</c> is.</summary>
        [JsonPropertyName("lowerLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitUom { get; init; }
        /// <summary>Vertical reference of <c>lowerLimit</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("lowerLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>lowerLimit</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("lowerLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>lowerLimit</c>; absent when a value is given.</summary>
        [JsonPropertyName("lowerLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitNilReason { get; init; }
        /// <summary>Flight level of <c>lowerLimit</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("lowerLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerLimitFlightLevel { get; init; }
        /// <summary>The upper vertical limit of the phenomenon as reported, in the unit given by <c>upperLimitUom</c>; absent when not reported.</summary>
        [JsonPropertyName("upperLimit"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? UpperLimit { get; init; }
        /// <summary>Unit of measure of <c>upperLimit</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>upperLimit</c> is.</summary>
        [JsonPropertyName("upperLimitUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitUom { get; init; }
        /// <summary>Vertical reference of <c>upperLimit</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("upperLimitReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>upperLimit</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("upperLimitSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>upperLimit</c>; absent when a value is given.</summary>
        [JsonPropertyName("upperLimitNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitNilReason { get; init; }
        /// <summary>Flight level of <c>upperLimit</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("upperLimitFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperLimitFlightLevel { get; init; }
        /// <summary>Center of the circle as <c>[longitude, latitude]</c>, in degrees.</summary>
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonDoubleListConverter))] public IReadOnlyList<double>? Center { get => _center; init => _center = GeoJsonLists.FreezeOrNull(value, "center"); }
        private IReadOnlyList<double>? _center;
        /// <summary>Radius of the circle as reported, in the unit given by <c>radiusUom</c>.</summary>
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Radius { get; init; }
        /// <summary>Unit of measure of <c>radius</c> as reported (a UCUM code such as <c>km</c>).</summary>
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        /// <summary>Number of segments of the polygon that approximates the circle.</summary>
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        /// <summary>Number of <c>gml:PolygonPatch</c> elements of the surface; written only when the surface has more than one.</summary>
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TC_TRACK.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TcTrack)]
    public sealed class TcTrackProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TcTrack)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TcTrack; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TcTrack, value); }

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
        /// <summary>Name of the tropical cyclone.</summary>
        [JsonPropertyName("cycloneName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CycloneName { get; init; }
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
    }
}
