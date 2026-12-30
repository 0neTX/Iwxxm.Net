using System.Collections.Generic;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>Builds the GeoJSON features of a Tropical Cyclone Advisory: observed and forecast centres, observed cumulonimbus extents and the track line.</summary>
    internal static class TcaFeatureBuilder
    {
        public static void AddTcaFeatures(
            Tca tca,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(tca, bulletinId);
            var trackCoordinates = new List<Wgs84Coordinate>();

            if (tca.Observation != null)
            {
                TropicalCycloneTrackPoint observation = tca.Observation;
                trackCoordinates.Add(observation.Position);
                MeasureParts wind = MeasureParts.Of(observation.MaxSurfaceWindSpeed);
                features.Add(GeoJsonFeature.ForPoint($"{tca.Id}#obs", observation.Position, geometry => new TcObservationProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CycloneName = tca.CycloneName,
                    AdvisoryNumber = tca.AdvisoryNumber,
                    PhenomenonTimeUtc = observation.PhenomenonTimeUtc,
                    MaxSurfaceWindSpeed = wind.Value,
                    MaxSurfaceWindSpeedUom = wind.Uom,
                    CentralPressureHpa = observation.CentralPressureHpa
                }));
            }

            foreach (EnRoutePhenomenonVolume cbCloud in tca.CumulonimbusCloudLocations)
            {
                if (cbCloud.Area == null) continue;
                VerticalLimitParts lower = VerticalLimitParts.Of(cbCloud.LowerLimit);
                VerticalLimitParts upper = VerticalLimitParts.Of(cbCloud.UpperLimit);
                features.Add(GeoJsonFeature.ForSurface(cbCloud.Id, cbCloud.Area, geometry => new TcCumulonimbusCloudProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CycloneName = tca.CycloneName,
                    AdvisoryNumber = tca.AdvisoryNumber,
                    LowerLimit = lower.Value,
                    LowerLimitUom = lower.Uom,
                    LowerLimitReference = lower.Reference,
                    LowerLimitSpecialValue = lower.SpecialValue,
                    LowerLimitNilReason = lower.NilReason,
                    LowerLimitFlightLevel = lower.FlightLevel,
                    UpperLimit = upper.Value,
                    UpperLimitUom = upper.Uom,
                    UpperLimitReference = upper.Reference,
                    UpperLimitSpecialValue = upper.SpecialValue,
                    UpperLimitNilReason = upper.NilReason,
                    UpperLimitFlightLevel = upper.FlightLevel,
                    Center = geometry.Center,
                    Radius = geometry.Radius,
                    RadiusUom = geometry.RadiusUom,
                    CircleSegments = geometry.CircleSegments,
                    PatchCount = geometry.PatchCount
                }));
            }

            for (int i = 0; i < tca.Forecasts.Count; i++)
            {
                var fcst = tca.Forecasts[i];
                trackCoordinates.Add(fcst.Position);
                MeasureParts wind = MeasureParts.Of(fcst.MaxSurfaceWindSpeed);
                features.Add(GeoJsonFeature.ForPoint($"{tca.Id}#fcst-{i + 1}", fcst.Position, geometry => new TcForecastProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CycloneName = tca.CycloneName,
                    AdvisoryNumber = tca.AdvisoryNumber,
                    PhenomenonTimeUtc = fcst.PhenomenonTimeUtc,
                    MaxSurfaceWindSpeed = wind.Value,
                    MaxSurfaceWindSpeedUom = wind.Uom
                }));
            }

            if (trackCoordinates.Count >= 2)
            {
                features.Add(GeoJsonFeature.ForLineString($"{tca.Id}#track", trackCoordinates, geometry => new TcTrackProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CycloneName = tca.CycloneName,
                    AdvisoryNumber = tca.AdvisoryNumber
                }));
            }
        }
    }
}
