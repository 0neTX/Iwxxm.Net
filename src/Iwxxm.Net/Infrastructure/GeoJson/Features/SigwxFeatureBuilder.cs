using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;
using static Iwxxm.Net.Infrastructure.GeoJson.GeoJsonProperties;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>Builds the GeoJSON features of a WAFS significant weather (SIGWX) forecast: jet streams and core points, clouds, turbulence, icing, tropopause and point phenomena.</summary>
    internal static class SigwxFeatureBuilder
    {
        public static void AddSigwxFeatures(
            Sigwx sigwx,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            foreach (var js in sigwx.JetStreams)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.Jetstream, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                AddVerticalLimit(props, "coreLevel", js.CoreLevel);
                AddSpeed(props, "maxWindSpeed", js.MaxWindSpeed);
                features.Add(GeoJsonFeature.ForLineString(js.Id, js.AxisTrajectory, props));

                for (int i = 0; i < js.CorePoints.Count; i++)
                {
                    var cp = js.CorePoints[i];
                    var cpProps = CreateBase(sigwx, GeoJsonFeatureTypeNames.JetstreamCorePoint, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                    cpProps.Add(("parentJetStreamId", js.Id));
                    AddVerticalLimit(cpProps, "level", cp.Level);
                    AddSpeed(cpProps, "windSpeed", cp.WindSpeed);
                    // The levels of the 80 kt isotach below and above the maximum wind; omitted when the symbol does not report them.
                    AddVerticalLimit(cpProps, "lowerIsotachLevel", cp.LowerIsotachLimit);
                    AddVerticalLimit(cpProps, "upperIsotachLevel", cp.UpperIsotachLimit);
                    features.Add(GeoJsonFeature.ForPoint($"{js.Id}#core-{i + 1}", cp.Location, cpProps));
                }
            }

            foreach (var cloud in sigwx.Clouds)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.Cloud, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                // Linked-Data output: the reported references are rebuilt from the Domain values (ACL tables).
                props.Add(("cloudAmountUri", WmoCodeRegistry.CloudDistributions.ToReference(cloud.Distribution)));
                props.Add(("distributionCode", CodeName(cloud.Distribution)));
                props.Add(("distributionNumericCode", WmoCodeRegistry.CloudDistributions.NumericCode(cloud.Distribution)));
                props.Add(("cloudTypeUri", WmoCodeRegistry.CloudTypes.ToReference(cloud.CloudType)));
                props.Add(("typeCode", CodeName(cloud.CloudType)));
                props.Add(("typeNumericCode", WmoCodeRegistry.CloudTypes.NumericCode(cloud.CloudType)));
                AddVerticalLimit(props, "base", cloud.Base);
                AddVerticalLimit(props, "top", cloud.Top);
                features.Add(GeoJsonFeature.ForSurfaces(cloud.Id, cloud.Areas, props));
            }

            foreach (var turb in sigwx.Turbulences)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.Turbulence, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                props.Add(("degreeUri", WmoCodeRegistry.TurbulenceDegrees.ToReference(turb.Degree)));
                props.Add(("degree", CodeName(turb.Degree)));
                props.Add(("degreeNumericCode", WmoCodeRegistry.TurbulenceDegrees.NumericCode(turb.Degree)));
                AddVerticalLimit(props, "base", turb.Base);
                AddVerticalLimit(props, "top", turb.Top);
                features.Add(GeoJsonFeature.ForSurfaces(turb.Id, turb.Areas, props));
            }

            foreach (var icing in sigwx.AirframeIcings)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.AirframeIcing, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                props.Add(("degreeUri", WmoCodeRegistry.IcingDegrees.ToReference(icing.Degree)));
                props.Add(("degree", CodeName(icing.Degree)));
                props.Add(("degreeNumericCode", WmoCodeRegistry.IcingDegrees.NumericCode(icing.Degree)));
                AddVerticalLimit(props, "base", icing.Base);
                AddVerticalLimit(props, "top", icing.Top);
                features.Add(GeoJsonFeature.ForSurfaces(icing.Id, icing.Areas, props));
            }

            foreach (var trop in sigwx.Tropopauses)
            {
                if (trop.ContourPolygon != null)
                {
                    var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.TropopauseContour, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                    props.Add(("levelModification", trop.LevelType));
                    AddVerticalLimit(props, "level", trop.ContourLevel);
                    features.Add(GeoJsonFeature.ForPolygon(trop.Id, trop.ContourPolygon, props));
                }

                for (int i = 0; i < trop.SpotHeights.Count; i++)
                {
                    var sh = trop.SpotHeights[i];
                    var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.TropopauseSpotHeight, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                    props.Add(("levelModification", trop.LevelType));
                    AddVerticalLimit(props, "level", sh.Level);
                    features.Add(GeoJsonFeature.ForPoint($"{trop.Id}#spot-{i + 1}", sh.Location, props));
                }
            }

            foreach (var vol in sigwx.Volcanoes)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.Volcano, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                props.Add(("name", vol.Name));
                props.Add(("iavceiNumber", vol.IavceiNumber));
                features.Add(GeoJsonFeature.ForPoint(vol.Id, vol.Position, props));
            }

            foreach (var tc in sigwx.TropicalCyclones)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.TropicalCyclone, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                props.Add(("name", tc.Name));
                features.Add(GeoJsonFeature.ForPoint(tc.Id, tc.Position, props));
            }

            foreach (var ss in sigwx.Sandstorms)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.Sandstorm, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                features.Add(GeoJsonFeature.ForPoint(ss.Id, ss.Position, props));
            }

            foreach (var rad in sigwx.RadiationIncidents)
            {
                var props = CreateBase(sigwx, GeoJsonFeatureTypeNames.RadiationIncident, bulletinId, sigwx.ValidFromUtc, sigwx.ValidUntilUtc);
                props.Add(("siteName", rad.SiteName));
                features.Add(GeoJsonFeature.ForPoint(rad.Id, rad.Position, props));
            }
        }

        /// <summary>Name of the Domain code, or <c>Unknown</c> when the value is not reported (unchanged GeoJSON contract).</summary>
        internal static string CodeName<TCode>(CodeListValue<TCode>? value)
            where TCode : struct, System.Enum =>
            value == null ? "Unknown" : value.Code.ToString();
    }
}
