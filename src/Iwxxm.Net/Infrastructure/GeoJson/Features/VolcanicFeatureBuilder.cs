using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>Builds the GeoJSON features of volcanic reports: VONA volcanoes, QVACI volcanoes and ash concentration clouds, and Volcanic Ash Advisory volcanoes and ash clouds.</summary>
    internal static class VolcanicFeatureBuilder
    {
        public static void AddVonaFeatures(
            Vona vona,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(vona, bulletinId);
            foreach (var vol in vona.Volcanoes)
            {
                VerticalLimitParts source = VerticalLimitParts.Of(vol.SourceElevation);
                VerticalLimitParts ashCloud = VerticalLimitParts.Of(vona.AshCloudElevation);
                features.Add(GeoJsonFeature.ForPoint(vol.Id, vol.Position, geometry => new VonaVolcanoProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = vol.Name,
                    IavceiNumber = vol.IavceiNumber,
                    ActivityStatus = vol.ActivityStatus?.ToString(),
                    SourceElevation = source.Value,
                    SourceElevationUom = source.Uom,
                    SourceElevationReference = source.Reference,
                    SourceElevationSpecialValue = source.SpecialValue,
                    SourceElevationNilReason = source.NilReason,
                    SourceElevationFlightLevel = source.FlightLevel,
                    NoticeNumber = vona.NoticeNumber,
                    CurrentColourCodeUri = CodeListTables.AviationColourCodes.ToReference(vona.CurrentColourCode),
                    PreviousColourCodeUri = CodeListTables.AviationColourCodes.ToReference(vona.PreviousColourCode),
                    AshCloudElevation = ashCloud.Value,
                    AshCloudElevationUom = ashCloud.Uom,
                    AshCloudElevationReference = ashCloud.Reference,
                    AshCloudElevationSpecialValue = ashCloud.SpecialValue,
                    AshCloudElevationNilReason = ashCloud.NilReason,
                    AshCloudElevationFlightLevel = ashCloud.FlightLevel
                }));
            }
        }

        public static void AddQvaciFeatures(
            Qvaci qvaci,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(qvaci, bulletinId);
            foreach (var vol in qvaci.Volcanoes)
            {
                VerticalLimitParts source = VerticalLimitParts.Of(vol.SourceElevation);
                features.Add(GeoJsonFeature.ForPoint(vol.Id, vol.Position, geometry => new VolcanoProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = vol.Name,
                    IavceiNumber = vol.IavceiNumber,
                    ActivityStatus = vol.ActivityStatus?.ToString(),
                    SourceElevation = source.Value,
                    SourceElevationUom = source.Uom,
                    SourceElevationReference = source.Reference,
                    SourceElevationSpecialValue = source.SpecialValue,
                    SourceElevationNilReason = source.NilReason,
                    SourceElevationFlightLevel = source.FlightLevel,
                    OriginatingCentreName = qvaci.OriginatingCentreName
                }));
            }

            foreach (var cloud in qvaci.AshConcentrationClouds)
            {
                VerticalLimitParts lower = VerticalLimitParts.Of(cloud.LowerLimit);
                VerticalLimitParts upper = VerticalLimitParts.Of(cloud.UpperLimit);
                features.Add(GeoJsonFeature.ForPolygon(cloud.Id, cloud.Area, geometry => new AshConcentrationCloudProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    AshDensityEqualsOrExceedsMgPerM3 = cloud.AshDensityEqualsOrExceedsMgPerM3,
                    InteriorHoleCount = cloud.Area.InteriorRings.Count,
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
                    PhenomenonTimeUtc = cloud.PhenomenonTimeUtc
                }));
            }
        }

        public static void AddVaaFeatures(
            Vaa vaa,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(vaa, bulletinId);
            if (vaa.Volcano != null)
            {
                Volcano volcano = vaa.Volcano;
                MeasureParts source = MeasureParts.Of(vaa.SourceElevation);
                features.Add(GeoJsonFeature.ForPoint(volcano.Id, volcano.Position, geometry => new VolcanoProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = volcano.Name,
                    SourceElevation = source.Value,
                    SourceElevationUom = source.Uom,
                    IssuingVaacName = vaa.IssuingVaacName,
                    AdvisoryNumber = vaa.AdvisoryNumber
                }));
            }

            if (vaa.Observation != null)
            {
                AddConditionsFeatures(header, vaa, vaa.Observation, observed: true, features);
            }

            foreach (VolcanicAshConditions forecast in vaa.Forecasts)
            {
                AddConditionsFeatures(header, vaa, forecast, observed: false, features);
            }
        }

        // One feature per ash cloud with its time and status; conditions without any cloud (e.g. NO_VOLCANIC_ASH_EXPECTED)
        // yield one feature without geometry so that the statement is not lost.
        private static void AddConditionsFeatures(
            ReportHeader header,
            Vaa vaa,
            VolcanicAshConditions conditions,
            bool observed,
            List<GeoJsonFeature> features)
        {
            string? status = FormatStatus(conditions.Status);
            if (conditions.AshClouds.Count == 0)
            {
                IGeoJsonProperties empty = observed
                    ? new ObservedAshConditionsProperties
                    {
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        AdvisoryNumber = vaa.AdvisoryNumber,
                        PhenomenonTimeUtc = conditions.PhenomenonTimeUtc,
                        Status = status
                    }
                    : new ForecastAshConditionsProperties
                    {
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        AdvisoryNumber = vaa.AdvisoryNumber,
                        PhenomenonTimeUtc = conditions.PhenomenonTimeUtc,
                        Status = status
                    };
                features.Add(GeoJsonFeature.WithoutGeometry(conditions.Id, empty));
                return;
            }

            foreach (EnRoutePhenomenonVolume cloud in conditions.AshClouds)
            {
                if (cloud.Area == null) continue;
                VerticalLimitParts lower = VerticalLimitParts.Of(cloud.LowerLimit);
                VerticalLimitParts upper = VerticalLimitParts.Of(cloud.UpperLimit);
                MeasureParts speed = MeasureParts.Of(cloud.SpeedOfMotion);
                features.Add(GeoJsonFeature.ForSurface(cloud.Id, cloud.Area, geometry => observed
                    ? (IGeoJsonProperties)new ObservedAshCloudProperties
                    {
                        DroppedInteriorRings = geometry.DroppedInteriorRings,
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        AdvisoryNumber = vaa.AdvisoryNumber,
                        PhenomenonTimeUtc = conditions.PhenomenonTimeUtc,
                        Status = status,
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
                        DirectionOfMotionDegrees = cloud.DirectionOfMotionDegrees,
                        SpeedOfMotion = speed.Value,
                        SpeedOfMotionUom = speed.Uom,
                        Center = geometry.Center,
                        Radius = geometry.Radius,
                        RadiusUom = geometry.RadiusUom,
                        CircleSegments = geometry.CircleSegments,
                        PatchCount = geometry.PatchCount
                    }
                    : new ForecastAshCloudProperties
                    {
                        DroppedInteriorRings = geometry.DroppedInteriorRings,
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        AdvisoryNumber = vaa.AdvisoryNumber,
                        PhenomenonTimeUtc = conditions.PhenomenonTimeUtc,
                        Status = status,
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
                        DirectionOfMotionDegrees = cloud.DirectionOfMotionDegrees,
                        SpeedOfMotion = speed.Value,
                        SpeedOfMotionUom = speed.Uom,
                        Center = geometry.Center,
                        Radius = geometry.Radius,
                        RadiusUom = geometry.RadiusUom,
                        CircleSegments = geometry.CircleSegments,
                        PatchCount = geometry.PatchCount
                    }));
            }
        }

        private static string? FormatStatus(VolcanicAshConditionsStatus? status) => status switch
        {
            VolcanicAshConditionsStatus.Provided => "PROVIDED",
            VolcanicAshConditionsStatus.NotProvided => "NOT_PROVIDED",
            VolcanicAshConditionsStatus.NotAvailable => "NOT_AVAILABLE",
            VolcanicAshConditionsStatus.NotIdentifiable => "NOT_IDENTIFIABLE",
            VolcanicAshConditionsStatus.NoVolcanicAshExpected => "NO_VOLCANIC_ASH_EXPECTED",
            _ => null
        };
    }
}
