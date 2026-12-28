// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType JETSTREAM.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.Jetstream)]
    public sealed class JetstreamProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.Jetstream)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.Jetstream; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.Jetstream, value); }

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
        /// <summary>The level of the maximum wind of the jet stream as reported, in the unit given by <c>coreLevelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("coreLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? CoreLevel { get; init; }
        /// <summary>Unit of measure of <c>coreLevel</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>coreLevel</c> is.</summary>
        [JsonPropertyName("coreLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelUom { get; init; }
        /// <summary>Vertical reference of <c>coreLevel</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("coreLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>coreLevel</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("coreLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>coreLevel</c>; absent when a value is given.</summary>
        [JsonPropertyName("coreLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelNilReason { get; init; }
        /// <summary>Flight level of <c>coreLevel</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("coreLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelFlightLevel { get; init; }
        /// <summary>Maximum wind speed of the jet stream as reported, in the unit given by <c>maxWindSpeedUom</c>.</summary>
        [JsonPropertyName("maxWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? MaxWindSpeed { get; init; }
        /// <summary>Unit of measure of <c>maxWindSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("maxWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxWindSpeedUom { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType JETSTREAM_CORE_POINT.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.JetstreamCorePoint)]
    public sealed class JetstreamCorePointProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.JetstreamCorePoint)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.JetstreamCorePoint; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.JetstreamCorePoint, value); }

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
        /// <summary>Identifier of the jet stream that the core point belongs to.</summary>
        [JsonPropertyName("parentJetStreamId"), JsonRequired] public string ParentJetStreamId { get; init; } = "";
        /// <summary>The vertical level as reported, in the unit given by <c>levelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Level { get; init; }
        /// <summary>Unit of measure of <c>level</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>level</c> is.</summary>
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        /// <summary>Vertical reference of <c>level</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>level</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>level</c>; absent when a value is given.</summary>
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        /// <summary>Flight level of <c>level</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        /// <summary>Wind speed as reported, in the unit given by <c>windSpeedUom</c>.</summary>
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? WindSpeed { get; init; }
        /// <summary>Unit of measure of <c>windSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        /// <summary>The level of the 80 kt isotach below the core as reported, in the unit given by <c>lowerIsotachLevelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("lowerIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? LowerIsotachLevel { get; init; }
        /// <summary>Unit of measure of <c>lowerIsotachLevel</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>lowerIsotachLevel</c> is.</summary>
        [JsonPropertyName("lowerIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelUom { get; init; }
        /// <summary>Vertical reference of <c>lowerIsotachLevel</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("lowerIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>lowerIsotachLevel</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("lowerIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>lowerIsotachLevel</c>; absent when a value is given.</summary>
        [JsonPropertyName("lowerIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelNilReason { get; init; }
        /// <summary>Flight level of <c>lowerIsotachLevel</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("lowerIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelFlightLevel { get; init; }
        /// <summary>The level of the 80 kt isotach above the core as reported, in the unit given by <c>upperIsotachLevelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("upperIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? UpperIsotachLevel { get; init; }
        /// <summary>Unit of measure of <c>upperIsotachLevel</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>upperIsotachLevel</c> is.</summary>
        [JsonPropertyName("upperIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelUom { get; init; }
        /// <summary>Vertical reference of <c>upperIsotachLevel</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("upperIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>upperIsotachLevel</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("upperIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>upperIsotachLevel</c>; absent when a value is given.</summary>
        [JsonPropertyName("upperIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelNilReason { get; init; }
        /// <summary>Flight level of <c>upperIsotachLevel</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("upperIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType CLOUD.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.Cloud)]
    public sealed class CloudProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.Cloud)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.Cloud; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.Cloud, value); }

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
        /// <summary>Distribution of the phenomenon as reported (the code list value name).</summary>
        [JsonPropertyName("distributionCode"), JsonRequired] public string DistributionCode { get; init; } = "";
        /// <summary>Type of the phenomenon as reported (the code list value name).</summary>
        [JsonPropertyName("typeCode"), JsonRequired] public string TypeCode { get; init; } = "";
        /// <summary>URI of the cloud amount in the WMO code register.</summary>
        [JsonPropertyName("cloudAmountUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudAmountUri { get; init; }
        /// <summary>WMO BUFR numeric code of the distribution.</summary>
        [JsonPropertyName("distributionNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DistributionNumericCode { get; init; }
        /// <summary>URI of the cloud type in the WMO code register.</summary>
        [JsonPropertyName("cloudTypeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTypeUri { get; init; }
        /// <summary>WMO BUFR numeric code of the type.</summary>
        [JsonPropertyName("typeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? TypeNumericCode { get; init; }
        /// <summary>The base of the layer as reported, in the unit given by <c>baseUom</c>; absent when not reported.</summary>
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Base { get; init; }
        /// <summary>Unit of measure of <c>base</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>base</c> is.</summary>
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        /// <summary>Vertical reference of <c>base</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>base</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>base</c>; absent when a value is given.</summary>
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        /// <summary>Flight level of <c>base</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        /// <summary>The top of the layer as reported, in the unit given by <c>topUom</c>; absent when not reported.</summary>
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Top { get; init; }
        /// <summary>Unit of measure of <c>top</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>top</c> is.</summary>
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        /// <summary>Vertical reference of <c>top</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>top</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>top</c>; absent when a value is given.</summary>
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        /// <summary>Flight level of <c>top</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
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

    /// <summary>GeoJSON properties of featureType TURBULENCE.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.Turbulence)]
    public sealed class TurbulenceProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.Turbulence)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.Turbulence; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.Turbulence, value); }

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
        /// <summary>Degree (intensity class) of the phenomenon as reported (the code list value name).</summary>
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; init; } = "";
        /// <summary>URI of the degree in the WMO code register, as reported.</summary>
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; init; }
        /// <summary>WMO BUFR numeric code of the degree.</summary>
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; init; }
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
        /// <summary>The base of the layer as reported, in the unit given by <c>baseUom</c>; absent when not reported.</summary>
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Base { get; init; }
        /// <summary>Unit of measure of <c>base</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>base</c> is.</summary>
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        /// <summary>Vertical reference of <c>base</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>base</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>base</c>; absent when a value is given.</summary>
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        /// <summary>Flight level of <c>base</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        /// <summary>The top of the layer as reported, in the unit given by <c>topUom</c>; absent when not reported.</summary>
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Top { get; init; }
        /// <summary>Unit of measure of <c>top</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>top</c> is.</summary>
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        /// <summary>Vertical reference of <c>top</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>top</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>top</c>; absent when a value is given.</summary>
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        /// <summary>Flight level of <c>top</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType AIRFRAME_ICING.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.AirframeIcing)]
    public sealed class AirframeIcingProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.AirframeIcing)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.AirframeIcing; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.AirframeIcing, value); }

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
        /// <summary>Degree (intensity class) of the phenomenon as reported (the code list value name).</summary>
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; init; } = "";
        /// <summary>URI of the degree in the WMO code register, as reported.</summary>
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; init; }
        /// <summary>WMO BUFR numeric code of the degree.</summary>
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; init; }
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
        /// <summary>The base of the layer as reported, in the unit given by <c>baseUom</c>; absent when not reported.</summary>
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Base { get; init; }
        /// <summary>Unit of measure of <c>base</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>base</c> is.</summary>
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        /// <summary>Vertical reference of <c>base</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>base</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>base</c>; absent when a value is given.</summary>
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        /// <summary>Flight level of <c>base</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        /// <summary>The top of the layer as reported, in the unit given by <c>topUom</c>; absent when not reported.</summary>
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Top { get; init; }
        /// <summary>Unit of measure of <c>top</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>top</c> is.</summary>
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        /// <summary>Vertical reference of <c>top</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>top</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>top</c>; absent when a value is given.</summary>
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        /// <summary>Flight level of <c>top</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_CONTOUR.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TropopauseContour)]
    public sealed class TropopauseContourProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TropopauseContour)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TropopauseContour; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TropopauseContour, value); }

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
        /// <summary>How <c>level</c> is to be read: the level type of the tropopause, for example a maximum or a minimum.</summary>
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; init; }
        /// <summary>The vertical level as reported, in the unit given by <c>levelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Level { get; init; }
        /// <summary>Unit of measure of <c>level</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>level</c> is.</summary>
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        /// <summary>Vertical reference of <c>level</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>level</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>level</c>; absent when a value is given.</summary>
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        /// <summary>Flight level of <c>level</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_SPOT_HEIGHT.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TropopauseSpotHeight)]
    public sealed class TropopauseSpotHeightProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TropopauseSpotHeight)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TropopauseSpotHeight; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TropopauseSpotHeight, value); }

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
        /// <summary>How <c>level</c> is to be read: the level type of the tropopause, for example a maximum or a minimum.</summary>
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; init; }
        /// <summary>The vertical level as reported, in the unit given by <c>levelUom</c>; absent when not reported.</summary>
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? Level { get; init; }
        /// <summary>Unit of measure of <c>level</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>level</c> is.</summary>
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        /// <summary>Vertical reference of <c>level</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>level</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>level</c>; absent when a value is given.</summary>
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        /// <summary>Flight level of <c>level</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TropicalCyclone)]
    public sealed class TropicalCycloneProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TropicalCyclone)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TropicalCyclone; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TropicalCyclone, value); }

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
        /// <summary>Name as reported in the document.</summary>
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType SANDSTORM.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.Sandstorm)]
    public sealed class SandstormProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.Sandstorm)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.Sandstorm; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.Sandstorm, value); }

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
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType RADIATION_INCIDENT.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.RadiationIncident)]
    public sealed class RadiationIncidentProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.RadiationIncident)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.RadiationIncident; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.RadiationIncident, value); }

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
        /// <summary>Name of the site as reported.</summary>
        [JsonPropertyName("siteName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SiteName { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
