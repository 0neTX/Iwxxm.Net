using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The report records (the rows of <c>iwxxm_reports</c>) are built from the public API of the core only. Every column must
    /// equal the value the former internal path produced: the status and usage codes of the GeoJSON exporter and the vertical
    /// bounds of the domain model.
    /// </summary>
    public sealed class GeoPackageReportRecordTests
    {
        public static IEnumerable<object[]> Samples() => SampleFiles.All();

        private static IwxxmDocument Parse(string sample)
        {
            var result = IwxxmParser.ParseFile(SampleFiles.PathOf(sample));
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));
            return result.Value;
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void Records_CarryTheValuesOfTheDomainModel(string sample)
        {
            IwxxmDocument document = Parse(sample);
            var bulletin = document as MeteorologicalBulletin;
            IReadOnlyList<IwxxmDocument> expected = bulletin != null ? bulletin.Reports.Cast<IwxxmDocument>().ToList() : new[] { document };
            string? bulletinId = string.IsNullOrWhiteSpace(bulletin?.BulletinIdentifier) ? null : bulletin!.BulletinIdentifier;

            IReadOnlyList<GeoPackageReportRecord> records = GeoPackageFeatureSource.Read(document).Reports;

            Assert.Equal(expected.Count, records.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                IwxxmDocument report = expected[i];
                GeoPackageReportRecord record = records[i];
                Assert.Equal(report.Id, record.ReportId);
                Assert.Equal(report.ReportType, record.ReportType);
                Assert.Equal(report.IssueTimeUtc, record.IssueTime);
                Assert.Equal(bulletinId, record.BulletinIdentifier);
                Assert.Equal(report.ReportStatus.ToString().ToUpperInvariant(), record.ReportStatus);
                Assert.Equal(report.PermissibleUsage == PermissibleUsage.Operational ? "OPERATIONAL" : "NON-OPERATIONAL", record.PermissibleUsage);
                Assert.Equal(report.PermissibleUsageReason?.ToString().ToUpperInvariant(), record.PermissibleUsageReason);
                Assert.Equal((report as IwxxmReport)?.PermissibleUsageSupplementary, record.PermissibleUsageSupplementary);

                var sigwx = report as Sigwx;
                AssertElevation(sigwx?.LowerLimit, record.LowerElevation, sample + " lower");
                AssertElevation(sigwx?.UpperLimit, record.UpperElevation, sample + " upper");
            }
        }

        private static void AssertElevation(VerticalLimit? limit, GeoPackageElevation? actual, string where)
        {
            if (!limit.HasValue)
            {
                Assert.True(actual == null, where + ": no bound");
                return;
            }

            VerticalLimit value = limit.Value;
            Assert.NotNull(actual);
            Assert.True(value.Amount == actual!.Amount, where + ": amount");
            Assert.Equal(value.UnitOfMeasure, actual.Unit);
            Assert.Equal(value.ReferenceCode, actual.Reference);
            Assert.Equal(value.SpecialValueCode, actual.SpecialValue);
            Assert.Equal(value.IsNil, actual.NilReason != null);
            Assert.True((double?)value.AsFlightLevel()?.Number == actual.FlightLevelNumber, where + ": flight level");
        }

        [Fact]
        public void StatusAndUsageCodes_AreTheOnesOfTheGeoJsonMetadata_ForEveryMember()
        {
            foreach (ReportStatus status in Enum.GetValues(typeof(ReportStatus)))
                Assert.Equal(status.ToString().ToUpperInvariant(), GeoPackageFeatureSource.CodeOf(status));
            Assert.Equal("OPERATIONAL", GeoPackageFeatureSource.CodeOf(PermissibleUsage.Operational));
            Assert.Equal("NON-OPERATIONAL", GeoPackageFeatureSource.CodeOf(PermissibleUsage.NonOperational));
            foreach (PermissibleUsageReason reason in Enum.GetValues(typeof(PermissibleUsageReason)))
                Assert.Equal(reason.ToString().ToUpperInvariant(), GeoPackageFeatureSource.CodeOf(reason));
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void StatusAndUsage_OfAStandaloneReport_EqualTheGeoJsonMetadata(string sample)
        {
            IwxxmDocument document = Parse(sample);
            if (document is MeteorologicalBulletin)
                return;

            MetadataProperties metadata = IwxxmGeoJsonExporter.ToMetadata(document).Value;
            GeoPackageReportRecord record = Assert.Single(GeoPackageFeatureSource.Read(document).Reports);
            Assert.Equal(metadata.ReportStatus, record.ReportStatus);
            Assert.Equal(metadata.PermissibleUsage, record.PermissibleUsage);
            Assert.Equal(metadata.PermissibleUsageReason, record.PermissibleUsageReason);
        }
    }
}
