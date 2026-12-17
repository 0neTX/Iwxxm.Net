// The DTOs are the single source of truth of the GeoJSON property contract (docs/specs/json-schema-upgrade.md, D10).
#pragma warning disable CS1591 // The properties are the GeoJSON keys; their meaning is in docs/REFERENCE.md.

using System;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>GeoJSON properties of featureType JETSTREAM.</summary>
    [GeoJsonSchema("JETSTREAM")]
    public sealed class JetstreamProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("JETSTREAM")]
        public string FeatureType { get; set; } = "JETSTREAM";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("coreLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CoreLevel { get; set; }
        [JsonPropertyName("coreLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelUom { get; set; }
        [JsonPropertyName("coreLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelReference { get; set; }
        [JsonPropertyName("coreLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelSpecialValue { get; set; }
        [JsonPropertyName("coreLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelNilReason { get; set; }
        [JsonPropertyName("coreLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelFlightLevel { get; set; }
        [JsonPropertyName("maxWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxWindSpeed { get; set; }
        [JsonPropertyName("maxWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxWindSpeedUom { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType JETSTREAM_CORE_POINT.</summary>
    [GeoJsonSchema("JETSTREAM_CORE_POINT")]
    public sealed class JetstreamCorePointProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("JETSTREAM_CORE_POINT")]
        public string FeatureType { get; set; } = "JETSTREAM_CORE_POINT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("parentJetStreamId"), JsonRequired] public string ParentJetStreamId { get; set; } = "";
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; set; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; set; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; set; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; set; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; set; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; set; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; set; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; set; }
        [JsonPropertyName("lowerIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerIsotachLevel { get; set; }
        [JsonPropertyName("lowerIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelUom { get; set; }
        [JsonPropertyName("lowerIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelReference { get; set; }
        [JsonPropertyName("lowerIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelSpecialValue { get; set; }
        [JsonPropertyName("lowerIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelNilReason { get; set; }
        [JsonPropertyName("lowerIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelFlightLevel { get; set; }
        [JsonPropertyName("upperIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperIsotachLevel { get; set; }
        [JsonPropertyName("upperIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelUom { get; set; }
        [JsonPropertyName("upperIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelReference { get; set; }
        [JsonPropertyName("upperIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelSpecialValue { get; set; }
        [JsonPropertyName("upperIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelNilReason { get; set; }
        [JsonPropertyName("upperIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType CLOUD.</summary>
    [GeoJsonSchema("CLOUD")]
    public sealed class CloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("CLOUD")]
        public string FeatureType { get; set; } = "CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("distributionCode"), JsonRequired] public string DistributionCode { get; set; } = "";
        [JsonPropertyName("typeCode"), JsonRequired] public string TypeCode { get; set; } = "";
        [JsonPropertyName("cloudAmountUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudAmountUri { get; set; }
        [JsonPropertyName("distributionNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DistributionNumericCode { get; set; }
        [JsonPropertyName("cloudTypeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTypeUri { get; set; }
        [JsonPropertyName("typeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? TypeNumericCode { get; set; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; set; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; set; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; set; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; set; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; set; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; set; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; set; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; set; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; set; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; set; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; set; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TURBULENCE.</summary>
    [GeoJsonSchema("TURBULENCE")]
    public sealed class TurbulenceProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TURBULENCE")]
        public string FeatureType { get; set; } = "TURBULENCE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; set; } = "";
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; set; }
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; set; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; set; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; set; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; set; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; set; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; set; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; set; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; set; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; set; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; set; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; set; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType AIRFRAME_ICING.</summary>
    [GeoJsonSchema("AIRFRAME_ICING")]
    public sealed class AirframeIcingProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("AIRFRAME_ICING")]
        public string FeatureType { get; set; } = "AIRFRAME_ICING";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; set; } = "";
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; set; }
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; set; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; set; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; set; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; set; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; set; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; set; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; set; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; set; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; set; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; set; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; set; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; set; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; set; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; set; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; set; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; set; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; set; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_CONTOUR.</summary>
    [GeoJsonSchema("TROPOPAUSE_CONTOUR")]
    public sealed class TropopauseContourProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPOPAUSE_CONTOUR")]
        public string FeatureType { get; set; } = "TROPOPAUSE_CONTOUR";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; set; }
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; set; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; set; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; set; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; set; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; set; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_SPOT_HEIGHT.</summary>
    [GeoJsonSchema("TROPOPAUSE_SPOT_HEIGHT")]
    public sealed class TropopauseSpotHeightProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPOPAUSE_SPOT_HEIGHT")]
        public string FeatureType { get; set; } = "TROPOPAUSE_SPOT_HEIGHT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; set; }
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; set; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; set; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; set; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; set; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; set; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE.</summary>
    [GeoJsonSchema("TROPICAL_CYCLONE")]
    public sealed class TropicalCycloneProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPICAL_CYCLONE")]
        public string FeatureType { get; set; } = "TROPICAL_CYCLONE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType SANDSTORM.</summary>
    [GeoJsonSchema("SANDSTORM")]
    public sealed class SandstormProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SANDSTORM")]
        public string FeatureType { get; set; } = "SANDSTORM";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }

    /// <summary>GeoJSON properties of featureType RADIATION_INCIDENT.</summary>
    [GeoJsonSchema("RADIATION_INCIDENT")]
    public sealed class RadiationIncidentProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("RADIATION_INCIDENT")]
        public string FeatureType { get; set; } = "RADIATION_INCIDENT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; set; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; set; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; set; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] public DateTimeOffset IssueTimeUtc { get; set; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; set; }
        [JsonPropertyName("siteName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SiteName { get; set; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidFromUtc { get; set; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public DateTimeOffset? ValidUntilUtc { get; set; }
    }
}
