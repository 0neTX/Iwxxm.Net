// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType SIGMET_EVOLVING_VOLUME.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.SigmetEvolvingVolume)]
    public sealed class SigmetEvolvingVolumeProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.SigmetEvolvingVolume)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.SigmetEvolvingVolume; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.SigmetEvolvingVolume, value); }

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
        /// <summary>Designator of the flight information region.</summary>
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        /// <summary>Sequence number of the report as reported.</summary>
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        /// <summary>URI of the phenomenon in the WMO code register, as reported.</summary>
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        /// <summary>Whether the feature is an <c>OBSERVATION</c> or a <c>FORECAST</c>.</summary>
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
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
        /// <summary>Intensity change of the phenomenon: <c>NO_CHANGE</c>, <c>WEAKEN</c> or <c>INTENSIFY</c>.</summary>
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        /// <summary>Direction of motion in degrees, as reported.</summary>
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? DirectionOfMotionDegrees { get; init; }
        /// <summary>Speed of motion as reported, in the unit given by <c>speedOfMotionUom</c>.</summary>
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SpeedOfMotion { get; init; }
        /// <summary>Unit of measure of <c>speedOfMotion</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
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
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType SIGMET_FORECAST_VOLUME.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.SigmetForecastVolume)]
    public sealed class SigmetForecastVolumeProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.SigmetForecastVolume)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.SigmetForecastVolume; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.SigmetForecastVolume, value); }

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
        /// <summary>Designator of the flight information region.</summary>
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        /// <summary>Sequence number of the report as reported.</summary>
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        /// <summary>URI of the phenomenon in the WMO code register, as reported.</summary>
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        /// <summary>Whether the feature is an <c>OBSERVATION</c> or a <c>FORECAST</c>.</summary>
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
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
        /// <summary>Intensity change of the phenomenon: <c>NO_CHANGE</c>, <c>WEAKEN</c> or <c>INTENSIFY</c>.</summary>
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        /// <summary>Direction of motion in degrees, as reported.</summary>
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? DirectionOfMotionDegrees { get; init; }
        /// <summary>Speed of motion as reported, in the unit given by <c>speedOfMotionUom</c>.</summary>
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SpeedOfMotion { get; init; }
        /// <summary>Unit of measure of <c>speedOfMotion</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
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
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType AIRMET_EVOLVING_VOLUME.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.AirmetEvolvingVolume)]
    public sealed class AirmetEvolvingVolumeProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.AirmetEvolvingVolume)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.AirmetEvolvingVolume; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.AirmetEvolvingVolume, value); }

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
        /// <summary>Designator of the flight information region.</summary>
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        /// <summary>Sequence number of the report as reported.</summary>
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        /// <summary>URI of the phenomenon in the WMO code register, as reported.</summary>
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        /// <summary>Whether the feature is an <c>OBSERVATION</c> or a <c>FORECAST</c>.</summary>
        [JsonPropertyName("timeIndicator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TimeIndicator { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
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
        /// <summary>Intensity change of the phenomenon: <c>NO_CHANGE</c>, <c>WEAKEN</c> or <c>INTENSIFY</c>.</summary>
        [JsonPropertyName("intensityChange"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IntensityChange { get; init; }
        /// <summary>Direction of motion in degrees, as reported.</summary>
        [JsonPropertyName("directionOfMotionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? DirectionOfMotionDegrees { get; init; }
        /// <summary>Speed of motion as reported, in the unit given by <c>speedOfMotionUom</c>.</summary>
        [JsonPropertyName("speedOfMotion"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SpeedOfMotion { get; init; }
        /// <summary>Unit of measure of <c>speedOfMotion</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("speedOfMotionUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SpeedOfMotionUom { get; init; }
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
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
        /// <summary>The cloud base as reported, in the unit given by <c>cloudBaseUom</c>; absent when not reported.</summary>
        [JsonPropertyName("cloudBase"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? CloudBase { get; init; }
        /// <summary>Unit of measure of <c>cloudBase</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>cloudBase</c> is.</summary>
        [JsonPropertyName("cloudBaseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseUom { get; init; }
        /// <summary>Vertical reference of <c>cloudBase</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("cloudBaseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>cloudBase</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("cloudBaseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>cloudBase</c>; absent when a value is given.</summary>
        [JsonPropertyName("cloudBaseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseNilReason { get; init; }
        /// <summary>Flight level of <c>cloudBase</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("cloudBaseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudBaseFlightLevel { get; init; }
        /// <summary>The cloud top as reported, in the unit given by <c>cloudTopUom</c>; absent when not reported.</summary>
        [JsonPropertyName("cloudTop"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? CloudTop { get; init; }
        /// <summary>Unit of measure of <c>cloudTop</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>cloudTop</c> is.</summary>
        [JsonPropertyName("cloudTopUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopUom { get; init; }
        /// <summary>Vertical reference of <c>cloudTop</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("cloudTopReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>cloudTop</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("cloudTopSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>cloudTop</c>; absent when a value is given.</summary>
        [JsonPropertyName("cloudTopNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopNilReason { get; init; }
        /// <summary>Flight level of <c>cloudTop</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("cloudTopFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTopFlightLevel { get; init; }
        /// <summary>True when the cloud top is above the stated level.</summary>
        [JsonPropertyName("cloudTopAbove"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public bool? CloudTopAbove { get; init; }
        /// <summary>Surface visibility as reported, in the unit given by <c>surfaceVisibilityUom</c>.</summary>
        [JsonPropertyName("surfaceVisibility"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SurfaceVisibility { get; init; }
        /// <summary>Unit of measure of <c>surfaceVisibility</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("surfaceVisibilityUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceVisibilityUom { get; init; }
        /// <summary>URIs, in the WMO code register, of the causes of the reduced surface visibility.</summary>
        [JsonPropertyName("surfaceVisibilityCauseUris"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<string>? SurfaceVisibilityCauseUris { get => _surfaceVisibilityCauseUris; init => _surfaceVisibilityCauseUris = GeoJsonLists.FreezeOrNull(value, "surfaceVisibilityCauseUris"); }
        private IReadOnlyList<string>? _surfaceVisibilityCauseUris;
        /// <summary>Surface wind direction in degrees, as reported.</summary>
        [JsonPropertyName("surfaceWindDirectionDegrees"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SurfaceWindDirectionDegrees { get; init; }
        /// <summary>Surface wind speed as reported, in the unit given by <c>surfaceWindSpeedUom</c>.</summary>
        [JsonPropertyName("surfaceWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SurfaceWindSpeed { get; init; }
        /// <summary>Unit of measure of <c>surfaceWindSpeed</c> as reported (a UCUM code).</summary>
        [JsonPropertyName("surfaceWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SurfaceWindSpeedUom { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE_CENTRE.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.TropicalCycloneCentre)]
    public sealed class TropicalCycloneCentreProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.TropicalCycloneCentre)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.TropicalCycloneCentre; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.TropicalCycloneCentre, value); }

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
        /// <summary>Designator of the flight information region.</summary>
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        /// <summary>Sequence number of the report as reported.</summary>
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        /// <summary>URI of the phenomenon in the WMO code register, as reported.</summary>
        [JsonPropertyName("phenomenonUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PhenomenonUri { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
