using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>
    /// The typed views of a GeoPackage, one per group of feature types that have the same keys and the same geometry table.
    /// </summary>
    /// <remarks>
    /// <para>The views are static data: the columns of a view are those below whatever a document holds, and a view is created
    /// only when the document has features of its types. A view reads the <c>properties</c> JSON of the base table with
    /// <c>json_extract</c> (SQLite's JSON functions) and never changes the base table. Every expression is a <c>CAST</c> to
    /// <c>INTEGER</c>, <c>REAL</c> or <c>TEXT</c>, which is what makes the type of the column visible to GDAL and to the
    /// GeoPackage validator.</para>
    /// <para>The rules for the columns: a column is the snake_case form of the key it reads and holds the value as reported; a
    /// measure also has its unit, vertical reference, special value and nil reason as reported; a column with a unit suffix
    /// (<c>_kt</c>, <c>_fl</c>, <c>_m</c>) is computed, only where the conversion is exact, and is NULL for a unit it does not know;
    /// a flight level is read only from a value in FL, never from a height in metres or feet. An instant is the text of the
    /// property in the format of <c>issue_time_utc</c>, as TEXT (a view column cannot be declared <c>DATETIME</c> by an expression).
    /// A list is the JSON fragment as text. The keys a builder writes for a feature type are each a column or are listed, with the
    /// reason, in <see cref="GeoPackageViewDefinition.NotPromoted"/>; a test fails when a key is in neither.</para>
    /// </remarks>
    internal static class GeoPackageViewRegistry
    {
        private const string Points = GeoPackageDataTables.PointsTable;
        private const string Lines = GeoPackageDataTables.LinesTable;
        private const string Polygons = GeoPackageDataTables.PolygonsTable;

        private const string PointType = "POINT";
        private const string LineType = "MULTILINESTRING";
        private const string PolygonType = "MULTIPOLYGON";

        /// <summary>Every view, in the order they are written.</summary>
        internal static IReadOnlyList<GeoPackageViewDefinition> Views { get; } = Build();

        /// <summary>The view that has the features of <paramref name="featureType"/> in <paramref name="baseTable"/>, or <c>null</c>.</summary>
        internal static GeoPackageViewDefinition? Find(string featureType, string baseTable) =>
            Views.FirstOrDefault(v => v.BaseTable == baseTable && v.FeatureTypes.Contains(featureType));

        private static IReadOnlyList<GeoPackageViewDefinition> Build()
        {
            var views = new List<GeoPackageViewDefinition>();

            // WAFS significant weather (SIGWX)
            views.Add(new GeoPackageViewBuilder("jetstream_axes", "SIGWX jet stream axes (lines)", Lines, LineType, NameOf(GeoJsonFeatureType.Jetstream))
                .Vertical("coreLevel", "Core level")
                .Speed("maxWindSpeed", "Max wind speed")
                .Build());

            views.Add(new GeoPackageViewBuilder("jetstream_symbols", "SIGWX jet stream wind symbols at the core points (points)", Points, PointType, NameOf(GeoJsonFeatureType.JetstreamCorePoint))
                .Text("parentJetStreamId", "Jet stream ID", "Identifier of the jet stream the symbol belongs to (feature_id of its axis)")
                .Vertical("level", "Level")
                .Speed("windSpeed", "Wind speed")
                .Vertical("lowerIsotachLevel", "Lower isotach")
                .Vertical("upperIsotachLevel", "Upper isotach")
                .Build());

            views.Add(new GeoPackageViewBuilder("clouds", "SIGWX cloud areas (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.Cloud))
                .Text("cloudAmountUri", "Amount URI", "Code list URI of the cloud amount (distribution)")
                .Text("distributionCode", "Distribution", "Name of the cloud distribution code, for example OCNL or FRQ; Unknown when not reported")
                .Integer("distributionNumericCode", "Distribution number", "WMO numeric code of the cloud distribution")
                .Text("cloudTypeUri", "Type URI", "Code list URI of the cloud type")
                .Text("typeCode", "Cloud type", "Name of the cloud type code, for example CB; Unknown when not reported")
                .Integer("typeNumericCode", "Type number", "WMO numeric code of the cloud type")
                .Vertical("base", "Base")
                .Vertical("top", "Top")
                .Surface(severalPatches: true)
                .Build());

            views.Add(new GeoPackageViewBuilder("turbulence", "SIGWX turbulence areas (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.Turbulence))
                .Text("degreeUri", "Degree URI", "Code list URI of the turbulence degree")
                .Text("degree", "Degree code", "Name of the turbulence degree code, for example MODERATE or SEVERE; Unknown when not reported")
                .Integer("degreeNumericCode", "Degree number", "WMO numeric code of the turbulence degree")
                .Vertical("base", "Base")
                .Vertical("top", "Top")
                .Surface(severalPatches: true)
                .Build());

            views.Add(new GeoPackageViewBuilder("icing", "SIGWX airframe icing areas (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.AirframeIcing))
                .Text("degreeUri", "Degree URI", "Code list URI of the icing degree")
                .Text("degree", "Degree code", "Name of the icing degree code, for example MODERATE or SEVERE; Unknown when not reported")
                .Integer("degreeNumericCode", "Degree number", "WMO numeric code of the icing degree")
                .Vertical("base", "Base")
                .Vertical("top", "Top")
                .Surface(severalPatches: true)
                .Build());

            views.Add(new GeoPackageViewBuilder("tropopause_contours", "SIGWX tropopause height contours (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.TropopauseContour))
                .Text("levelModification", "Level modification", "How the level is to be read: the level type of the tropopause (for example a maximum or a minimum)")
                .Vertical("level", "Level")
                .DroppedInteriorRings()
                .Build());

            views.Add(new GeoPackageViewBuilder("tropopause_spot_heights", "SIGWX tropopause spot heights (points)", Points, PointType, NameOf(GeoJsonFeatureType.TropopauseSpotHeight))
                .Text("levelModification", "Level modification", "How the level is to be read: the level type of the tropopause (for example a maximum or a minimum)")
                .Vertical("level", "Level")
                .Build());

            // One view for the three families that emit VOLCANO (SIGWX, QVACI, Volcanic Ash Advisory): the keys of the three are the columns,
            // and a family leaves the ones it does not report NULL. A Volcanic Ash Advisory gives the elevation as a length, the others as a vertical limit.
            views.Add(new GeoPackageViewBuilder("volcanoes", "Volcano positions of SIGWX, volcanic ash concentration (QVACI) and volcanic ash advisory reports (points)", Points, PointType, NameOf(GeoJsonFeatureType.Volcano))
                .Text("name", "Volcano name", "Name of the volcano")
                .Text("iavceiNumber", "IAVCEI number", "IAVCEI number of the volcano, as text")
                .Text("activityStatus", "Activity status", "Activity status of the volcano (QVACI), for example Erupting")
                .Vertical("sourceElevation", "Elevation", alsoLengthUnits: true)
                .Text("originatingCentreName", "Originating centre", "Name of the originating centre of the QVACI report")
                .Text("issuingVaacName", "Issuing VAAC", "Name of the issuing volcanic ash advisory centre")
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Build());

            views.Add(new GeoPackageViewBuilder("tropical_cyclones", "SIGWX tropical cyclone positions (points)", Points, PointType, NameOf(GeoJsonFeatureType.TropicalCyclone))
                .Text("name", "Cyclone name", "Name of the tropical cyclone")
                .Build());

            views.Add(new GeoPackageViewBuilder("sandstorms", "SIGWX sandstorm positions (points)", Points, PointType, NameOf(GeoJsonFeatureType.Sandstorm))
                .Build());

            views.Add(new GeoPackageViewBuilder("radiation_incidents", "SIGWX radiation incident positions (points)", Points, PointType, NameOf(GeoJsonFeatureType.RadiationIncident))
                .Text("siteName", "Site name", "Name of the site of the incident")
                .Build());

            // SIGMET and AIRMET
            views.Add(VolumeView("sigmet_volumes", "SIGMET phenomenon volumes, evolving and forecast (polygons)", NameOf(GeoJsonFeatureType.SigmetEvolvingVolume), NameOf(GeoJsonFeatureType.SigmetForecastVolume))
                .Surface()
                .Build());

            views.Add(VolumeView("airmet_volumes", "AIRMET phenomenon volumes (polygons)", NameOf(GeoJsonFeatureType.AirmetEvolvingVolume))
                .Vertical("cloudBase", "Cloud base")
                .Vertical("cloudTop", "Cloud top")
                .Flag("cloudTopAbove", "Cloud top above", "Whether the cloud top is above the stated level")
                .Length("surfaceVisibility", "Surface visibility")
                .Json("surfaceVisibilityCauseUris", "Visibility causes", "Code list URIs of the causes of the reduced surface visibility")
                .Real("surfaceWindDirectionDegrees", "Surface wind direction", "Direction of the surface wind in degrees")
                .Speed("surfaceWindSpeed", "Surface wind speed")
                .Surface()
                .Build());

            views.Add(new GeoPackageViewBuilder("erupting_volcanoes", "Erupting volcano of a SIGMET (points)", Points, PointType, NameOf(GeoJsonFeatureType.EruptingVolcano))
                .Text("name", "Volcano name", "Name of the volcano")
                .Text("iavceiNumber", "IAVCEI number", "IAVCEI number of the volcano, as text")
                .Text("firDesignator", "FIR", "Designator of the flight information region the SIGMET is issued for")
                .Text("sequenceNumber", "Sequence number", "Sequence number of the SIGMET")
                .Build());

            views.Add(new GeoPackageViewBuilder("tropical_cyclone_centres", "Tropical cyclone centres of SIGMET and AIRMET volumes (points)", Points, PointType, NameOf(GeoJsonFeatureType.TropicalCycloneCentre))
                .Text("firDesignator", "FIR", "Designator of the flight information region the report is issued for")
                .Text("sequenceNumber", "Sequence number", "Sequence number of the report")
                .Text("phenomenonUri", "Phenomenon URI", "Code list URI of the phenomenon")
                .Build());

            // Volcanic ash, tropical cyclone and space weather advisories
            views.Add(new GeoPackageViewBuilder("vona_volcanoes", "VONA volcano positions (points)", Points, PointType, NameOf(GeoJsonFeatureType.VonaVolcano))
                .Text("name", "Volcano name", "Name of the volcano")
                .Text("iavceiNumber", "IAVCEI number", "IAVCEI number of the volcano, as text")
                .Text("activityStatus", "Activity status", "Activity status of the volcano, for example Erupting")
                .Vertical("sourceElevation", "Elevation")
                .Text("noticeNumber", "Notice number", "Number of the notice")
                .Text("currentColourCodeUri", "Colour code URI", "Code list URI of the current aviation colour code")
                .Text("previousColourCodeUri", "Previous colour URI", "Code list URI of the previous aviation colour code")
                .Vertical("ashCloudElevation", "Ash elevation")
                .Build());

            views.Add(new GeoPackageViewBuilder("ash_concentration_clouds", "QVACI volcanic ash concentration clouds (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.AshConcentrationCloud))
                .Real("ashDensityEqualsOrExceedsMgPerM3", "Ash density (mg/m3)", "Ash density, in mg/m3, that the concentration equals or exceeds")
                .Vertical("lowerLimit", "Lower limit")
                .Vertical("upperLimit", "Upper limit")
                .Integer("interiorHoleCount", "Interior holes", "Number of interior rings (holes) of the area")
                .Instant("phenomenonTimeUtc", "Phenomenon time", "Time the phenomenon is observed or forecast for")
                .DroppedInteriorRings()
                .Build());

            views.Add(new GeoPackageViewBuilder("vaa_ash_clouds", "Volcanic ash advisory observed and forecast ash clouds (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.ObservedAshCloud), NameOf(GeoJsonFeatureType.ForecastAshCloud))
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Instant("phenomenonTimeUtc", "Phenomenon time", "Time the ash cloud is observed or forecast for")
                .Text("status", "Ash status", "Status of the ash conditions, for example PROVIDED")
                .Vertical("lowerLimit", "Lower limit")
                .Vertical("upperLimit", "Upper limit")
                .Real("directionOfMotionDegrees", "Motion direction", "Direction the ash cloud moves in, in degrees")
                .Speed("speedOfMotion", "Motion speed")
                .Surface()
                .Build());

            views.Add(new GeoPackageViewBuilder("tca_positions", "Tropical cyclone advisory observed and forecast centres (points)", Points, PointType, NameOf(GeoJsonFeatureType.TcObservation), NameOf(GeoJsonFeatureType.TcForecast))
                .Text("cycloneName", "Cyclone name", "Name of the tropical cyclone")
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Instant("phenomenonTimeUtc", "Phenomenon time", "Time the centre is observed or forecast for")
                .Speed("maxSurfaceWindSpeed", "Max surface wind")
                .Real("centralPressureHpa", "Central pressure (hPa)", "Central pressure in hPa; observations only")
                .Build());

            views.Add(new GeoPackageViewBuilder("tca_cumulonimbus_clouds", "Tropical cyclone advisory cumulonimbus areas (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.TcCumulonimbusCloud))
                .Text("cycloneName", "Cyclone name", "Name of the tropical cyclone")
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Vertical("lowerLimit", "Lower limit")
                .Vertical("upperLimit", "Upper limit")
                .Surface()
                .Build());

            views.Add(new GeoPackageViewBuilder("tca_tracks", "Tropical cyclone advisory tracks through the observed and forecast centres (lines)", Lines, LineType, NameOf(GeoJsonFeatureType.TcTrack))
                .Text("cycloneName", "Cyclone name", "Name of the tropical cyclone")
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Build());

            views.Add(new GeoPackageViewBuilder("space_weather_regions", "Space weather advisory regions (polygons)", Polygons, PolygonType, NameOf(GeoJsonFeatureType.SpaceWeatherRegion))
                .Text("issuingSwxcName", "Issuing centre", "Name of the issuing space weather centre")
                .Text("advisoryNumber", "Advisory number", "Number of the advisory")
                .Text("timeIndicator", "Time indicator", "OBSERVATION or FORECAST")
                .Instant("phenomenonTimeUtc", "Phenomenon time", "Time the analysis is observed or forecast for")
                .Text("intensity", "Space weather intensity", "Intensity of the phenomenon, for example MOD or SEV")
                .Json("locationIndicatorUris", "Locations", "Code list URIs of the location indicators of the region")
                .Vertical("lowerLimit", "Lower limit")
                .Vertical("upperLimit", "Upper limit")
                .Surface()
                .Build());

            // Aerodrome reports (only those that have an aerodrome position)
            views.Add(new GeoPackageViewBuilder("aerodrome_observations", "METAR and SPECI observations at an aerodrome position (points)", Points, PointType, NameOf(GeoJsonFeatureType.MetarObservation), NameOf(GeoJsonFeatureType.SpeciObservation))
                .Text("aerodromeDesignator", "Aerodrome", "ICAO designator of the aerodrome")
                .Text("aerodromeName", "Aerodrome name", "Name of the aerodrome")
                .Instant("observationTimeUtc", "Observation time", "Time of the observation")
                .Flag("isAutomatedStation", "Automated station", "Whether the observation comes from an automated station")
                .Flag("isNilObservation", "Nil observation", "Whether the report is a nil observation")
                .Flag("cloudAndVisibilityOk", "CAVOK", "Whether cloud and visibility are OK (CAVOK)")
                .Real("airTemperatureCelsius", "Air temperature (C)", "Air temperature in degrees Celsius")
                .Real("dewpointTemperatureCelsius", "Dewpoint (C)", "Dewpoint temperature in degrees Celsius")
                .Real("qnhHpa", "QNH (hPa)", "Altimeter setting (QNH) in hPa")
                .Real("prevailingVisibilityMeters", "Visibility (m)", "Prevailing visibility in metres")
                .Real("windDirectionDegrees", "Wind direction", "Mean wind direction in degrees")
                .Speed("windSpeed", "Wind speed")
                .Speed("windGust", "Wind gust")
                .Json("presentWeatherUris", "Present weather", "Code list URIs of the present weather")
                .Build());

            views.Add(new GeoPackageViewBuilder("taf_forecasts", "Aerodrome forecasts (TAF) at an aerodrome position (points)", Points, PointType, NameOf(GeoJsonFeatureType.TafForecast))
                .Text("aerodromeDesignator", "Aerodrome", "ICAO designator of the aerodrome")
                .Text("aerodromeName", "Aerodrome name", "Name of the aerodrome")
                .Flag("isCancelReport", "Cancellation", "Whether the report cancels an earlier forecast")
                .Flag("isNilForecast", "Nil forecast", "Whether the report is a nil forecast")
                .Integer("changeForecastCount", "Change groups", "Number of change forecast groups")
                .Build());

            string[] duplicates = views.GroupBy(v => v.Name, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
            if (duplicates.Length > 0)
                throw new InvalidOperationException("Duplicate view names: " + string.Join(", ", duplicates));

            return views;
        }

        // The keys that AddVolumeFeatures of the SIGMET and AIRMET builder writes for a phenomenon volume.
        /// <summary>The wire name of a feature type, so a view never repeats the string of the contract.</summary>
        private static string NameOf(GeoJsonFeatureType featureType) => GeoJsonFeatureTypes.ToName(featureType);

        private static GeoPackageViewBuilder VolumeView(string shortName, string description, params string[] featureTypes) =>
            new GeoPackageViewBuilder(shortName, description, Polygons, PolygonType, featureTypes)
                .Text("firDesignator", "FIR", "Designator of the flight information region the report is issued for")
                .Text("sequenceNumber", "Sequence number", "Sequence number of the report")
                .Text("phenomenonUri", "Phenomenon URI", "Code list URI of the phenomenon, for example a SIGMET phenomenon")
                .Text("timeIndicator", "Time indicator", "OBSERVATION or FORECAST")
                .Instant("phenomenonTimeUtc", "Phenomenon time", "Time the volume is observed or forecast for")
                .Vertical("lowerLimit", "Lower limit")
                .Vertical("upperLimit", "Upper limit")
                .Text("intensityChange", "Intensity change", "NO_CHANGE, WEAKEN or INTENSIFY")
                .Real("directionOfMotionDegrees", "Motion direction", "Direction the phenomenon moves in, in degrees")
                .Speed("speedOfMotion", "Motion speed");
    }
}
