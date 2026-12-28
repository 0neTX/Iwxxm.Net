namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The <c>featureType</c> names of the GeoJSON contract, written once. Every properties DTO attribute and getter, the
    /// enum map, the DTO map and the builders refer to these constants; <see cref="GeoJsonFeatureTypeTable"/> is the single table
    /// that ties each name to its <see cref="GeoJsonFeatureType"/> member and its properties DTO.
    /// </summary>
    internal static class GeoJsonFeatureTypeNames
    {
        /// <summary>The name <c>SIGMET_EVOLVING_VOLUME</c>.</summary>
        public const string SigmetEvolvingVolume = "SIGMET_EVOLVING_VOLUME";

        /// <summary>The name <c>SIGMET_FORECAST_VOLUME</c>.</summary>
        public const string SigmetForecastVolume = "SIGMET_FORECAST_VOLUME";

        /// <summary>The name <c>AIRMET_EVOLVING_VOLUME</c>.</summary>
        public const string AirmetEvolvingVolume = "AIRMET_EVOLVING_VOLUME";

        /// <summary>The name <c>TROPICAL_CYCLONE_CENTRE</c>.</summary>
        public const string TropicalCycloneCentre = "TROPICAL_CYCLONE_CENTRE";

        /// <summary>The name <c>METAR_OBSERVATION</c>.</summary>
        public const string MetarObservation = "METAR_OBSERVATION";

        /// <summary>The name <c>SPECI_OBSERVATION</c>.</summary>
        public const string SpeciObservation = "SPECI_OBSERVATION";

        /// <summary>The name <c>TAF_FORECAST</c>.</summary>
        public const string TafForecast = "TAF_FORECAST";

        /// <summary>The name <c>JETSTREAM</c>.</summary>
        public const string Jetstream = "JETSTREAM";

        /// <summary>The name <c>JETSTREAM_CORE_POINT</c>.</summary>
        public const string JetstreamCorePoint = "JETSTREAM_CORE_POINT";

        /// <summary>The name <c>CLOUD</c>.</summary>
        public const string Cloud = "CLOUD";

        /// <summary>The name <c>TURBULENCE</c>.</summary>
        public const string Turbulence = "TURBULENCE";

        /// <summary>The name <c>AIRFRAME_ICING</c>.</summary>
        public const string AirframeIcing = "AIRFRAME_ICING";

        /// <summary>The name <c>TROPOPAUSE_CONTOUR</c>.</summary>
        public const string TropopauseContour = "TROPOPAUSE_CONTOUR";

        /// <summary>The name <c>TROPOPAUSE_SPOT_HEIGHT</c>.</summary>
        public const string TropopauseSpotHeight = "TROPOPAUSE_SPOT_HEIGHT";

        /// <summary>The name <c>TROPICAL_CYCLONE</c>.</summary>
        public const string TropicalCyclone = "TROPICAL_CYCLONE";

        /// <summary>The name <c>SANDSTORM</c>.</summary>
        public const string Sandstorm = "SANDSTORM";

        /// <summary>The name <c>RADIATION_INCIDENT</c>.</summary>
        public const string RadiationIncident = "RADIATION_INCIDENT";

        /// <summary>The name <c>SPACE_WEATHER_ANALYSIS_NIL</c>.</summary>
        public const string SpaceWeatherAnalysisNil = "SPACE_WEATHER_ANALYSIS_NIL";

        /// <summary>The name <c>SPACE_WEATHER_REGION</c>.</summary>
        public const string SpaceWeatherRegion = "SPACE_WEATHER_REGION";

        /// <summary>The name <c>TC_OBSERVATION</c>.</summary>
        public const string TcObservation = "TC_OBSERVATION";

        /// <summary>The name <c>TC_FORECAST</c>.</summary>
        public const string TcForecast = "TC_FORECAST";

        /// <summary>The name <c>TC_CUMULONIMBUS_CLOUD</c>.</summary>
        public const string TcCumulonimbusCloud = "TC_CUMULONIMBUS_CLOUD";

        /// <summary>The name <c>TC_TRACK</c>.</summary>
        public const string TcTrack = "TC_TRACK";

        /// <summary>The name <c>VONA_VOLCANO</c>.</summary>
        public const string VonaVolcano = "VONA_VOLCANO";

        /// <summary>The name <c>VOLCANO</c>.</summary>
        public const string Volcano = "VOLCANO";

        /// <summary>The name <c>ASH_CONCENTRATION_CLOUD</c>.</summary>
        public const string AshConcentrationCloud = "ASH_CONCENTRATION_CLOUD";

        /// <summary>The name <c>OBSERVED_ASH_CLOUD</c>.</summary>
        public const string ObservedAshCloud = "OBSERVED_ASH_CLOUD";

        /// <summary>The name <c>FORECAST_ASH_CLOUD</c>.</summary>
        public const string ForecastAshCloud = "FORECAST_ASH_CLOUD";

        /// <summary>The name <c>OBSERVED_ASH_CONDITIONS</c>.</summary>
        public const string ObservedAshConditions = "OBSERVED_ASH_CONDITIONS";

        /// <summary>The name <c>FORECAST_ASH_CONDITIONS</c>.</summary>
        public const string ForecastAshConditions = "FORECAST_ASH_CONDITIONS";

        /// <summary>The name <c>ERUPTING_VOLCANO</c>.</summary>
        public const string EruptingVolcano = "ERUPTING_VOLCANO";
    }
}
