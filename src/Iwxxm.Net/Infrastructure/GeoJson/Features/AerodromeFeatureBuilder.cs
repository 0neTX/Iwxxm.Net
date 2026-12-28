using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>Builds the GeoJSON feature of METAR/SPECI observations and TAF forecasts (aerodrome reference point, or a null geometry).</summary>
    internal static class AerodromeFeatureBuilder
    {
        public static void AddAerodromeObservationFeature(
            AerodromeObservation report,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(report, bulletinId);
            bool speci = report.ReportType == IwxxmReportType.Speci;
            DateTimeOffset observationTime = report.ObservationTimeUtc
                ?? throw new InvalidOperationException(
                    "'observationTimeUtc' is required by " + (speci ? nameof(SpeciObservationProperties) : nameof(MetarObservationProperties)) + ", but the GeoJSON feature does not carry it.");
            MeasureParts speed = MeasureParts.Of(report.SurfaceWind?.MeanSpeed);
            MeasureParts gust = MeasureParts.Of(report.SurfaceWind?.GustSpeed);
            // Linked-Data output: the original code-list references are rebuilt from the Domain codes.
            IReadOnlyList<string>? weather = report.PresentWeather.Count > 0
                ? report.PresentWeather.Select(AerodromeWeatherCodeList.ToReference).ToList()
                : null;

            Func<GeometryParts, IGeoJsonProperties> properties = geometry => speci
                ? new SpeciObservationProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    AerodromeDesignator = report.AerodromeDesignator,
                    AerodromeName = report.AerodromeName,
                    ObservationTimeUtc = observationTime,
                    IsAutomatedStation = report.IsAutomatedStation,
                    IsNilObservation = report.IsNilObservation,
                    CloudAndVisibilityOk = report.CloudAndVisibilityOk,
                    AirTemperatureCelsius = report.AirTemperatureCelsius,
                    DewpointTemperatureCelsius = report.DewpointTemperatureCelsius,
                    QnhHpa = report.QnhHpa,
                    PrevailingVisibilityMeters = report.PrevailingVisibilityMeters,
                    WindDirectionDegrees = report.SurfaceWind?.MeanDirectionDegrees,
                    WindSpeed = speed.Value,
                    WindSpeedUom = speed.Uom,
                    WindGust = gust.Value,
                    WindGustUom = gust.Uom,
                    PresentWeatherUris = weather
                }
                : new MetarObservationProperties
                {
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    AerodromeDesignator = report.AerodromeDesignator,
                    AerodromeName = report.AerodromeName,
                    ObservationTimeUtc = observationTime,
                    IsAutomatedStation = report.IsAutomatedStation,
                    IsNilObservation = report.IsNilObservation,
                    CloudAndVisibilityOk = report.CloudAndVisibilityOk,
                    AirTemperatureCelsius = report.AirTemperatureCelsius,
                    DewpointTemperatureCelsius = report.DewpointTemperatureCelsius,
                    QnhHpa = report.QnhHpa,
                    PrevailingVisibilityMeters = report.PrevailingVisibilityMeters,
                    WindDirectionDegrees = report.SurfaceWind?.MeanDirectionDegrees,
                    WindSpeed = speed.Value,
                    WindSpeedUom = speed.Uom,
                    WindGust = gust.Value,
                    WindGustUom = gust.Uom,
                    PresentWeatherUris = weather
                };

            features.Add(report.AerodromePosition.HasValue
                ? GeoJsonFeature.ForPoint(report.Id, report.AerodromePosition.Value, properties)
                : GeoJsonFeature.WithoutGeometry(report.Id, properties(default)));
        }

        public static void AddTafFeature(
            Taf taf,
            string? bulletinId,
            List<GeoJsonFeature> features)
        {
            ReportHeader header = ReportHeader.Of(taf, bulletinId);
            Func<GeometryParts, IGeoJsonProperties> properties = geometry => new TafForecastProperties
            {
                DroppedInteriorRings = geometry.DroppedInteriorRings,
                ReportId = header.ReportId,
                ReportType = header.ReportType,
                IssueTimeUtc = header.IssueTimeUtc,
                BulletinIdentifier = header.BulletinIdentifier,
                AerodromeDesignator = taf.AerodromeDesignator,
                AerodromeName = taf.AerodromeName,
                ValidFromUtc = taf.ValidFromUtc,
                ValidUntilUtc = taf.ValidUntilUtc,
                IsCancelReport = taf.IsCancelReport,
                IsNilForecast = taf.IsNilForecast,
                ChangeForecastCount = taf.ChangeForecasts.Count
            };

            features.Add(taf.AerodromePosition.HasValue
                ? GeoJsonFeature.ForPoint(taf.Id, taf.AerodromePosition.Value, properties)
                : GeoJsonFeature.WithoutGeometry(taf.Id, properties(default)));
        }
    }
}
