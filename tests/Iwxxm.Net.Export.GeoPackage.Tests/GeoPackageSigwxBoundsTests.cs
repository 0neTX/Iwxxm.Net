using System;
using System.IO;
using System.Linq;
using Iwxxm.Net.Reports;
using Microsoft.Data.Sqlite;
using Xunit;
using static Iwxxm.Net.Export.GeoPackage.Tests.GeoPackageTestDatabase;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The vertical bounds of a SIGWX chart (<c>lower_elevation*</c> and <c>upper_elevation*</c> of <c>iwxxm_reports</c>), as the
    /// GeoJSON metadata carries them: reported value, unit, reference, special value, nil reason and the flight level of a value
    /// reported in FL; NULL for every other report type.
    /// </summary>
    public sealed class GeoPackageSigwxBoundsTests : IDisposable
    {
        private const string Columns =
            "lower_elevation, lower_elevation_uom, lower_elevation_reference, lower_elevation_special_value, lower_elevation_nil_reason, lower_elevation_fl, " +
            "upper_elevation, upper_elevation_uom, upper_elevation_reference, upper_elevation_special_value, upper_elevation_nil_reason, upper_elevation_fl";

        private readonly string _path = NewPath();

        public void Dispose()
        {
            if (File.Exists(_path))
                File.Delete(_path);
        }

        private string?[][] ReportRows(IwxxmDocument document)
        {
            Result<string> written = IwxxmGeoPackageExporter.Default.Export(document, _path);
            Assert.True(written.IsSuccess, string.Join(" | ", written.Errors));
            using (SqliteConnection connection = GeoPackageSqlite.Open(_path))
                return Rows(connection, "SELECT " + Columns + " FROM iwxxm_reports ORDER BY fid").ToArray();
        }

        private static Sigwx ChartWith(VerticalLimit lower, VerticalLimit upper)
        {
            Sigwx sample = IwxxmParser.ParseFileAs<Sigwx>(SampleFiles.PathOf("WAFS-Example.xml")).Value;
            Result<Sigwx> chart = Sigwx.Create(
                sample.Id, sample.IssuingCentre, sample.ReportStatus, sample.PermissibleUsage, sample.IssueTimeUtc,
                sample.ValidFromUtc, sample.ValidUntilUtc, lower, upper);
            Assert.True(chart.IsSuccess, string.Join(" | ", chart.Errors.Take(3)));
            return chart.Value;
        }

        [Fact]
        public void WafsChart_CarriesTheElevatedEnvelopeBounds()
        {
            string?[] row = Assert.Single(ReportRows(IwxxmParser.ParseFile(SampleFiles.PathOf("WAFS-Example.xml")).Value));
            Assert.Equal(new string?[] { "100", "FL", "STD", null, null, "100", "600", "FL", "STD", null, null, "600" }, row);
        }

        [Fact]
        public void CompactChart_HasNoInventedReference()
        {
            string?[] row = Assert.Single(ReportRows(IwxxmParser.ParseFile(SampleFiles.ExtraPathOf("sigwx-swh-2025-2.xml")).Value));
            Assert.Equal(new string?[] { "250", "FL", null, null, null, null, "630", "FL", null, null, null, null }, row);
        }

        [Fact]
        public void ChartWithoutFeatures_StillCarriesItsBounds()
        {
            Sigwx chart = ChartWith(
                VerticalLimit.Create(100, VerticalUnit.FlightLevel, VerticalReference.Std).Value,
                VerticalLimit.Create(600, VerticalUnit.FlightLevel, VerticalReference.Std).Value);
            Assert.Empty(GeoPackageFeatureSource.Read(chart).Features);

            string?[] row = Assert.Single(ReportRows(chart));
            Assert.Equal(new string?[] { "100", "FL", "STD", null, null, "100", "600", "FL", "STD", null, null, "600" }, row);
        }

        [Fact]
        public void SpecialValueAndNilBounds_HaveNoNumber()
        {
            var inapplicable = new CodeListValue<NilReason>(NilReason.Inapplicable, "inapplicable");
            Sigwx chart = ChartWith(
                VerticalLimit.FromSpecialValue(VerticalSpecialValue.Ground, VerticalReference.Sfc),
                VerticalLimit.Nil(inapplicable));

            string?[] row = Assert.Single(ReportRows(chart));
            Assert.Equal(new string?[] { null, null, "SFC", "GND" }, row.Take(4));
            Assert.Null(row[4]);
            Assert.Null(row[5]);
            Assert.Equal(new string?[] { null, null, null, null }, row.Skip(6).Take(4));
            Assert.Contains("inapplicable", row[10]);
            Assert.Null(row[11]);
        }

        [Fact]
        public void LengthBoundsAgainstMsl_AreKeptAsReported_WithoutAFlightLevel()
        {
            Sigwx chart = ChartWith(
                VerticalLimit.Create(3000, VerticalUnit.Meters, VerticalReference.Msl).Value,
                VerticalLimit.Create(10, VerticalUnit.Kilometers, VerticalReference.Msl).Value);

            string?[] row = Assert.Single(ReportRows(chart));
            Assert.Equal(new string?[] { "3000", "M", "MSL", null, null, null, "10", "km", "MSL", null, null, null }, row);
        }

        [Fact]
        public void FlightLevelAgainstMsl_HasNoFlightLevelColumn_LikeTheGeoJson()
        {
            Sigwx chart = ChartWith(
                VerticalLimit.Create(100, VerticalUnit.FlightLevel, VerticalReference.Msl).Value,
                VerticalLimit.Create(600, VerticalUnit.FlightLevel, VerticalReference.Std).Value);

            string?[] row = Assert.Single(ReportRows(chart));
            Assert.Equal(new string?[] { "100", "FL", "MSL", null, null, null, "600", "FL", "STD", null, null, "600" }, row);
        }

        [Fact]
        public void NonSigwxReport_HasNullBounds()
        {
            string?[] row = Assert.Single(ReportRows(IwxxmParser.ParseFile(SampleFiles.PathOf("metar-A3-1.xml")).Value));
            Assert.All(row, value => Assert.Null(value));
        }

        [Fact]
        public void Bulletin_HasOneRowPerReport_WithTheBoundsOfItsSigwxCharts()
        {
            MeteorologicalBulletin bulletin = IwxxmParser.ParseBulletinFile(SampleFiles.ExtraPathOf("example-iwxxm-2025-2-sigwx-non-operational.xml")).Value;
            string?[][] rows = ReportRows(bulletin);

            Assert.Equal(bulletin.Reports.Count, rows.Length);
            Assert.Contains(bulletin.Reports, report => report is Sigwx);
            for (int i = 0; i < rows.Length; i++)
            {
                var chart = bulletin.Reports[i] as Sigwx;
                Assert.Equal(chart?.LowerLimit.Amount, rows[i][0] == null ? (double?)null : double.Parse(rows[i][0]!, System.Globalization.CultureInfo.InvariantCulture));
                Assert.Equal(chart?.UpperLimit.Amount, rows[i][6] == null ? (double?)null : double.Parse(rows[i][6]!, System.Globalization.CultureInfo.InvariantCulture));
            }
        }
    }
}
