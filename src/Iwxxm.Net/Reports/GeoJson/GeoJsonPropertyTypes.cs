using System;
using System.Collections.Generic;
using System.Linq;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The properties DTO of each <c>featureType</c>. The table is explicit (no reflection in the Domain layer); a test checks
    /// that it lists every DTO that declares a <c>featureType</c> through <see cref="GeoJsonSchemaAttribute"/>.
    /// </summary>
    internal static class GeoJsonPropertyTypes
    {
        private static readonly IReadOnlyDictionary<string, Type> ByFeatureType = new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            ["SIGMET_EVOLVING_VOLUME"] = typeof(SigmetEvolvingVolumeProperties),
            ["SIGMET_FORECAST_VOLUME"] = typeof(SigmetForecastVolumeProperties),
            ["AIRMET_EVOLVING_VOLUME"] = typeof(AirmetEvolvingVolumeProperties),
            ["TROPICAL_CYCLONE_CENTRE"] = typeof(TropicalCycloneCentreProperties),
            ["METAR_OBSERVATION"] = typeof(MetarObservationProperties),
            ["SPECI_OBSERVATION"] = typeof(SpeciObservationProperties),
            ["TAF_FORECAST"] = typeof(TafForecastProperties),
            ["JETSTREAM"] = typeof(JetstreamProperties),
            ["JETSTREAM_CORE_POINT"] = typeof(JetstreamCorePointProperties),
            ["CLOUD"] = typeof(CloudProperties),
            ["TURBULENCE"] = typeof(TurbulenceProperties),
            ["AIRFRAME_ICING"] = typeof(AirframeIcingProperties),
            ["TROPOPAUSE_CONTOUR"] = typeof(TropopauseContourProperties),
            ["TROPOPAUSE_SPOT_HEIGHT"] = typeof(TropopauseSpotHeightProperties),
            ["TROPICAL_CYCLONE"] = typeof(TropicalCycloneProperties),
            ["SANDSTORM"] = typeof(SandstormProperties),
            ["RADIATION_INCIDENT"] = typeof(RadiationIncidentProperties),
            ["SPACE_WEATHER_ANALYSIS_NIL"] = typeof(SpaceWeatherAnalysisNilProperties),
            ["SPACE_WEATHER_REGION"] = typeof(SpaceWeatherRegionProperties),
            ["TC_OBSERVATION"] = typeof(TcObservationProperties),
            ["TC_FORECAST"] = typeof(TcForecastProperties),
            ["TC_CUMULONIMBUS_CLOUD"] = typeof(TcCumulonimbusCloudProperties),
            ["TC_TRACK"] = typeof(TcTrackProperties),
            ["VONA_VOLCANO"] = typeof(VonaVolcanoProperties),
            ["VOLCANO"] = typeof(VolcanoProperties),
            ["ASH_CONCENTRATION_CLOUD"] = typeof(AshConcentrationCloudProperties),
            ["OBSERVED_ASH_CLOUD"] = typeof(ObservedAshCloudProperties),
            ["FORECAST_ASH_CLOUD"] = typeof(ForecastAshCloudProperties),
            ["OBSERVED_ASH_CONDITIONS"] = typeof(ObservedAshConditionsProperties),
            ["FORECAST_ASH_CONDITIONS"] = typeof(ForecastAshConditionsProperties),
            ["ERUPTING_VOLCANO"] = typeof(EruptingVolcanoProperties),
        };

        private static readonly IReadOnlyDictionary<Type, string> ByType = ByFeatureType.ToDictionary(pair => pair.Value, pair => pair.Key);

        /// <summary>Every <c>featureType</c> the library produces, with the DTO of its properties.</summary>
        public static IReadOnlyDictionary<string, Type> All => ByFeatureType;

        /// <summary>The properties DTO of a featureType.</summary>
        /// <exception cref="InvalidOperationException">No DTO declares the featureType.</exception>
        public static Type For(string featureType) =>
            TryFor(featureType, out Type? type)
                ? type!
                : throw new InvalidOperationException($"No GeoJSON properties contract declares the featureType '{featureType}'.");

        /// <summary>The properties DTO of a featureType, when one declares it.</summary>
        public static bool TryFor(string featureType, out Type? type)
        {
            if (ByFeatureType.TryGetValue(featureType, out Type? found))
            {
                type = found;
                return true;
            }

            type = null;
            return false;
        }

        /// <summary>The <c>featureType</c> of a properties DTO, or <c>null</c> for a type that is not the properties of a feature.</summary>
        public static string? FeatureTypeOf(Type dto) => ByType.TryGetValue(dto, out string? featureType) ? featureType : null;
    }
}
