using System;
using System.Collections.Generic;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>
    /// Builds the typed features of a WAFS significant weather chart from its domain aggregate. Each feature has the
    /// identifier of the GeoJSON feature it corresponds to, and the same conditions decide which features exist
    /// (for example, a tropopause without contour has no <c>TROPOPAUSE_CONTOUR</c>).
    /// </summary>
    internal static class SigwxFeatureFactory
    {
        /// <summary>Returns the typed features of a chart, in the order of the GeoJSON output.</summary>
        /// <param name="sigwx">The chart.</param>
        /// <param name="bulletinIdentifier">The bulletin the chart was published in, or <c>null</c>.</param>
        public static IReadOnlyList<SigwxFeature> Create(Sigwx sigwx, string? bulletinIdentifier = null)
        {
            if (sigwx == null) throw new ArgumentNullException(nameof(sigwx));

            var features = new List<SigwxFeature>();
            string reportId = sigwx.Id;
            DateTimeOffset issue = sigwx.IssueTimeUtc;
            DateTimeOffset from = sigwx.ValidFromUtc;
            DateTimeOffset until = sigwx.ValidUntilUtc;

            foreach (JetStream js in sigwx.JetStreams)
            {
                features.Add(new JetStreamFeature(js.Id, reportId, issue, from, until, bulletinIdentifier,
                    js.AxisTrajectory, js.CoreLevel, js.MaxWindSpeed));

                for (int i = 0; i < js.CorePoints.Count; i++)
                {
                    JetStreamCorePoint cp = js.CorePoints[i];
                    features.Add(new JetStreamCorePointFeature($"{js.Id}#core-{i + 1}", reportId, issue, from, until, bulletinIdentifier,
                        js.Id, cp.Location, cp.Level, cp.WindSpeed, cp.LowerIsotachLimit, cp.UpperIsotachLimit));
                }
            }

            foreach (Cloud cloud in sigwx.Clouds)
            {
                features.Add(new CloudFeature(cloud.Id, reportId, issue, from, until, bulletinIdentifier,
                    cloud.Areas, cloud.Distribution, cloud.CloudType, cloud.Base, cloud.Top));
            }

            foreach (Turbulence turb in sigwx.Turbulences)
            {
                features.Add(new TurbulenceFeature(turb.Id, reportId, issue, from, until, bulletinIdentifier,
                    turb.Areas, turb.Degree, turb.Base, turb.Top));
            }

            foreach (AirframeIcing icing in sigwx.AirframeIcings)
            {
                features.Add(new AirframeIcingFeature(icing.Id, reportId, issue, from, until, bulletinIdentifier,
                    icing.Areas, icing.Degree, icing.Base, icing.Top));
            }

            foreach (Tropopause trop in sigwx.Tropopauses)
            {
                if (trop.ContourPolygon != null)
                {
                    features.Add(new TropopauseContourFeature(trop.Id, reportId, issue, from, until, bulletinIdentifier,
                        trop.ContourPolygon, trop.LevelType, trop.ContourLevel));
                }

                for (int i = 0; i < trop.SpotHeights.Count; i++)
                {
                    TropopauseSpotHeight sh = trop.SpotHeights[i];
                    features.Add(new TropopauseSpotHeightFeature($"{trop.Id}#spot-{i + 1}", reportId, issue, from, until,
                        bulletinIdentifier, sh.Location, trop.LevelType, sh.Level));
                }
            }

            foreach (Volcano vol in sigwx.Volcanoes)
            {
                features.Add(new VolcanoFeature(vol.Id, reportId, issue, from, until, bulletinIdentifier,
                    vol.Position, vol.Name, vol.IavceiNumber));
            }

            foreach (TropicalCyclone tc in sigwx.TropicalCyclones)
            {
                features.Add(new TropicalCycloneFeature(tc.Id, reportId, issue, from, until, bulletinIdentifier, tc.Position, tc.Name));
            }

            foreach (Sandstorm ss in sigwx.Sandstorms)
            {
                features.Add(new SandstormFeature(ss.Id, reportId, issue, from, until, bulletinIdentifier, ss.Position));
            }

            foreach (RadiationIncident rad in sigwx.RadiationIncidents)
            {
                features.Add(new RadiationIncidentFeature(rad.Id, reportId, issue, from, until, bulletinIdentifier, rad.Position, rad.SiteName));
            }

            return features;
        }
    }
}
