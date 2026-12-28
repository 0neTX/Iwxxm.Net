using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;
using static Iwxxm.Net.Infrastructure.GeoJson.GeoJsonProperties;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>
    /// Builds the GeoJSON features of a Space Weather Advisory: one polygon (or approximated circle) per region extent of
    /// every analysis, carrying only the location indicators and vertical limits of its own region; one feature without
    /// geometry per region that has no extent (e.g. NIGHTSIDE); and one feature without geometry per nil analysis
    /// (e.g. "NO SWX EXP").
    /// </summary>
    internal static class SpaceWxFeatureBuilder
    {
        public static void AddSpaceWxFeatures(
            SpaceWx swx,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(swx, bulletinId);
            foreach (SpaceWeatherAnalysis analysis in swx.Analyses)
            {
                if (analysis.IntensityAndRegions.Count == 0 && analysis.NilReason != null)
                {
                    features.Add(GeoJsonFeature.WithoutGeometry($"{analysis.Id}#nil", new SpaceWeatherAnalysisNilProperties
                    {
                        ReportId = header.ReportId,
                        ReportType = header.ReportType,
                        IssueTimeUtc = header.IssueTimeUtc,
                        BulletinIdentifier = header.BulletinIdentifier,
                        IssuingSwxcName = RequireCentreName(swx, nameof(SpaceWeatherAnalysisNilProperties)),
                        AdvisoryNumber = swx.AdvisoryNumber,
                        TimeIndicator = FormatTimeIndicator(analysis.TimeIndicator),
                        PhenomenonTimeUtc = analysis.PhenomenonTimeUtc,
                        NilReason = NilReasonText(analysis.NilReason)
                    }));
                    continue;
                }

                foreach (SpaceWeatherIntensityAndRegion group in analysis.IntensityAndRegions)
                {
                    // Numbering runs over the whole group so that the ids stay stable: poly-N for every extent,
                    // noextent-N for every region without one (e.g. NIGHTSIDE).
                    int polygon = 0;
                    int noExtent = 0;
                    foreach (SpaceWeatherRegion region in group.Regions)
                    {
                        if (region.Areas.Count == 0)
                        {
                            // A region without extent is kept as a feature without geometry so its indicators are not lost.
                            noExtent++;
                            features.Add(GeoJsonFeature.WithoutGeometry(
                                $"{analysis.Id}#{group.Id}#noextent-{noExtent}",
                                CreateRegionProperties(swx, header, analysis, group, region, GeometryParts.Of((GeoJsonGeometry?)null))));
                            continue;
                        }

                        foreach (GeoSurface area in region.Areas)
                        {
                            polygon++;
                            features.Add(GeoJsonFeature.ForSurface(
                                $"{analysis.Id}#{group.Id}#poly-{polygon}",
                                area,
                                geometry => CreateRegionProperties(swx, header, analysis, group, region, geometry)));
                        }
                    }
                }
            }
        }

        private static SpaceWeatherRegionProperties CreateRegionProperties(
            SpaceWx swx,
            ReportHeader header,
            SpaceWeatherAnalysis analysis,
            SpaceWeatherIntensityAndRegion group,
            SpaceWeatherRegion region,
            GeometryParts geometry)
        {
            VerticalLimitParts lower = VerticalLimitParts.Of(region.LowerLimit);
            VerticalLimitParts upper = VerticalLimitParts.Of(region.UpperLimit);
            return new SpaceWeatherRegionProperties
            {
                DroppedInteriorRings = geometry.DroppedInteriorRings,
                ReportId = header.ReportId,
                ReportType = header.ReportType,
                IssueTimeUtc = header.IssueTimeUtc,
                BulletinIdentifier = header.BulletinIdentifier,
                IssuingSwxcName = RequireCentreName(swx, nameof(SpaceWeatherRegionProperties)),
                AdvisoryNumber = swx.AdvisoryNumber,
                TimeIndicator = FormatTimeIndicator(analysis.TimeIndicator),
                PhenomenonTimeUtc = analysis.PhenomenonTimeUtc,
                Intensity = group.Intensity,
                // Linked-Data output: the original code-list references are rebuilt from the Domain codes.
                LocationIndicatorUris = region.LocationIndicators.Count > 0
                    ? region.LocationIndicators.Select(location => CodeListTables.SpaceWeatherLocations.ToReference(location)!).ToList()
                    : null,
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
            };
        }

        // The centre name is required by both DTOs; the former property binder rejected its absence with this message.
        private static string RequireCentreName(SpaceWx swx, string dtoName) =>
            swx.IssuingSwxcName
                ?? throw new InvalidOperationException($"'issuingSwxcName' is required by {dtoName}, but the GeoJSON feature does not carry it.");
    }
}
