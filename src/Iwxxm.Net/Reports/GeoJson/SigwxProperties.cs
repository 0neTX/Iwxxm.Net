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
        public string FeatureType { get; init; } = "JETSTREAM";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("coreLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? CoreLevel { get; init; }
        [JsonPropertyName("coreLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelUom { get; init; }
        [JsonPropertyName("coreLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelReference { get; init; }
        [JsonPropertyName("coreLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelSpecialValue { get; init; }
        [JsonPropertyName("coreLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelNilReason { get; init; }
        [JsonPropertyName("coreLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CoreLevelFlightLevel { get; init; }
        [JsonPropertyName("maxWindSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? MaxWindSpeed { get; init; }
        [JsonPropertyName("maxWindSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? MaxWindSpeedUom { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType JETSTREAM_CORE_POINT.</summary>
    [GeoJsonSchema("JETSTREAM_CORE_POINT")]
    public sealed class JetstreamCorePointProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("JETSTREAM_CORE_POINT")]
        public string FeatureType { get; init; } = "JETSTREAM_CORE_POINT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("parentJetStreamId"), JsonRequired] public string ParentJetStreamId { get; init; } = "";
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; init; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        [JsonPropertyName("windSpeed"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? WindSpeed { get; init; }
        [JsonPropertyName("windSpeedUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? WindSpeedUom { get; init; }
        [JsonPropertyName("lowerIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? LowerIsotachLevel { get; init; }
        [JsonPropertyName("lowerIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelUom { get; init; }
        [JsonPropertyName("lowerIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelReference { get; init; }
        [JsonPropertyName("lowerIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelSpecialValue { get; init; }
        [JsonPropertyName("lowerIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelNilReason { get; init; }
        [JsonPropertyName("lowerIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LowerIsotachLevelFlightLevel { get; init; }
        [JsonPropertyName("upperIsotachLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? UpperIsotachLevel { get; init; }
        [JsonPropertyName("upperIsotachLevelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelUom { get; init; }
        [JsonPropertyName("upperIsotachLevelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelReference { get; init; }
        [JsonPropertyName("upperIsotachLevelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelSpecialValue { get; init; }
        [JsonPropertyName("upperIsotachLevelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelNilReason { get; init; }
        [JsonPropertyName("upperIsotachLevelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UpperIsotachLevelFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType CLOUD.</summary>
    [GeoJsonSchema("CLOUD")]
    public sealed class CloudProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("CLOUD")]
        public string FeatureType { get; init; } = "CLOUD";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("distributionCode"), JsonRequired] public string DistributionCode { get; init; } = "";
        [JsonPropertyName("typeCode"), JsonRequired] public string TypeCode { get; init; } = "";
        [JsonPropertyName("cloudAmountUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudAmountUri { get; init; }
        [JsonPropertyName("distributionNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DistributionNumericCode { get; init; }
        [JsonPropertyName("cloudTypeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CloudTypeUri { get; init; }
        [JsonPropertyName("typeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? TypeNumericCode { get; init; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; init; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; init; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TURBULENCE.</summary>
    [GeoJsonSchema("TURBULENCE")]
    public sealed class TurbulenceProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TURBULENCE")]
        public string FeatureType { get; init; } = "TURBULENCE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; init; } = "";
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; init; }
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; init; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; init; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType AIRFRAME_ICING.</summary>
    [GeoJsonSchema("AIRFRAME_ICING")]
    public sealed class AirframeIcingProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("AIRFRAME_ICING")]
        public string FeatureType { get; init; } = "AIRFRAME_ICING";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("degree"), JsonRequired] public string Degree { get; init; } = "";
        [JsonPropertyName("degreeUri"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? DegreeUri { get; init; }
        [JsonPropertyName("degreeNumericCode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DegreeNumericCode { get; init; }
        [JsonPropertyName("center"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double[]? Center { get; init; }
        [JsonPropertyName("radius"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Radius { get; init; }
        [JsonPropertyName("radiusUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? RadiusUom { get; init; }
        [JsonPropertyName("circleSegments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? CircleSegments { get; init; }
        [JsonPropertyName("patchCount"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? PatchCount { get; init; }
        [JsonPropertyName("base"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Base { get; init; }
        [JsonPropertyName("baseUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseUom { get; init; }
        [JsonPropertyName("baseReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseReference { get; init; }
        [JsonPropertyName("baseSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseSpecialValue { get; init; }
        [JsonPropertyName("baseNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseNilReason { get; init; }
        [JsonPropertyName("baseFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BaseFlightLevel { get; init; }
        [JsonPropertyName("top"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Top { get; init; }
        [JsonPropertyName("topUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopUom { get; init; }
        [JsonPropertyName("topReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopReference { get; init; }
        [JsonPropertyName("topSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopSpecialValue { get; init; }
        [JsonPropertyName("topNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopNilReason { get; init; }
        [JsonPropertyName("topFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? TopFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_CONTOUR.</summary>
    [GeoJsonSchema("TROPOPAUSE_CONTOUR")]
    public sealed class TropopauseContourProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPOPAUSE_CONTOUR")]
        public string FeatureType { get; init; } = "TROPOPAUSE_CONTOUR";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; init; }
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; init; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPOPAUSE_SPOT_HEIGHT.</summary>
    [GeoJsonSchema("TROPOPAUSE_SPOT_HEIGHT")]
    public sealed class TropopauseSpotHeightProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPOPAUSE_SPOT_HEIGHT")]
        public string FeatureType { get; init; } = "TROPOPAUSE_SPOT_HEIGHT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("levelModification"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelModification { get; init; }
        [JsonPropertyName("level"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public double? Level { get; init; }
        [JsonPropertyName("levelUom"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelUom { get; init; }
        [JsonPropertyName("levelReference"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelReference { get; init; }
        [JsonPropertyName("levelSpecialValue"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelSpecialValue { get; init; }
        [JsonPropertyName("levelNilReason"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelNilReason { get; init; }
        [JsonPropertyName("levelFlightLevel"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? LevelFlightLevel { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType TROPICAL_CYCLONE.</summary>
    [GeoJsonSchema("TROPICAL_CYCLONE")]
    public sealed class TropicalCycloneProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("TROPICAL_CYCLONE")]
        public string FeatureType { get; init; } = "TROPICAL_CYCLONE";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Name { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType SANDSTORM.</summary>
    [GeoJsonSchema("SANDSTORM")]
    public sealed class SandstormProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("SANDSTORM")]
        public string FeatureType { get; init; } = "SANDSTORM";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }

    /// <summary>GeoJSON properties of featureType RADIATION_INCIDENT.</summary>
    [GeoJsonSchema("RADIATION_INCIDENT")]
    public sealed class RadiationIncidentProperties : IGeoJsonProperties
    {
        [JsonPropertyName("featureType"), JsonRequired, GeoJsonConst("RADIATION_INCIDENT")]
        public string FeatureType { get; init; } = "RADIATION_INCIDENT";

        [JsonPropertyName("droppedInteriorRings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? DroppedInteriorRings { get; init; }

        [JsonPropertyName("reportId"), JsonRequired] public string ReportId { get; init; } = "";
        [JsonPropertyName("reportType"), JsonRequired] public string ReportType { get; init; } = "";
        [JsonPropertyName("issueTimeUtc"), JsonRequired] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset IssueTimeUtc { get; init; }
        [JsonPropertyName("bulletinIdentifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? BulletinIdentifier { get; init; }
        [JsonPropertyName("siteName"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? SiteName { get; init; }
        [JsonPropertyName("validFromUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidFromUtc { get; init; }
        [JsonPropertyName("validUntilUtc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] [JsonConverter(typeof(GeoJsonInstantConverter))] public DateTimeOffset? ValidUntilUtc { get; init; }
    }
}
