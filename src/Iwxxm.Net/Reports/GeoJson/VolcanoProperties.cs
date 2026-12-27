// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType VONA_VOLCANO.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.VonaVolcano)]
    public sealed class VonaVolcanoProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.VonaVolcano)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.VonaVolcano; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.VonaVolcano, value); }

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
        /// <summary>IAVCEI volcano number; absent when the source does not give one.</summary>
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        /// <summary>Activity status of the volcano (the enum name, for example <c>DecreasedActivity</c>); absent when not reported.</summary>
        [JsonPropertyName("activityStatus"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ActivityStatus { get; init; }
        /// <summary>The elevation of the volcano source as reported, in the unit given by <c>sourceElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("sourceElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SourceElevation { get; init; }
        /// <summary>Unit of measure of <c>sourceElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>sourceElevation</c> is.</summary>
        [JsonPropertyName("sourceElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationUom { get; init; }
        /// <summary>Vertical reference of <c>sourceElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("sourceElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>sourceElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("sourceElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>sourceElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("sourceElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationNilReason { get; init; }
        /// <summary>Flight level of <c>sourceElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("sourceElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationFlightLevel { get; init; }
        /// <summary>Notice number as reported.</summary>
        [JsonPropertyName("noticeNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? NoticeNumber { get; init; }
        /// <summary>URI of the current aviation colour code in the WMO code register.</summary>
        [JsonPropertyName("currentColourCodeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CurrentColourCodeUri { get; init; }
        /// <summary>URI of the previous aviation colour code in the WMO code register.</summary>
        [JsonPropertyName("previousColourCodeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PreviousColourCodeUri { get; init; }
        /// <summary>The elevation of the ash cloud as reported, in the unit given by <c>ashCloudElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("ashCloudElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? AshCloudElevation { get; init; }
        /// <summary>Unit of measure of <c>ashCloudElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>ashCloudElevation</c> is.</summary>
        [JsonPropertyName("ashCloudElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationUom { get; init; }
        /// <summary>Vertical reference of <c>ashCloudElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("ashCloudElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>ashCloudElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("ashCloudElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>ashCloudElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("ashCloudElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationNilReason { get; init; }
        /// <summary>Flight level of <c>ashCloudElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("ashCloudElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AshCloudElevationFlightLevel { get; init; }
    }

    /// <summary>GeoJSON properties of featureType VOLCANO.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.Volcano)]
    public sealed class VolcanoProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.Volcano)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.Volcano; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.Volcano, value); }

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
        /// <summary>IAVCEI volcano number; absent when the source does not give one.</summary>
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        /// <summary>Activity status of the volcano (the enum name, for example <c>DecreasedActivity</c>); absent when not reported.</summary>
        [JsonPropertyName("activityStatus"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ActivityStatus { get; init; }
        /// <summary>The elevation of the volcano source as reported, in the unit given by <c>sourceElevationUom</c>; absent when not reported.</summary>
        [JsonPropertyName("sourceElevation"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double? SourceElevation { get; init; }
        /// <summary>Unit of measure of <c>sourceElevation</c> as reported (<c>FL</c>, <c>FT</c>, <c>M</c>, ...); absent when <c>sourceElevation</c> is.</summary>
        [JsonPropertyName("sourceElevationUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationUom { get; init; }
        /// <summary>Vertical reference of <c>sourceElevation</c> (<c>STD</c>, <c>MSL</c>, <c>SFC</c>, ...); written only when the document states it.</summary>
        [JsonPropertyName("sourceElevationReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationReference { get; init; }
        /// <summary>Special value reported instead of a number for <c>sourceElevation</c> (for example <c>GND</c> or <c>UNL</c>); absent otherwise.</summary>
        [JsonPropertyName("sourceElevationSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationSpecialValue { get; init; }
        /// <summary>Nil reason reported for <c>sourceElevation</c>; absent when a value is given.</summary>
        [JsonPropertyName("sourceElevationNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationNilReason { get; init; }
        /// <summary>Flight level of <c>sourceElevation</c>, for example <c>FL250</c>; written only for a standard-pressure reference.</summary>
        [JsonPropertyName("sourceElevationFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SourceElevationFlightLevel { get; init; }
        /// <summary>Name of the originating centre (<c>aixm:name</c>), or its designator when it has no name.</summary>
        [JsonPropertyName("originatingCentreName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? OriginatingCentreName { get; init; }
        /// <summary>Name of the issuing Volcanic Ash Advisory Centre.</summary>
        [JsonPropertyName("issuingVaacName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IssuingVaacName { get; init; }
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType ASH_CONCENTRATION_CLOUD.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.AshConcentrationCloud)]
    public sealed class AshConcentrationCloudProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.AshConcentrationCloud)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.AshConcentrationCloud; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.AshConcentrationCloud, value); }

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
        /// <summary>Lower bound of the ash density within the cloud in mg/m3 (the official <c>ashDensityEqualsOrExceeds</c>); higher values are possible.</summary>
        [JsonPropertyName("ashDensityEqualsOrExceedsMgPerM3"), JsonRequired] [JsonConverter(typeof(NonFiniteAsNullDoubleConverter))] public double AshDensityEqualsOrExceedsMgPerM3 { get; init; }
        /// <summary>Number of interior rings (holes) of the area.</summary>
        [JsonPropertyName("interiorHoleCount"), JsonRequired] public int InteriorHoleCount { get; init; }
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
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType OBSERVED_ASH_CLOUD.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.ObservedAshCloud)]
    public sealed class ObservedAshCloudProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.ObservedAshCloud)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.ObservedAshCloud; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.ObservedAshCloud, value); }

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
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        /// <summary>Status of the item as reported (the code list value name).</summary>
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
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
    }

    /// <summary>GeoJSON properties of featureType FORECAST_ASH_CLOUD.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.ForecastAshCloud)]
    public sealed class ForecastAshCloudProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.ForecastAshCloud)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.ForecastAshCloud; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.ForecastAshCloud, value); }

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
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        /// <summary>Status of the item as reported (the code list value name).</summary>
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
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
    }

    /// <summary>GeoJSON properties of featureType OBSERVED_ASH_CONDITIONS.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.ObservedAshConditions)]
    public sealed class ObservedAshConditionsProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.ObservedAshConditions)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.ObservedAshConditions; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.ObservedAshConditions, value); }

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
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        /// <summary>Status of the item as reported (the code list value name).</summary>
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
    }

    /// <summary>GeoJSON properties of featureType FORECAST_ASH_CONDITIONS.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.ForecastAshConditions)]
    public sealed class ForecastAshConditionsProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.ForecastAshConditions)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.ForecastAshConditions; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.ForecastAshConditions, value); }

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
        /// <summary>Advisory number as reported (for example <c>2026/12</c>).</summary>
        [JsonPropertyName("advisoryNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? AdvisoryNumber { get; init; }
        /// <summary>Time of the phenomenon (observation or forecast) the feature describes, as an instant with its offset.</summary>
        [JsonPropertyName("phenomenonTimeUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? PhenomenonTimeUtc { get; init; }
        /// <summary>Status of the item as reported (the code list value name).</summary>
        [JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Status { get; init; }
    }

    /// <summary>GeoJSON properties of featureType ERUPTING_VOLCANO.</summary>
    [GeoJsonSchema(GeoJsonFeatureTypeNames.EruptingVolcano)]
    public sealed class EruptingVolcanoProperties : GeoJsonPropertiesBase, IGeoJsonReportProperties, IGeoJsonValidityProperties
    {
        /// <summary>The kind of feature; always the constant of this DTO.</summary>
        [JsonPropertyName("featureType"), JsonInclude, JsonRequired, GeoJsonConst(GeoJsonFeatureTypeNames.EruptingVolcano)]
        public string FeatureType { get => GeoJsonFeatureTypeNames.EruptingVolcano; private set => GeoJsonConstants.Check("featureType", GeoJsonFeatureTypeNames.EruptingVolcano, value); }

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
        /// <summary>IAVCEI volcano number; absent when the source does not give one.</summary>
        [JsonPropertyName("iavceiNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? IavceiNumber { get; init; }
        /// <summary>Designator of the flight information region.</summary>
        [JsonPropertyName("firDesignator"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FirDesignator { get; init; }
        /// <summary>Sequence number of the report as reported.</summary>
        [JsonPropertyName("sequenceNumber"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SequenceNumber { get; init; }
        /// <summary>Start of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        /// <summary>End of the validity period stated by the report; absent when the report does not state it.</summary>
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
