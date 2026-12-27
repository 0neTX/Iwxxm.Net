using System;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The single table of the featureType vocabulary: one row per <see cref="GeoJsonFeatureType"/> member, with its wire name
    /// (<see cref="GeoJsonFeatureTypeNames"/>) and the properties DTO. <see cref="GeoJsonFeatureTypes"/> and
    /// <see cref="GeoJsonPropertyTypes"/> are derived from it (no reflection). To add a featureType: add the enum member, the
    /// name constant, the DTO class and one row here.
    /// </summary>
    internal static class GeoJsonFeatureTypeTable
    {
        /// <summary>One row per featureType.</summary>
        public static readonly (GeoJsonFeatureType Member, string Name, Type Dto)[] Rows =
        {
            (GeoJsonFeatureType.SigmetEvolvingVolume, GeoJsonFeatureTypeNames.SigmetEvolvingVolume, typeof(SigmetEvolvingVolumeProperties)),
            (GeoJsonFeatureType.SigmetForecastVolume, GeoJsonFeatureTypeNames.SigmetForecastVolume, typeof(SigmetForecastVolumeProperties)),
            (GeoJsonFeatureType.AirmetEvolvingVolume, GeoJsonFeatureTypeNames.AirmetEvolvingVolume, typeof(AirmetEvolvingVolumeProperties)),
            (GeoJsonFeatureType.TropicalCycloneCentre, GeoJsonFeatureTypeNames.TropicalCycloneCentre, typeof(TropicalCycloneCentreProperties)),
            (GeoJsonFeatureType.MetarObservation, GeoJsonFeatureTypeNames.MetarObservation, typeof(MetarObservationProperties)),
            (GeoJsonFeatureType.SpeciObservation, GeoJsonFeatureTypeNames.SpeciObservation, typeof(SpeciObservationProperties)),
            (GeoJsonFeatureType.TafForecast, GeoJsonFeatureTypeNames.TafForecast, typeof(TafForecastProperties)),
            (GeoJsonFeatureType.Jetstream, GeoJsonFeatureTypeNames.Jetstream, typeof(JetstreamProperties)),
            (GeoJsonFeatureType.JetstreamCorePoint, GeoJsonFeatureTypeNames.JetstreamCorePoint, typeof(JetstreamCorePointProperties)),
            (GeoJsonFeatureType.Cloud, GeoJsonFeatureTypeNames.Cloud, typeof(CloudProperties)),
            (GeoJsonFeatureType.Turbulence, GeoJsonFeatureTypeNames.Turbulence, typeof(TurbulenceProperties)),
            (GeoJsonFeatureType.AirframeIcing, GeoJsonFeatureTypeNames.AirframeIcing, typeof(AirframeIcingProperties)),
            (GeoJsonFeatureType.TropopauseContour, GeoJsonFeatureTypeNames.TropopauseContour, typeof(TropopauseContourProperties)),
            (GeoJsonFeatureType.TropopauseSpotHeight, GeoJsonFeatureTypeNames.TropopauseSpotHeight, typeof(TropopauseSpotHeightProperties)),
            (GeoJsonFeatureType.TropicalCyclone, GeoJsonFeatureTypeNames.TropicalCyclone, typeof(TropicalCycloneProperties)),
            (GeoJsonFeatureType.Sandstorm, GeoJsonFeatureTypeNames.Sandstorm, typeof(SandstormProperties)),
            (GeoJsonFeatureType.RadiationIncident, GeoJsonFeatureTypeNames.RadiationIncident, typeof(RadiationIncidentProperties)),
            (GeoJsonFeatureType.SpaceWeatherAnalysisNil, GeoJsonFeatureTypeNames.SpaceWeatherAnalysisNil, typeof(SpaceWeatherAnalysisNilProperties)),
            (GeoJsonFeatureType.SpaceWeatherRegion, GeoJsonFeatureTypeNames.SpaceWeatherRegion, typeof(SpaceWeatherRegionProperties)),
            (GeoJsonFeatureType.TcObservation, GeoJsonFeatureTypeNames.TcObservation, typeof(TcObservationProperties)),
            (GeoJsonFeatureType.TcForecast, GeoJsonFeatureTypeNames.TcForecast, typeof(TcForecastProperties)),
            (GeoJsonFeatureType.TcCumulonimbusCloud, GeoJsonFeatureTypeNames.TcCumulonimbusCloud, typeof(TcCumulonimbusCloudProperties)),
            (GeoJsonFeatureType.TcTrack, GeoJsonFeatureTypeNames.TcTrack, typeof(TcTrackProperties)),
            (GeoJsonFeatureType.VonaVolcano, GeoJsonFeatureTypeNames.VonaVolcano, typeof(VonaVolcanoProperties)),
            (GeoJsonFeatureType.Volcano, GeoJsonFeatureTypeNames.Volcano, typeof(VolcanoProperties)),
            (GeoJsonFeatureType.AshConcentrationCloud, GeoJsonFeatureTypeNames.AshConcentrationCloud, typeof(AshConcentrationCloudProperties)),
            (GeoJsonFeatureType.ObservedAshCloud, GeoJsonFeatureTypeNames.ObservedAshCloud, typeof(ObservedAshCloudProperties)),
            (GeoJsonFeatureType.ForecastAshCloud, GeoJsonFeatureTypeNames.ForecastAshCloud, typeof(ForecastAshCloudProperties)),
            (GeoJsonFeatureType.ObservedAshConditions, GeoJsonFeatureTypeNames.ObservedAshConditions, typeof(ObservedAshConditionsProperties)),
            (GeoJsonFeatureType.ForecastAshConditions, GeoJsonFeatureTypeNames.ForecastAshConditions, typeof(ForecastAshConditionsProperties)),
            (GeoJsonFeatureType.EruptingVolcano, GeoJsonFeatureTypeNames.EruptingVolcano, typeof(EruptingVolcanoProperties)),
        };
    }
}
