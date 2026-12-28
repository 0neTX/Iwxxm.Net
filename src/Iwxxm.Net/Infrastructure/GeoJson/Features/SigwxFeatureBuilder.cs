using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;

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
            ReportHeader header = ReportHeader.Of(sigwx, bulletinId);

            foreach (var js in sigwx.JetStreams)
            {
                VerticalLimitParts core = VerticalLimitParts.Of(js.CoreLevel);
                MeasureParts maxWind = MeasureParts.Of(js.MaxWindSpeed);
                features.Add(GeoJsonFeature.ForLineString(js.Id, js.AxisTrajectory, geometry => new JetstreamProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CoreLevel = core.Value,
                    CoreLevelUom = core.Uom,
                    CoreLevelReference = core.Reference,
                    CoreLevelSpecialValue = core.SpecialValue,
                    CoreLevelNilReason = core.NilReason,
                    CoreLevelFlightLevel = core.FlightLevel,
                    MaxWindSpeed = maxWind.Value,
                    MaxWindSpeedUom = maxWind.Uom,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc
                }));

                for (int i = 0; i < js.CorePoints.Count; i++)
                {
                    var cp = js.CorePoints[i];
                    VerticalLimitParts level = VerticalLimitParts.Of(cp.Level);
                    MeasureParts windSpeed = MeasureParts.Of(cp.WindSpeed);
                    // The levels of the 80 kt isotach below and above the maximum wind; omitted when the symbol does not report them.
                    VerticalLimitParts lowerIsotach = VerticalLimitParts.Of(cp.LowerIsotachLimit);
                    VerticalLimitParts upperIsotach = VerticalLimitParts.Of(cp.UpperIsotachLimit);
                    features.Add(GeoJsonFeature.ForPoint($"{js.Id}#core-{i + 1}", cp.Location, geometry => new JetstreamCorePointProperties
                    {
                        DroppedInteriorRings = geometry.DroppedInteriorRings,
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        ParentJetStreamId = js.Id,
                        Level = level.Value,
                        LevelUom = level.Uom,
                        LevelReference = level.Reference,
                        LevelSpecialValue = level.SpecialValue,
                        LevelNilReason = level.NilReason,
                        LevelFlightLevel = level.FlightLevel,
                        WindSpeed = windSpeed.Value,
                        WindSpeedUom = windSpeed.Uom,
                        LowerIsotachLevel = lowerIsotach.Value,
                        LowerIsotachLevelUom = lowerIsotach.Uom,
                        LowerIsotachLevelReference = lowerIsotach.Reference,
                        LowerIsotachLevelSpecialValue = lowerIsotach.SpecialValue,
                        LowerIsotachLevelNilReason = lowerIsotach.NilReason,
                        LowerIsotachLevelFlightLevel = lowerIsotach.FlightLevel,
                        UpperIsotachLevel = upperIsotach.Value,
                        UpperIsotachLevelUom = upperIsotach.Uom,
                        UpperIsotachLevelReference = upperIsotach.Reference,
                        UpperIsotachLevelSpecialValue = upperIsotach.SpecialValue,
                        UpperIsotachLevelNilReason = upperIsotach.NilReason,
                        UpperIsotachLevelFlightLevel = upperIsotach.FlightLevel,
                        ValidFromUtc = sigwx.ValidFromUtc,
                        ValidUntilUtc = sigwx.ValidUntilUtc
                    }));
                }
            }

            foreach (var cloud in sigwx.Clouds)
            {
                VerticalLimitParts bottom = VerticalLimitParts.Of(cloud.Base);
                VerticalLimitParts top = VerticalLimitParts.Of(cloud.Top);
                // Linked-Data output: the reported references are rebuilt from the Domain values (ACL tables).
                features.Add(GeoJsonFeature.ForSurfaces(cloud.Id, cloud.Areas, geometry => new CloudProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    CloudAmountUri = WmoCodeRegistry.CloudDistributions.ToReference(cloud.Distribution),
                    DistributionCode = CodeName(cloud.Distribution),
                    DistributionNumericCode = WmoCodeRegistry.CloudDistributions.NumericCode(cloud.Distribution),
                    CloudTypeUri = WmoCodeRegistry.CloudTypes.ToReference(cloud.CloudType),
                    TypeCode = CodeName(cloud.CloudType),
                    TypeNumericCode = WmoCodeRegistry.CloudTypes.NumericCode(cloud.CloudType),
                    Base = bottom.Value,
                    BaseUom = bottom.Uom,
                    BaseReference = bottom.Reference,
                    BaseSpecialValue = bottom.SpecialValue,
                    BaseNilReason = bottom.NilReason,
                    BaseFlightLevel = bottom.FlightLevel,
                    Top = top.Value,
                    TopUom = top.Uom,
                    TopReference = top.Reference,
                    TopSpecialValue = top.SpecialValue,
                    TopNilReason = top.NilReason,
                    TopFlightLevel = top.FlightLevel,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc,
                    Center = geometry.Center,
                    Radius = geometry.Radius,
                    RadiusUom = geometry.RadiusUom,
                    CircleSegments = geometry.CircleSegments,
                    PatchCount = geometry.PatchCount
                }));
            }

            foreach (var turb in sigwx.Turbulences)
            {
                VerticalLimitParts bottom = VerticalLimitParts.Of(turb.Base);
                VerticalLimitParts top = VerticalLimitParts.Of(turb.Top);
                features.Add(GeoJsonFeature.ForSurfaces(turb.Id, turb.Areas, geometry => new TurbulenceProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    DegreeUri = WmoCodeRegistry.TurbulenceDegrees.ToReference(turb.Degree),
                    Degree = CodeName(turb.Degree),
                    DegreeNumericCode = WmoCodeRegistry.TurbulenceDegrees.NumericCode(turb.Degree),
                    Base = bottom.Value,
                    BaseUom = bottom.Uom,
                    BaseReference = bottom.Reference,
                    BaseSpecialValue = bottom.SpecialValue,
                    BaseNilReason = bottom.NilReason,
                    BaseFlightLevel = bottom.FlightLevel,
                    Top = top.Value,
                    TopUom = top.Uom,
                    TopReference = top.Reference,
                    TopSpecialValue = top.SpecialValue,
                    TopNilReason = top.NilReason,
                    TopFlightLevel = top.FlightLevel,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc,
                    Center = geometry.Center,
                    Radius = geometry.Radius,
                    RadiusUom = geometry.RadiusUom,
                    CircleSegments = geometry.CircleSegments,
                    PatchCount = geometry.PatchCount
                }));
            }

            foreach (var icing in sigwx.AirframeIcings)
            {
                VerticalLimitParts bottom = VerticalLimitParts.Of(icing.Base);
                VerticalLimitParts top = VerticalLimitParts.Of(icing.Top);
                features.Add(GeoJsonFeature.ForSurfaces(icing.Id, icing.Areas, geometry => new AirframeIcingProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    DegreeUri = WmoCodeRegistry.IcingDegrees.ToReference(icing.Degree),
                    Degree = CodeName(icing.Degree),
                    DegreeNumericCode = WmoCodeRegistry.IcingDegrees.NumericCode(icing.Degree),
                    Base = bottom.Value,
                    BaseUom = bottom.Uom,
                    BaseReference = bottom.Reference,
                    BaseSpecialValue = bottom.SpecialValue,
                    BaseNilReason = bottom.NilReason,
                    BaseFlightLevel = bottom.FlightLevel,
                    Top = top.Value,
                    TopUom = top.Uom,
                    TopReference = top.Reference,
                    TopSpecialValue = top.SpecialValue,
                    TopNilReason = top.NilReason,
                    TopFlightLevel = top.FlightLevel,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc,
                    Center = geometry.Center,
                    Radius = geometry.Radius,
                    RadiusUom = geometry.RadiusUom,
                    CircleSegments = geometry.CircleSegments,
                    PatchCount = geometry.PatchCount
                }));
            }

            foreach (var trop in sigwx.Tropopauses)
            {
            if (trop.ContourPolygon != null)
            {
                    VerticalLimitParts level = VerticalLimitParts.Of(trop.ContourLevel);
                    features.Add(GeoJsonFeature.ForPolygon(trop.Id, trop.ContourPolygon, geometry => new TropopauseContourProperties
                    {
                        DroppedInteriorRings = geometry.DroppedInteriorRings,
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        LevelModification = trop.LevelType,
                        Level = level.Value,
                        LevelUom = level.Uom,
                        LevelReference = level.Reference,
                        LevelSpecialValue = level.SpecialValue,
                        LevelNilReason = level.NilReason,
                        LevelFlightLevel = level.FlightLevel,
                        ValidFromUtc = sigwx.ValidFromUtc,
                        ValidUntilUtc = sigwx.ValidUntilUtc
                    }));
                }

                for (int i = 0; i < trop.SpotHeights.Count; i++)
                {
                    var sh = trop.SpotHeights[i];
                    VerticalLimitParts level = VerticalLimitParts.Of(sh.Level);
                    features.Add(GeoJsonFeature.ForPoint($"{trop.Id}#spot-{i + 1}", sh.Location, geometry => new TropopauseSpotHeightProperties
                    {
                        DroppedInteriorRings = geometry.DroppedInteriorRings,
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        LevelModification = trop.LevelType,
                        Level = level.Value,
                        LevelUom = level.Uom,
                        LevelReference = level.Reference,
                        LevelSpecialValue = level.SpecialValue,
                        LevelNilReason = level.NilReason,
                        LevelFlightLevel = level.FlightLevel,
                        ValidFromUtc = sigwx.ValidFromUtc,
                        ValidUntilUtc = sigwx.ValidUntilUtc
                    }));
                }
            }

            foreach (var vol in sigwx.Volcanoes)
            {
                features.Add(GeoJsonFeature.ForPoint(vol.Id, vol.Position, geometry => new VolcanoProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = vol.Name,
                    IavceiNumber = vol.IavceiNumber,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc
                }));
            }

            foreach (var tc in sigwx.TropicalCyclones)
            {
                features.Add(GeoJsonFeature.ForPoint(tc.Id, tc.Position, geometry => new TropicalCycloneProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    Name = tc.Name,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc
                }));
            }

            foreach (var ss in sigwx.Sandstorms)
            {
                features.Add(GeoJsonFeature.ForPoint(ss.Id, ss.Position, geometry => new SandstormProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc
                }));
            }

            foreach (var rad in sigwx.RadiationIncidents)
            {
                features.Add(GeoJsonFeature.ForPoint(rad.Id, rad.Position, geometry => new RadiationIncidentProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    SiteName = rad.SiteName,
                    ValidFromUtc = sigwx.ValidFromUtc,
                    ValidUntilUtc = sigwx.ValidUntilUtc
                }));
            }
        }

        /// <summary>Name of the Domain code, or <c>Unknown</c> when the value is not reported (unchanged GeoJSON contract).</summary>
        internal static string CodeName<TCode>(CodeListValue<TCode>? value)
            where TCode : struct, System.Enum =>
            value == null ? "Unknown" : value.Code.ToString();
    }
}
