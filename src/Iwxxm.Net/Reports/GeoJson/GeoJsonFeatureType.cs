namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The <c>featureType</c> of a GeoJSON feature, as an enumeration. It sits next to the string: the <c>FeatureType</c>
    /// property of every properties DTO, the JSON output and the schemas keep the string. The names are this library's own
    /// GeoJSON vocabulary (<see cref="GeoJsonSchemas.Names"/> lists them, plus <c>metadata</c>, which is not a featureType);
    /// IWXXM does not define them. The wire name of a member is its UPPER_SNAKE string, for example
    /// <see cref="JetstreamCorePoint"/> is <c>JETSTREAM_CORE_POINT</c>; <see cref="GeoJsonFeatureTypes.ToName"/> and
    /// <see cref="GeoJsonFeatureTypes.Parse"/> convert in both directions.
    /// <para>
    /// New members may be added in any 2.x release, so a <c>switch</c> on this type must always have a <c>default</c>
    /// branch. The numeric values never change and are never reused. Do not persist the numbers across major versions;
    /// persist the wire name.
    /// </para>
    /// </summary>
    public enum GeoJsonFeatureType
    {
        /// <summary>The featureType is absent, or is not known to this version of the library (for example one added by a later 2.x release).</summary>
        Unknown = 0,

        /// <summary>Wire name <c>SIGMET_EVOLVING_VOLUME</c>; the properties DTO is <see cref="SigmetEvolvingVolumeProperties"/>.</summary>
        SigmetEvolvingVolume = 1,

        /// <summary>Wire name <c>SIGMET_FORECAST_VOLUME</c>; the properties DTO is <see cref="SigmetForecastVolumeProperties"/>.</summary>
        SigmetForecastVolume = 2,

        /// <summary>Wire name <c>AIRMET_EVOLVING_VOLUME</c>; the properties DTO is <see cref="AirmetEvolvingVolumeProperties"/>.</summary>
        AirmetEvolvingVolume = 3,

        /// <summary>Wire name <c>TROPICAL_CYCLONE_CENTRE</c>; the properties DTO is <see cref="TropicalCycloneCentreProperties"/>.</summary>
        TropicalCycloneCentre = 4,

        /// <summary>Wire name <c>METAR_OBSERVATION</c>; the properties DTO is <see cref="MetarObservationProperties"/>.</summary>
        MetarObservation = 5,

        /// <summary>Wire name <c>SPECI_OBSERVATION</c>; the properties DTO is <see cref="SpeciObservationProperties"/>.</summary>
        SpeciObservation = 6,

        /// <summary>Wire name <c>TAF_FORECAST</c>; the properties DTO is <see cref="TafForecastProperties"/>.</summary>
        TafForecast = 7,

        /// <summary>Wire name <c>JETSTREAM</c>; the properties DTO is <see cref="JetstreamProperties"/>.</summary>
        Jetstream = 8,

        /// <summary>Wire name <c>JETSTREAM_CORE_POINT</c>; the properties DTO is <see cref="JetstreamCorePointProperties"/>.</summary>
        JetstreamCorePoint = 9,

        /// <summary>Wire name <c>CLOUD</c>; the properties DTO is <see cref="CloudProperties"/>.</summary>
        Cloud = 10,

        /// <summary>Wire name <c>TURBULENCE</c>; the properties DTO is <see cref="TurbulenceProperties"/>.</summary>
        Turbulence = 11,

        /// <summary>Wire name <c>AIRFRAME_ICING</c>; the properties DTO is <see cref="AirframeIcingProperties"/>.</summary>
        AirframeIcing = 12,

        /// <summary>Wire name <c>TROPOPAUSE_CONTOUR</c>; the properties DTO is <see cref="TropopauseContourProperties"/>.</summary>
        TropopauseContour = 13,

        /// <summary>Wire name <c>TROPOPAUSE_SPOT_HEIGHT</c>; the properties DTO is <see cref="TropopauseSpotHeightProperties"/>.</summary>
        TropopauseSpotHeight = 14,

        /// <summary>Wire name <c>TROPICAL_CYCLONE</c>; the properties DTO is <see cref="TropicalCycloneProperties"/>.</summary>
        TropicalCyclone = 15,

        /// <summary>Wire name <c>SANDSTORM</c>; the properties DTO is <see cref="SandstormProperties"/>.</summary>
        Sandstorm = 16,

        /// <summary>Wire name <c>RADIATION_INCIDENT</c>; the properties DTO is <see cref="RadiationIncidentProperties"/>.</summary>
        RadiationIncident = 17,

        /// <summary>Wire name <c>SPACE_WEATHER_ANALYSIS_NIL</c>; the properties DTO is <see cref="SpaceWeatherAnalysisNilProperties"/>.</summary>
        SpaceWeatherAnalysisNil = 18,

        /// <summary>Wire name <c>SPACE_WEATHER_REGION</c>; the properties DTO is <see cref="SpaceWeatherRegionProperties"/>.</summary>
        SpaceWeatherRegion = 19,

        /// <summary>Wire name <c>TC_OBSERVATION</c>; the properties DTO is <see cref="TcObservationProperties"/>.</summary>
        TcObservation = 20,

        /// <summary>Wire name <c>TC_FORECAST</c>; the properties DTO is <see cref="TcForecastProperties"/>.</summary>
        TcForecast = 21,

        /// <summary>Wire name <c>TC_CUMULONIMBUS_CLOUD</c>; the properties DTO is <see cref="TcCumulonimbusCloudProperties"/>.</summary>
        TcCumulonimbusCloud = 22,

        /// <summary>Wire name <c>TC_TRACK</c>; the properties DTO is <see cref="TcTrackProperties"/>.</summary>
        TcTrack = 23,

        /// <summary>Wire name <c>VONA_VOLCANO</c>; the properties DTO is <see cref="VonaVolcanoProperties"/>.</summary>
        VonaVolcano = 24,

        /// <summary>Wire name <c>VOLCANO</c>; the properties DTO is <see cref="VolcanoProperties"/>.</summary>
        Volcano = 25,

        /// <summary>Wire name <c>ASH_CONCENTRATION_CLOUD</c>; the properties DTO is <see cref="AshConcentrationCloudProperties"/>.</summary>
        AshConcentrationCloud = 26,

        /// <summary>Wire name <c>OBSERVED_ASH_CLOUD</c>; the properties DTO is <see cref="ObservedAshCloudProperties"/>.</summary>
        ObservedAshCloud = 27,

        /// <summary>Wire name <c>FORECAST_ASH_CLOUD</c>; the properties DTO is <see cref="ForecastAshCloudProperties"/>.</summary>
        ForecastAshCloud = 28,

        /// <summary>Wire name <c>OBSERVED_ASH_CONDITIONS</c>; the properties DTO is <see cref="ObservedAshConditionsProperties"/>.</summary>
        ObservedAshConditions = 29,

        /// <summary>Wire name <c>FORECAST_ASH_CONDITIONS</c>; the properties DTO is <see cref="ForecastAshConditionsProperties"/>.</summary>
        ForecastAshConditions = 30,

        /// <summary>Wire name <c>ERUPTING_VOLCANO</c>; the properties DTO is <see cref="EruptingVolcanoProperties"/>.</summary>
        EruptingVolcano = 31,
    }
}
