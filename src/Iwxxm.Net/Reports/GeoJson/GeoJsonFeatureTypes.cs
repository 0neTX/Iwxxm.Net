using System;
using System.Collections.Generic;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Converts between <see cref="GeoJsonFeatureType"/> and the <c>featureType</c> string of a GeoJSON feature. The match
    /// is case-sensitive and ordinal. The table is explicit (no reflection).
    /// </summary>
    public static class GeoJsonFeatureTypes
    {
        private static readonly IReadOnlyDictionary<GeoJsonFeatureType, string> Names = new Dictionary<GeoJsonFeatureType, string>
        {
            [GeoJsonFeatureType.SigmetEvolvingVolume] = "SIGMET_EVOLVING_VOLUME",
            [GeoJsonFeatureType.SigmetForecastVolume] = "SIGMET_FORECAST_VOLUME",
            [GeoJsonFeatureType.AirmetEvolvingVolume] = "AIRMET_EVOLVING_VOLUME",
            [GeoJsonFeatureType.TropicalCycloneCentre] = "TROPICAL_CYCLONE_CENTRE",
            [GeoJsonFeatureType.MetarObservation] = "METAR_OBSERVATION",
            [GeoJsonFeatureType.SpeciObservation] = "SPECI_OBSERVATION",
            [GeoJsonFeatureType.TafForecast] = "TAF_FORECAST",
            [GeoJsonFeatureType.Jetstream] = "JETSTREAM",
            [GeoJsonFeatureType.JetstreamCorePoint] = "JETSTREAM_CORE_POINT",
            [GeoJsonFeatureType.Cloud] = "CLOUD",
            [GeoJsonFeatureType.Turbulence] = "TURBULENCE",
            [GeoJsonFeatureType.AirframeIcing] = "AIRFRAME_ICING",
            [GeoJsonFeatureType.TropopauseContour] = "TROPOPAUSE_CONTOUR",
            [GeoJsonFeatureType.TropopauseSpotHeight] = "TROPOPAUSE_SPOT_HEIGHT",
            [GeoJsonFeatureType.TropicalCyclone] = "TROPICAL_CYCLONE",
            [GeoJsonFeatureType.Sandstorm] = "SANDSTORM",
            [GeoJsonFeatureType.RadiationIncident] = "RADIATION_INCIDENT",
            [GeoJsonFeatureType.SpaceWeatherAnalysisNil] = "SPACE_WEATHER_ANALYSIS_NIL",
            [GeoJsonFeatureType.SpaceWeatherRegion] = "SPACE_WEATHER_REGION",
            [GeoJsonFeatureType.TcObservation] = "TC_OBSERVATION",
            [GeoJsonFeatureType.TcForecast] = "TC_FORECAST",
            [GeoJsonFeatureType.TcCumulonimbusCloud] = "TC_CUMULONIMBUS_CLOUD",
            [GeoJsonFeatureType.TcTrack] = "TC_TRACK",
            [GeoJsonFeatureType.VonaVolcano] = "VONA_VOLCANO",
            [GeoJsonFeatureType.Volcano] = "VOLCANO",
            [GeoJsonFeatureType.AshConcentrationCloud] = "ASH_CONCENTRATION_CLOUD",
            [GeoJsonFeatureType.ObservedAshCloud] = "OBSERVED_ASH_CLOUD",
            [GeoJsonFeatureType.ForecastAshCloud] = "FORECAST_ASH_CLOUD",
            [GeoJsonFeatureType.ObservedAshConditions] = "OBSERVED_ASH_CONDITIONS",
            [GeoJsonFeatureType.ForecastAshConditions] = "FORECAST_ASH_CONDITIONS",
            [GeoJsonFeatureType.EruptingVolcano] = "ERUPTING_VOLCANO",
        };

        private static readonly IReadOnlyDictionary<string, GeoJsonFeatureType> ByName = BuildByName();

        /// <summary>Returns the wire name (the <c>featureType</c> string) of a member, for example <c>JETSTREAM</c>.</summary>
        /// <param name="featureType">A member other than <see cref="GeoJsonFeatureType.Unknown"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="featureType"/> is <see cref="GeoJsonFeatureType.Unknown"/> or not a defined member.</exception>
        public static string ToName(GeoJsonFeatureType featureType)
        {
            if (Names.TryGetValue(featureType, out string? name) && name != null)
            {
                return name;
            }

            throw new ArgumentOutOfRangeException(nameof(featureType), featureType, "The value has no featureType name.");
        }

        /// <summary>
        /// Returns the member of a wire name, or <see cref="GeoJsonFeatureType.Unknown"/> when the text is <c>null</c>, empty,
        /// differs in case, or is not a featureType of this version of the library. It never throws.
        /// </summary>
        /// <param name="name">A <c>featureType</c> string, for example <c>JETSTREAM</c>.</param>
        public static GeoJsonFeatureType Parse(string? name) => TryParse(name, out GeoJsonFeatureType featureType) ? featureType : GeoJsonFeatureType.Unknown;

        /// <summary>Converts a wire name to its member.</summary>
        /// <param name="name">A <c>featureType</c> string, for example <c>JETSTREAM</c>.</param>
        /// <param name="featureType">The member; <see cref="GeoJsonFeatureType.Unknown"/> when the method returns <c>false</c>.</param>
        /// <returns><c>true</c> when <paramref name="name"/> is a featureType of this version of the library.</returns>
        public static bool TryParse(string? name, out GeoJsonFeatureType featureType)
        {
            if (name != null && ByName.TryGetValue(name, out featureType))
            {
                return true;
            }

            featureType = GeoJsonFeatureType.Unknown;
            return false;
        }

        private static IReadOnlyDictionary<string, GeoJsonFeatureType> BuildByName()
        {
            var byName = new Dictionary<string, GeoJsonFeatureType>(StringComparer.Ordinal);
            foreach (KeyValuePair<GeoJsonFeatureType, string> pair in Names)
            {
                byName.Add(pair.Value, pair.Key);
            }

            return byName;
        }
    }
}
