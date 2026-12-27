using System;
using System.Collections.Generic;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>A WAFS jet stream: its axis, its core level and its maximum wind (GeoJSON <c>JETSTREAM</c>).</summary>
    internal sealed class JetStreamFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public JetStreamFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, IReadOnlyList<GeoCoordinate> axisTrajectory,
            VerticalLimit coreLevel, Speed maxWindSpeed)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            AxisTrajectory = axisTrajectory;
            CoreLevel = coreLevel;
            MaxWindSpeed = maxWindSpeed;
        }

        /// <summary>Always <c>JETSTREAM</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.Jetstream;

        /// <summary>The axis of the jet, as a line of positions.</summary>
        public IReadOnlyList<GeoCoordinate> AxisTrajectory { get; }

        /// <summary>The level of the core.</summary>
        public VerticalLimit CoreLevel { get; }

        /// <summary>The maximum wind speed of the core.</summary>
        public Speed MaxWindSpeed { get; }
    }

    /// <summary>A point of the core of a WAFS jet stream (GeoJSON <c>JETSTREAM_CORE_POINT</c>).</summary>
    internal sealed class JetStreamCorePointFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public JetStreamCorePointFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, string parentJetStreamId, GeoCoordinate location,
            VerticalLimit level, Speed windSpeed, VerticalLimit? lowerIsotachLevel, VerticalLimit? upperIsotachLevel)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            ParentJetStreamId = parentJetStreamId;
            Location = location;
            Level = level;
            WindSpeed = windSpeed;
            LowerIsotachLevel = lowerIsotachLevel;
            UpperIsotachLevel = upperIsotachLevel;
        }

        /// <summary>Always <c>JETSTREAM_CORE_POINT</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.JetstreamCorePoint;

        /// <summary>The identifier of the jet stream this point belongs to.</summary>
        public string ParentJetStreamId { get; }

        /// <summary>The position of the point.</summary>
        public GeoCoordinate Location { get; }

        /// <summary>The level of the point.</summary>
        public VerticalLimit Level { get; }

        /// <summary>The wind speed at the point.</summary>
        public Speed WindSpeed { get; }

        /// <summary>The level of the 80 kt isotach below the maximum wind, when reported.</summary>
        public VerticalLimit? LowerIsotachLevel { get; }

        /// <summary>The level of the 80 kt isotach above the maximum wind, when reported.</summary>
        public VerticalLimit? UpperIsotachLevel { get; }
    }

    /// <summary>A cloud area of a WAFS chart (GeoJSON <c>CLOUD</c>).</summary>
    internal sealed class CloudFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public CloudFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, IReadOnlyList<GeoSurface> areas,
            CodeListValue<CloudDistributionCode>? distribution, CodeListValue<CloudTypeCode>? cloudType,
            VerticalLimit? baseLimit, VerticalLimit top)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Areas = areas;
            Distribution = distribution;
            CloudType = cloudType;
            Base = baseLimit;
            Top = top;
        }

        /// <summary>Always <c>CLOUD</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.Cloud;

        /// <summary>The areas of the cloud.</summary>
        public IReadOnlyList<GeoSurface> Areas { get; }

        /// <summary>The distribution of the cloud, as reported (<c>null</c> when not reported).</summary>
        public CodeListValue<CloudDistributionCode>? Distribution { get; }

        /// <summary>The cloud type, as reported (<c>null</c> when not reported).</summary>
        public CodeListValue<CloudTypeCode>? CloudType { get; }

        /// <summary>The base, or <c>null</c> when the base is not reported.</summary>
        public VerticalLimit? Base { get; }

        /// <summary>The top of the cloud.</summary>
        public VerticalLimit Top { get; }
    }

    /// <summary>A turbulence area of a WAFS chart (GeoJSON <c>TURBULENCE</c>).</summary>
    internal sealed class TurbulenceFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public TurbulenceFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, IReadOnlyList<GeoSurface> areas,
            CodeListValue<TurbulenceDegreeCode>? degree, VerticalLimit? baseLimit, VerticalLimit top)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Areas = areas;
            Degree = degree;
            Base = baseLimit;
            Top = top;
        }

        /// <summary>Always <c>TURBULENCE</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.Turbulence;

        /// <summary>The areas of the turbulence.</summary>
        public IReadOnlyList<GeoSurface> Areas { get; }

        /// <summary>The degree of turbulence, as reported (<c>null</c> when not reported).</summary>
        public CodeListValue<TurbulenceDegreeCode>? Degree { get; }

        /// <summary>The base, or <c>null</c> when not reported.</summary>
        public VerticalLimit? Base { get; }

        /// <summary>The top.</summary>
        public VerticalLimit Top { get; }
    }

    /// <summary>An airframe icing area of a WAFS chart (GeoJSON <c>AIRFRAME_ICING</c>).</summary>
    internal sealed class AirframeIcingFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public AirframeIcingFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, IReadOnlyList<GeoSurface> areas,
            CodeListValue<IcingDegreeCode>? degree, VerticalLimit? baseLimit, VerticalLimit top)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Areas = areas;
            Degree = degree;
            Base = baseLimit;
            Top = top;
        }

        /// <summary>Always <c>AIRFRAME_ICING</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.AirframeIcing;

        /// <summary>The areas of the icing.</summary>
        public IReadOnlyList<GeoSurface> Areas { get; }

        /// <summary>The degree of icing, as reported (<c>null</c> when not reported).</summary>
        public CodeListValue<IcingDegreeCode>? Degree { get; }

        /// <summary>The base, or <c>null</c> when not reported.</summary>
        public VerticalLimit? Base { get; }

        /// <summary>The top of the icing.</summary>
        public VerticalLimit Top { get; }
    }

    /// <summary>The contour of a tropopause level of a WAFS chart (GeoJSON <c>TROPOPAUSE_CONTOUR</c>).</summary>
    internal sealed class TropopauseContourFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public TropopauseContourFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoPolygon contour, string? levelModification,
            VerticalLimit? level)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Contour = contour;
            LevelModification = levelModification;
            Level = level;
        }

        /// <summary>Always <c>TROPOPAUSE_CONTOUR</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.TropopauseContour;

        /// <summary>The contour of the tropopause level.</summary>
        public GeoPolygon Contour { get; }

        /// <summary>The level type of the tropopause (for example high or low), as reported.</summary>
        public string? LevelModification { get; }

        /// <summary>The level of the contour, when reported.</summary>
        public VerticalLimit? Level { get; }
    }

    /// <summary>A spot height of a tropopause of a WAFS chart (GeoJSON <c>TROPOPAUSE_SPOT_HEIGHT</c>).</summary>
    internal sealed class TropopauseSpotHeightFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public TropopauseSpotHeightFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoCoordinate location, string? levelModification,
            VerticalLimit level)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Location = location;
            LevelModification = levelModification;
            Level = level;
        }

        /// <summary>Always <c>TROPOPAUSE_SPOT_HEIGHT</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.TropopauseSpotHeight;

        /// <summary>The position of the spot height.</summary>
        public GeoCoordinate Location { get; }

        /// <summary>The level type of the tropopause, as reported.</summary>
        public string? LevelModification { get; }

        /// <summary>The height of the tropopause at the spot.</summary>
        public VerticalLimit Level { get; }
    }

    /// <summary>A volcano of a WAFS chart (GeoJSON <c>VOLCANO</c>).</summary>
    internal sealed class VolcanoFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public VolcanoFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoCoordinate position, string? name, string? iavceiNumber)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Position = position;
            Name = name;
            IavceiNumber = iavceiNumber;
        }

        /// <summary>Always <c>VOLCANO</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.Volcano;

        /// <summary>The position of the volcano.</summary>
        public GeoCoordinate Position { get; }

        /// <summary>The name of the volcano, or <c>null</c>.</summary>
        public string? Name { get; }

        /// <summary>The IAVCEI number of the volcano, or <c>null</c>.</summary>
        public string? IavceiNumber { get; }
    }

    /// <summary>A tropical cyclone of a WAFS chart (GeoJSON <c>TROPICAL_CYCLONE</c>).</summary>
    internal sealed class TropicalCycloneFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public TropicalCycloneFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoCoordinate position, string name)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Position = position;
            Name = name;
        }

        /// <summary>Always <c>TROPICAL_CYCLONE</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.TropicalCyclone;

        /// <summary>The position of the cyclone.</summary>
        public GeoCoordinate Position { get; }

        /// <summary>The name of the cyclone.</summary>
        public string Name { get; }
    }

    /// <summary>A sandstorm of a WAFS chart (GeoJSON <c>SANDSTORM</c>).</summary>
    internal sealed class SandstormFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public SandstormFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoCoordinate position)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Position = position;
        }

        /// <summary>Always <c>SANDSTORM</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.Sandstorm;

        /// <summary>The position of the sandstorm.</summary>
        public GeoCoordinate Position { get; }
    }

    /// <summary>A radiation incident of a WAFS chart (GeoJSON <c>RADIATION_INCIDENT</c>).</summary>
    internal sealed class RadiationIncidentFeature : SigwxFeature
    {
        /// <summary>Creates the feature. See <see cref="SigwxFeature"/> for the common arguments.</summary>
        public RadiationIncidentFeature(string id, string reportId, DateTimeOffset issueTimeUtc, DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc, string? bulletinIdentifier, GeoCoordinate position, string? siteName)
            : base(id, reportId, issueTimeUtc, validFromUtc, validUntilUtc, bulletinIdentifier)
        {
            Position = position;
            SiteName = siteName;
        }

        /// <summary>Always <c>RADIATION_INCIDENT</c>.</summary>
        public override string FeatureType => GeoJsonFeatureTypeNames.RadiationIncident;

        /// <summary>The position of the incident.</summary>
        public GeoCoordinate Position { get; }

        /// <summary>The name of the site, or <c>null</c>.</summary>
        public string? SiteName { get; }
    }
}
