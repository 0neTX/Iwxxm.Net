using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;
using static Iwxxm.Net.Infrastructure.GeoJson.GeoJsonProperties;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>Builds the GeoJSON features of SIGMET and AIRMET reports: phenomenon volumes, tropical cyclone centres and erupting volcanoes.</summary>
    internal static class EnRouteHazardFeatureBuilder
    {
        public static void AddSigmetFeatures(
            Sigmet sigmet,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(sigmet, bulletinId);
            if (sigmet.EruptingVolcano != null)
            {
                Volcano volcano = sigmet.EruptingVolcano;
                features.Add(GeoJsonFeature.ForPoint(volcano.Id, volcano.Position, geometry => new EruptingVolcanoProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = volcano.Name,
                    IavceiNumber = volcano.IavceiNumber,
                    FirDesignator = sigmet.FirDesignator,
                    SequenceNumber = sigmet.SequenceNumber,
                    ValidFromUtc = sigmet.ValidFromUtc,
                    ValidUntilUtc = sigmet.ValidUntilUtc
                }));
            }

            var context = new VolumeContext(header, sigmet.ValidFromUtc, sigmet.ValidUntilUtc, sigmet.FirDesignator, sigmet.SequenceNumber, CodeListTables.SigmetPhenomena.ToReference(sigmet.Phenomenon));
            foreach (var vol in sigmet.EvolvingConditions)
            {
                AddVolumeFeatures(context, vol, features, (v, g) => CreateSigmetEvolving(context, v, g));
            }

            foreach (var vol in sigmet.ForecastPositions)
            {
                AddVolumeFeatures(context, vol, features, (v, g) => CreateSigmetForecast(context, v, g));
            }
        }

        public static void AddAirmetFeatures(
            Airmet airmet,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            // A cancellation carries no evolving condition (AIRMET.AIRMET-3): it never yields an active hazard volume.
            if (airmet.IsCancelReport)
                return;

            var context = new VolumeContext(ReportHeader.Of(airmet, bulletinId), airmet.ValidFromUtc, airmet.ValidUntilUtc, airmet.FirDesignator, airmet.SequenceNumber, CodeListTables.AirmetPhenomena.ToReference(airmet.Phenomenon));
            foreach (AirmetEvolvingCondition condition in airmet.EvolvingConditions)
            {
                AddVolumeFeatures(context, condition.Volume, features, (v, g) => CreateAirmetEvolving(context, condition, v, g));
            }
        }

        // The report-level values every volume feature of one SIGMET or AIRMET shares.
        // PhenomenonUri: code-list reference rebuilt from the Domain phenomenon (Linked-Data output).
        private readonly struct VolumeContext
        {
            public VolumeContext(ReportHeader header, DateTimeOffset? validFromUtc, DateTimeOffset? validUntilUtc, string? firDesignator, string? sequenceNumber, string? phenomenonUri)
            {
                Header = header;
                ValidFromUtc = validFromUtc;
                ValidUntilUtc = validUntilUtc;
                FirDesignator = firDesignator;
                SequenceNumber = sequenceNumber;
                PhenomenonUri = phenomenonUri;
            }

            public ReportHeader Header { get; }
            public DateTimeOffset? ValidFromUtc { get; }
            public DateTimeOffset? ValidUntilUtc { get; }
            public string? FirDesignator { get; }
            public string? SequenceNumber { get; }
            public string? PhenomenonUri { get; }
        }

        private static void AddVolumeFeatures(
            VolumeContext context,
            EnRoutePhenomenonVolume vol,
            List<GeoJsonFeature> features,
            Func<EnRoutePhenomenonVolume, GeometryParts, IGeoJsonProperties> createVolume)
        {
            if (vol.Area != null)
                features.Add(GeoJsonFeature.ForSurface(vol.Id, vol.Area, geometry => createVolume(vol, geometry)));

            if (vol.TropicalCycloneCentre.HasValue)
            {
                features.Add(GeoJsonFeature.ForPoint($"{vol.Id}#tc-centre", vol.TropicalCycloneCentre.Value, geometry => new TropicalCycloneCentreProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = context.Header.ReportId,
                    ReportType = context.Header.ReportType,
                    IssueTimeUtc = context.Header.IssueTimeUtc,
                    BulletinIdentifier = context.Header.BulletinIdentifier,
                    FirDesignator = context.FirDesignator,
                    SequenceNumber = context.SequenceNumber,
                    PhenomenonUri = context.PhenomenonUri,
                    ValidFromUtc = context.ValidFromUtc,
                    ValidUntilUtc = context.ValidUntilUtc
                }));
            }
        }

        private static SigmetEvolvingVolumeProperties CreateSigmetEvolving(VolumeContext context, EnRoutePhenomenonVolume vol, GeometryParts geometry)
        {
            VerticalLimitParts lower = VerticalLimitParts.Of(vol.LowerLimit);
            VerticalLimitParts upper = VerticalLimitParts.Of(vol.UpperLimit);
            MeasureParts speed = MeasureParts.Of(vol.SpeedOfMotion);
            return new SigmetEvolvingVolumeProperties
            {
                DroppedInteriorRings = geometry.DroppedInteriorRings,
                ReportId = context.Header.ReportId,
                ReportType = context.Header.ReportType,
                IssueTimeUtc = context.Header.IssueTimeUtc,
                BulletinIdentifier = context.Header.BulletinIdentifier,
                FirDesignator = context.FirDesignator,
                SequenceNumber = context.SequenceNumber,
                PhenomenonUri = context.PhenomenonUri,
                TimeIndicator = FormatTimeIndicator(vol.TimeIndicator),
                PhenomenonTimeUtc = vol.PhenomenonTimeUtc,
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
                IntensityChange = FormatIntensityChange(vol.IntensityChange),
                DirectionOfMotionDegrees = vol.DirectionOfMotionDegrees,
                SpeedOfMotion = speed.Value,
                SpeedOfMotionUom = speed.Uom,
                Center = geometry.Center,
                Radius = geometry.Radius,
                RadiusUom = geometry.RadiusUom,
                CircleSegments = geometry.CircleSegments,
                PatchCount = geometry.PatchCount,
                ValidFromUtc = context.ValidFromUtc,
                ValidUntilUtc = context.ValidUntilUtc
            };
        }

        private static SigmetForecastVolumeProperties CreateSigmetForecast(VolumeContext context, EnRoutePhenomenonVolume vol, GeometryParts geometry)
        {
            VerticalLimitParts lower = VerticalLimitParts.Of(vol.LowerLimit);
            VerticalLimitParts upper = VerticalLimitParts.Of(vol.UpperLimit);
            MeasureParts speed = MeasureParts.Of(vol.SpeedOfMotion);
            return new SigmetForecastVolumeProperties
            {
                DroppedInteriorRings = geometry.DroppedInteriorRings,
                ReportId = context.Header.ReportId,
                ReportType = context.Header.ReportType,
                IssueTimeUtc = context.Header.IssueTimeUtc,
                BulletinIdentifier = context.Header.BulletinIdentifier,
                FirDesignator = context.FirDesignator,
                SequenceNumber = context.SequenceNumber,
                PhenomenonUri = context.PhenomenonUri,
                TimeIndicator = FormatTimeIndicator(vol.TimeIndicator),
                PhenomenonTimeUtc = vol.PhenomenonTimeUtc,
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
                IntensityChange = FormatIntensityChange(vol.IntensityChange),
                DirectionOfMotionDegrees = vol.DirectionOfMotionDegrees,
                SpeedOfMotion = speed.Value,
                SpeedOfMotionUom = speed.Uom,
                Center = geometry.Center,
                Radius = geometry.Radius,
                RadiusUom = geometry.RadiusUom,
                CircleSegments = geometry.CircleSegments,
                PatchCount = geometry.PatchCount,
                ValidFromUtc = context.ValidFromUtc,
                ValidUntilUtc = context.ValidUntilUtc
            };
        }

        private static AirmetEvolvingVolumeProperties CreateAirmetEvolving(VolumeContext context, AirmetEvolvingCondition condition, EnRoutePhenomenonVolume vol, GeometryParts geometry)
        {
            VerticalLimitParts lower = VerticalLimitParts.Of(vol.LowerLimit);
            VerticalLimitParts upper = VerticalLimitParts.Of(vol.UpperLimit);
            VerticalLimitParts cloudBase = VerticalLimitParts.Of(condition.CloudBase);
            VerticalLimitParts cloudTop = VerticalLimitParts.Of(condition.CloudTop);
            MeasureParts speed = MeasureParts.Of(vol.SpeedOfMotion);
            MeasureParts visibility = MeasureParts.Of(condition.SurfaceVisibility);
            MeasureParts windSpeed = MeasureParts.Of(condition.SurfaceWindSpeed);
            return new AirmetEvolvingVolumeProperties
            {
                DroppedInteriorRings = geometry.DroppedInteriorRings,
                ReportId = context.Header.ReportId,
                ReportType = context.Header.ReportType,
                IssueTimeUtc = context.Header.IssueTimeUtc,
                BulletinIdentifier = context.Header.BulletinIdentifier,
                FirDesignator = context.FirDesignator,
                SequenceNumber = context.SequenceNumber,
                PhenomenonUri = context.PhenomenonUri,
                TimeIndicator = FormatTimeIndicator(vol.TimeIndicator),
                PhenomenonTimeUtc = vol.PhenomenonTimeUtc,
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
                IntensityChange = FormatIntensityChange(vol.IntensityChange),
                DirectionOfMotionDegrees = vol.DirectionOfMotionDegrees,
                SpeedOfMotion = speed.Value,
                SpeedOfMotionUom = speed.Uom,
                Center = geometry.Center,
                Radius = geometry.Radius,
                RadiusUom = geometry.RadiusUom,
                CircleSegments = geometry.CircleSegments,
                PatchCount = geometry.PatchCount,
                ValidFromUtc = context.ValidFromUtc,
                ValidUntilUtc = context.ValidUntilUtc,
                CloudBase = cloudBase.Value,
                CloudBaseUom = cloudBase.Uom,
                CloudBaseReference = cloudBase.Reference,
                CloudBaseSpecialValue = cloudBase.SpecialValue,
                CloudBaseNilReason = cloudBase.NilReason,
                CloudBaseFlightLevel = cloudBase.FlightLevel,
                CloudTop = cloudTop.Value,
                CloudTopUom = cloudTop.Uom,
                CloudTopReference = cloudTop.Reference,
                CloudTopSpecialValue = cloudTop.SpecialValue,
                CloudTopNilReason = cloudTop.NilReason,
                CloudTopFlightLevel = cloudTop.FlightLevel,
                CloudTopAbove = condition.IsCloudTopAbove,
                SurfaceVisibility = visibility.Value,
                SurfaceVisibilityUom = visibility.Uom,
                SurfaceVisibilityCauseUris = condition.SurfaceVisibilityCauses.Count > 0
                    ? condition.SurfaceVisibilityCauses.Select(c => CodeListTables.VisibilityReductionCauses.ToReference(c) ?? c.Notation).ToList()
                    : null,
                SurfaceWindDirectionDegrees = condition.SurfaceWindDirectionDegrees,
                SurfaceWindSpeed = windSpeed.Value,
                SurfaceWindSpeedUom = windSpeed.Uom
            };
        }
    }
}
