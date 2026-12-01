using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using Iwxxm.Net.Export.GeoPackage.Model;
using Microsoft.Data.Sqlite;
using Xunit;
using static Iwxxm.Net.Export.GeoPackage.Tests.GeoPackageTestDatabase;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>The typed views a GeoPackage can hold next to the data tables (<see cref="GeoPackageContent.TypedViews"/>).</summary>
    public sealed class GeoPackageViewsTests : IDisposable
    {
        private static readonly DateTimeOffset LastChange = new DateTimeOffset(2026, 5, 6, 7, 8, 9, 123, TimeSpan.Zero);

        private const GeoPackageContent AllContent = GeoPackageContent.SchemaExtension | GeoPackageContent.TypedViews;

        private readonly string _directory = Path.Combine(Path.GetTempPath(), "iwxxm-gpkg-views-" + Guid.NewGuid().ToString("N"));

        public GeoPackageViewsTests() => Directory.CreateDirectory(_directory);

        public void Dispose() => Directory.Delete(_directory, recursive: true);

        public static IEnumerable<object[]> AllSamples() => SampleFiles.AllPaths().Select(p => new object[] { p });

        private string Write(string sample, GeoPackageContent content, GeoPackageVersion version = GeoPackageVersion.Version14)
        {
            string path = Path.Combine(_directory, Guid.NewGuid().ToString("N") + ".gpkg");
            GeoPackageWriter.Write(path, GeoPackageDataTablesTests.Read(sample), new GeoPackageWriteOptions(LastChange, version, content));
            return path;
        }

        private static List<string> ViewNames(SqliteConnection connection) =>
            Rows(connection, "SELECT name FROM sqlite_master WHERE type = 'view' ORDER BY rowid").Select(r => r[0]!).ToList();

        [Fact]
        public void TheContentFlags_AreStable()
        {
            Assert.Equal(2, (int)GeoPackageContent.TypedViews);
            Assert.True(GeoPackageContent.TypedViews.IsDefined());
            Assert.True((GeoPackageContent.SchemaExtension | GeoPackageContent.TypedViews).IsDefined());
            Assert.False(((GeoPackageContent)4).IsDefined());
            Assert.False(((GeoPackageContent)7).IsDefined());
            Assert.True(new GeoPackageWriteOptions(LastChange, GeoPackageVersion.Version14, GeoPackageContent.TypedViews).WritesTypedViews);
            Assert.False(new GeoPackageWriteOptions(LastChange, GeoPackageVersion.Version14, GeoPackageContent.SchemaExtension).WritesTypedViews);
            Assert.False(new GeoPackageWriteOptions(LastChange, GeoPackageVersion.Version14, GeoPackageContent.None).WritesTypedViews);
        }

        // A view exists exactly when the document has features of its types, whatever the sample is; and none exists without the flag.
        [Theory]
        [MemberData(nameof(AllSamples))]
        public void AViewIsCreatedOnlyWhenTheDocumentHasFeaturesOfItsTypes_InRegistryOrder(string sample)
        {
            GeoPackageDocumentModel model = GeoPackageDataTablesTests.Read(sample);
            string[] expected = GeoPackageViewRegistry.Views
                .Where(v => model.Features.Any(f => f.Geometry != null && GeoPackageDataTables.TableFor(f.Geometry.Kind) == v.BaseTable && v.FeatureTypes.Contains(f.FeatureType!)))
                .Select(v => v.Name)
                .ToArray();

            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, AllContent)))
                Assert.Equal(expected, ViewNames(connection));

            foreach (GeoPackageContent without in new[] { GeoPackageContent.None, GeoPackageContent.SchemaExtension })
            {
                using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, without)))
                {
                    Assert.Empty(ViewNames(connection));
                    Assert.Empty(Rows(connection, "SELECT table_name FROM gpkg_contents WHERE table_name LIKE 'iwxxm\\_v\\_%' ESCAPE '\\'"));
                }
            }
        }

        [Fact]
        public void TheSamples_ProduceEveryView()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string sample in SampleFiles.AllPaths())
            {
                using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, GeoPackageContent.TypedViews)))
                    seen.UnionWith(ViewNames(connection));
            }

            Assert.Equal(GeoPackageViewRegistry.Views.Select(v => v.Name).OrderBy(n => n, StringComparer.Ordinal), seen.OrderBy(n => n, StringComparer.Ordinal));
        }

        [Theory]
        [MemberData(nameof(AllSamples))]
        public void EveryView_HasTheRowsOfItsBaseTableForItsFeatureTypes_AndTheColumnsOfTheRegistry(string sample)
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, AllContent)))
            {
                foreach (string name in ViewNames(connection))
                {
                    GeoPackageViewDefinition view = GeoPackageViewRegistry.Views.Single(v => v.Name == name);
                    string types = string.Join(", ", view.FeatureTypes.Select(t => "'" + t + "'"));

                    Assert.Equal(
                        Scalar(connection, $"SELECT count(*) FROM \"{view.BaseTable}\" WHERE feature_type IN ({types})"),
                        Scalar(connection, $"SELECT count(*) FROM \"{name}\""));
                    // The same rows, by the fid of the base table.
                    Assert.Equal(
                        Rows(connection, $"SELECT fid FROM \"{view.BaseTable}\" WHERE feature_type IN ({types}) ORDER BY fid").Select(r => r[0]),
                        Rows(connection, $"SELECT fid FROM \"{name}\" ORDER BY fid").Select(r => r[0]));
                    Assert.Equal(
                        view.ColumnNames,
                        Rows(connection, $"SELECT name FROM pragma_table_info('{name}') ORDER BY cid").Select(r => r[0]!).ToList());
                    // Req 150: a first column of type INTEGER whose values are unique.
                    Assert.Equal("INTEGER", Scalar(connection, $"SELECT type FROM pragma_table_info('{name}') WHERE cid = 0"));
                    Assert.Equal(Scalar(connection, $"SELECT count(*) FROM \"{name}\""), Scalar(connection, $"SELECT count(DISTINCT fid) FROM \"{name}\""));
                }

                Assert.Equal("ok", Scalar(connection, "PRAGMA integrity_check"));
                Assert.Empty(Rows(connection, "PRAGMA foreign_key_check"));
            }
        }

        // Every typed column holds what an independent reader (System.Text.Json and the unit tables below) makes of the properties of the base row.
        [Theory]
        [MemberData(nameof(AllSamples))]
        public void TheTypedColumns_EqualTheValuesParsedFromTheJson(string sample)
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, AllContent)))
            {
                foreach (string name in ViewNames(connection))
                {
                    GeoPackageViewDefinition view = GeoPackageViewRegistry.Views.Single(v => v.Name == name);
                    var baseProperties = new Dictionary<long, string>();
                    foreach (string?[] row in Rows(connection, $"SELECT fid, properties FROM \"{view.BaseTable}\""))
                        baseProperties[long.Parse(row[0]!, CultureInfo.InvariantCulture)] = row[1]!;

                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText = $"SELECT * FROM \"{name}\" ORDER BY fid";
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                long fid = reader.GetInt64(0);
                                string json = baseProperties[fid];
                                Assert.Equal(json, reader.GetString(reader.GetOrdinal("properties")));
                                using (JsonDocument document = JsonDocument.Parse(json))
                                {
                                    foreach (GeoPackageViewColumn column in view.Columns)
                                        AssertColumn(view.Name, fid, column, reader.GetValue(reader.GetOrdinal(column.Name)), document.RootElement);
                                }
                            }
                        }
                    }
                }
            }
        }

        // ---- the independent reader: no SQL of the registry is used below ----

        private static void AssertColumn(string view, long fid, GeoPackageViewColumn column, object actual, JsonElement properties)
        {
            string where = view + "." + column.Name + " of fid " + fid.ToString(CultureInfo.InvariantCulture);
            object? expected = Expected(column, properties);

            if (expected == null)
            {
                Assert.True(actual is DBNull, where + ": expected NULL, got " + actual);
                return;
            }

            switch (expected)
            {
                case string text:
                    Assert.True(actual is string, where + ": expected TEXT, got " + actual.GetType().Name);
                    Assert.Equal(text, (string)actual);
                    break;
                case long number:
                    Assert.True(actual is long, where + ": expected INTEGER, got " + actual.GetType().Name);
                    Assert.Equal(number, (long)actual);
                    break;
                case double real:
                    Assert.True(actual is double, where + ": expected REAL, got " + actual.GetType().Name);
                    if (column.Normalisation == null)
                        Assert.Equal(real, (double)actual); // exactly the number of the JSON
                    else
                        Assert.True(Math.Abs(real - (double)actual) <= Math.Abs(real) * 1e-12, where + ": expected " + real.ToString("R", CultureInfo.InvariantCulture) + ", got " + ((double)actual).ToString("R", CultureInfo.InvariantCulture));
                    break;
                default:
                    throw new InvalidOperationException(where);
            }
        }

        private static object? Expected(GeoPackageViewColumn column, JsonElement properties)
        {
            if (column.Keys.Count == 2)
                return ExpectedNormalised(column, properties);

            if (!properties.TryGetProperty(column.Keys[0], out JsonElement value))
                return null;

            // center_lon and center_lat: the first and the second number of the [longitude, latitude] array, as they are.
            if (column.Name == "center_lon" || column.Name == "center_lat")
                return Number(value[column.Name == "center_lon" ? 0 : 1]);

            switch (column.SqlType)
            {
                case "REAL":
                    return Number(value);
                case "INTEGER":
                    return value.ValueKind == JsonValueKind.True ? 1L : value.ValueKind == JsonValueKind.False ? 0L : value.GetInt64();
                default:
                    if (value.ValueKind == JsonValueKind.Array)
                        return value.GetRawText();
                    return column.Normalisation != null && column.Normalisation.StartsWith("UTC", StringComparison.Ordinal)
                        ? GeoPackageDateTime.Normalize(value.GetString())
                        : value.GetString();
            }
        }

        // The number of the JSON text, parsed by the runtime itself (JsonElement.GetDouble can differ by one unit in the last place on 32-bit .NET Framework).
        private static double Number(JsonElement value) =>
            double.Parse(value.GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture);

        // The conversions of the decision: speed to knots, a flight level only from FL, metres from a length unit. Exact factors, written again here.
        private static object? ExpectedNormalised(GeoPackageViewColumn column, JsonElement properties)
        {
            if (!properties.TryGetProperty(column.Keys[0], out JsonElement value) || !properties.TryGetProperty(column.Keys[1], out JsonElement unit))
                return null;

            double amount = Number(value);
            string uom = unit.GetString()!;
            if (column.Name.EndsWith("_kt", StringComparison.Ordinal))
            {
                switch (uom)
                {
                    case "[kn_i]": return amount;
                    case "m/s": return amount / 1852.0 * 3600.0;
                    case "km/h": return amount / 1.852;
                    default: return null;
                }
            }

            if (column.Name.EndsWith("_fl", StringComparison.Ordinal))
                return uom == "FL" ? (double?)amount : null;

            Assert.EndsWith("_m", column.Name);
            switch (uom)
            {
                case "M":
                case "m": return amount;
                case "FT":
                case "[ft_i]": return amount / (1.0 / 0.3048);
                case "km": return amount * 1000.0;
                case "[nmi_i]": return amount * 1852.0;
                case "[mi_i]": return amount * 1609.344;
                default: return null;
            }
        }

        [Theory]
        [MemberData(nameof(AllSamples))]
        public void EveryView_IsRegistered_LikeItsTable_WithTheExtentOfItsOwnRows(string sample)
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, AllContent)))
            {
                foreach (string name in ViewNames(connection))
                {
                    GeoPackageViewDefinition view = GeoPackageViewRegistry.Views.Single(v => v.Name == name);

                    string?[] contents = Assert.Single(Rows(connection, $"SELECT data_type, identifier, description, last_change, min_x, min_y, max_x, max_y, srs_id FROM gpkg_contents WHERE table_name = '{name}'"));
                    Assert.Equal("features", contents[0]);
                    Assert.Equal(name, contents[1]);
                    Assert.Equal(view.Description, contents[2]);
                    Assert.Equal("2026-05-06T07:08:09.123Z", contents[3]);
                    Assert.Equal("4326", contents[8]);
                    Assert.Equal("2026-05-06T07:08:09.123Z", Scalar(connection, $"SELECT last_change FROM gpkg_contents WHERE table_name = '{view.BaseTable}'"));

                    // The extent of the rows of the view, from their own geometries (a plain minimum and maximum, like the tables).
                    var envelopes = new List<GeoPackageEnvelope>();
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText = $"SELECT geom FROM \"{name}\"";
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // A point has no envelope in its blob header: the decoded geometry is measured, as the tables are.
                                GeoPackageGeometry geometry = GeoPackageGeometryEncoderTests.Decode((byte[])reader.GetValue(0), out _);
                                envelopes.Add(geometry.Envelope()!.Value);
                            }
                        }
                    }

                    Assert.Equal(
                        new[] { envelopes.Min(e => e.MinX), envelopes.Min(e => e.MinY), envelopes.Max(e => e.MaxX), envelopes.Max(e => e.MaxY) }.Select(v => v.ToString("R", CultureInfo.InvariantCulture)),
                        contents.Skip(4).Take(4).Select(v => double.Parse(v!, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture)));

                    Assert.Equal(
                        new[] { name, "geom", view.GeometryType, "4326", "0", "0" },
                        Assert.Single(Rows(connection, $"SELECT table_name, column_name, geometry_type_name, srs_id, z, m FROM gpkg_geometry_columns WHERE table_name = '{name}'")));
                    Assert.Equal(
                        Scalar(connection, $"SELECT geometry_type_name FROM gpkg_geometry_columns WHERE table_name = '{view.BaseTable}'"),
                        view.GeometryType);
                }
            }
        }

        [Fact]
        public void TheExtentOfAView_IsNotTheExtentOfTheTable_WhenTheTableHoldsOtherTypes()
        {
            // The WAFS example has points of several types (volcanoes, cyclones, sandstorms...): the view of one type is smaller than the table.
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(SampleFiles.PathOf("WAFS-Example.xml"), AllContent)))
            {
                string?[] table = Assert.Single(Rows(connection, "SELECT min_x, min_y, max_x, max_y FROM gpkg_contents WHERE table_name = 'iwxxm_points'"));
                string?[] view = Assert.Single(Rows(connection, "SELECT min_x, min_y, max_x, max_y FROM gpkg_contents WHERE table_name = 'iwxxm_v_sandstorms'"));
                Assert.NotEqual(table, view);
            }
        }

        // The base tables are written the same with the views as without them; the only lines the views add to the canonical dump mention a view.
        [Theory]
        [InlineData("metar-A3-1.xml", false)]
        [InlineData("sigmet-A6-2-TC.xml", false)]
        [InlineData("metar-NIL-collect.xml", false)]
        [InlineData("sigwx-swh-2025-2.xml", true)]
        public void TheBaseTables_AreTheSameCanonicalDump_WithAndWithoutTheViews(string sample, bool extra)
        {
            string path = extra ? SampleFiles.ExtraPathOf(sample) : SampleFiles.PathOf(sample);
            foreach (GeoPackageContent baseContent in new[] { GeoPackageContent.None, GeoPackageContent.SchemaExtension })
            {
                string with, without;
                using (SqliteConnection connection = GeoPackageSqlite.Open(Write(path, baseContent | GeoPackageContent.TypedViews)))
                    with = GeoPackageCanonicalDump.Dump(connection);
                using (SqliteConnection connection = GeoPackageSqlite.Open(Write(path, baseContent)))
                    without = GeoPackageCanonicalDump.Dump(connection);

                string[] withLines = with.Split('\n');
                string[] withoutLines = without.Split('\n');
                var added = new List<string>();
                int next = 0;
                foreach (string line in withLines)
                {
                    if (next < withoutLines.Length && line == withoutLines[next])
                        next++;
                    else
                        added.Add(line);
                }

                Assert.Equal(withoutLines.Length, next); // every line of the dump without the views is in the dump with them, in order
                Assert.Equal(with.Contains("CREATE VIEW"), added.Count > 0); // a document without geometry has no view
                Assert.All(added, line => Assert.Contains("iwxxm_v_", line));
            }
        }

        [Fact]
        public void TheSameDocument_YieldsTheSameDump_Twice_WithTheViews()
        {
            string sample = SampleFiles.PathOf("sigmet-A6-2-TC.xml");
            using (SqliteConnection first = GeoPackageSqlite.Open(Write(sample, AllContent)))
            using (SqliteConnection second = GeoPackageSqlite.Open(Write(sample, AllContent)))
                Assert.Equal(GeoPackageCanonicalDump.Dump(first), GeoPackageCanonicalDump.Dump(second));
        }

        // ---- the schema extension describes the columns of the views ----

        [Theory]
        [MemberData(nameof(AllSamples))]
        public void EveryColumnOfEveryView_HasExactlyOneEntry_AliasedAndOnlyPropertiesIsJson(string sample)
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(sample, AllContent)))
            {
                foreach (string name in ViewNames(connection))
                {
                    string[] columns = Rows(connection, $"SELECT name FROM pragma_table_info('{name}') ORDER BY cid").Select(r => r[0]!).ToArray();
                    Assert.Equal(
                        columns,
                        Rows(connection, $"SELECT column_name FROM gpkg_data_columns WHERE table_name = '{name}' ORDER BY rowid").Select(r => r[0]!).ToArray());
                    Assert.Equal(columns, GeoPackageSchemaExtension.ColumnsOf(name).Select(e => e.Column).ToArray());

                    List<string?[]> entries = Rows(connection, $"SELECT column_name, name, title, description, mime_type, constraint_name FROM gpkg_data_columns WHERE table_name = '{name}'");
                    Assert.All(entries, e =>
                    {
                        Assert.False(string.IsNullOrWhiteSpace(e[1]), name + "." + e[0]);
                        Assert.False(string.IsNullOrWhiteSpace(e[2]), name + "." + e[0]);
                        Assert.False(string.IsNullOrWhiteSpace(e[3]), name + "." + e[0]);
                        Assert.NotEqual(e[0], e[1], StringComparer.OrdinalIgnoreCase);
                        Assert.Equal(e[0] == "properties" ? "application/json" : null, e[4]);
                        Assert.Null(e[5]);
                    });
                    Assert.Equal(entries.Count, entries.Select(e => e[1]).Distinct(StringComparer.Ordinal).Count());
                }

                Assert.Empty(Rows(connection, "SELECT d.table_name, d.column_name FROM gpkg_data_columns d LEFT JOIN gpkg_contents c ON c.table_name = d.table_name WHERE c.table_name IS NULL"));
            }
        }

        [Fact]
        public void WithoutTheSchemaExtension_TheViewsAreStillWritten_AndHaveNoDescriptions()
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(SampleFiles.PathOf("sigmet-A6-2-TC.xml"), GeoPackageContent.TypedViews)))
            {
                Assert.NotEmpty(ViewNames(connection));
                Assert.DoesNotContain(TableNames(connection), t => t.StartsWith("gpkg_data", StringComparison.Ordinal));
                Assert.Equal("0", Scalar(connection, "SELECT count(*) FROM sqlite_master WHERE name = 'gpkg_extensions'"));
            }
        }

        [Fact]
        public void TheTypedViews_AlsoWorkInAGeoPackage13File()
        {
            using (SqliteConnection connection = GeoPackageSqlite.Open(Write(SampleFiles.PathOf("sigmet-A6-2-TC.xml"), AllContent, GeoPackageVersion.Version13)))
            {
                Assert.NotEmpty(ViewNames(connection));
                Assert.Equal("10300", Scalar(connection, "PRAGMA user_version"));
                Assert.NotEqual("0", Scalar(connection, "SELECT count(*) FROM iwxxm_v_sigmet_volumes"));
            }
        }

        [Fact]
        public void TheViews_AreWrittenInOneTransaction_AndACancellationLeavesNoFile()
        {
            string path = Path.Combine(_directory, "cancelled.gpkg");
            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel();
                Assert.Throws<OperationCanceledException>(() =>
                    GeoPackageWriter.Write(path, GeoPackageDataTablesTests.Read(SampleFiles.PathOf("sigmet-A6-2-TC.xml")), new GeoPackageWriteOptions(LastChange, GeoPackageVersion.Version14, AllContent), cts.Token));
            }

            Assert.False(File.Exists(path));
            Assert.Empty(Directory.GetFiles(_directory, ".iwxxm-*"));
        }

        [Fact]
        public void ACancellationInsideTheViews_StopsBeforeAnyViewIsCreated()
        {
            string path = Path.Combine(_directory, "midway.gpkg");
            GeoPackageDocumentModel model = GeoPackageDataTablesTests.Read(SampleFiles.PathOf("sigmet-A6-2-TC.xml"));
            using (SqliteConnection connection = GeoPackageSqlite.Open(path))
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                var options = new GeoPackageWriteOptions(LastChange, GeoPackageVersion.Version14, AllContent);
                GeoPackageSchema.CreateBase(transaction, GeoPackageVersion.Version14);
                GeoPackageDataTables.Write(transaction, model, options, CancellationToken.None);
                using (var cts = new CancellationTokenSource())
                {
                    cts.Cancel();
                    Assert.Throws<OperationCanceledException>(() => GeoPackageViews.Write(transaction, model, options, cts.Token));
                }

                Assert.Empty(Rows(connection, "SELECT name FROM sqlite_master WHERE type = 'view'"));
            }
        }
    }
}
