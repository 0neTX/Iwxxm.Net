using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Xunit;
using static Iwxxm.Net.Export.GeoPackage.Tests.GeoPackageTestDatabase;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The registry of typed views (<see cref="GeoPackageViewRegistry"/>) against what the GeoJSON feature builders emit. The core of
    /// it is the contract: every key a builder writes for the feature types of a view is a column of the view or is listed, with a
    /// reason, as not promoted, so the views cannot fall behind the GeoJSON without a test failing, and the registry cannot name a
    /// key that no builder writes.
    /// </summary>
    public sealed class GeoPackageViewRegistryTests
    {
        private static readonly string[] BaseTables = { GeoPackageDataTables.PointsTable, GeoPackageDataTables.LinesTable, GeoPackageDataTables.PolygonsTable };

        // Feature types that the builders emit without a geometry: they are written to iwxxm_attributes and have no view.
        private static readonly string[] FeatureTypesWithoutGeometry = { "OBSERVED_ASH_CONDITIONS", "FORECAST_ASH_CONDITIONS", "SPACE_WEATHER_ANALYSIS_NIL" };

        // Upper-case literals of the builders that are values of a property, not feature types.
        private static readonly string[] ValueLiterals =
        {
            "OBSERVATION", "FORECAST", "NO_CHANGE", "WEAKEN", "INTENSIFY",
            "PROVIDED", "NOT_PROVIDED", "NOT_AVAILABLE", "NOT_IDENTIFIABLE", "NO_VOLCANIC_ASH_EXPECTED",
        };

        /// <summary>
        /// Entries of the registry that a builder writes but that no sample document exercises: view short name, then the stem of the
        /// entry. A sample that starts to exercise one makes <see cref="TheBuilderOnlyList_HoldsOnlyWhatNoSampleExercises"/> fail, so the list
        /// shrinks as the samples grow. Each stem is also searched for in the source of the builders.
        /// </summary>
        private static readonly Dictionary<string, string[]> BuilderOnly = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["airmet_volumes"] = new[] { "center", "circleSegments", "cloudBase", "cloudTop", "cloudTopAbove", "directionOfMotionDegrees", "droppedInteriorRings", "lowerLimit", "phenomenonTimeUtc", "radius", "speedOfMotion", "surfaceVisibility", "surfaceVisibilityCauseUris", "surfaceWindDirectionDegrees", "surfaceWindSpeed" },
            ["ash_concentration_clouds"] = new[] { "droppedInteriorRings" },
            ["clouds"] = new[] { "center", "circleSegments", "droppedInteriorRings", "patchCount", "radius" },
            ["erupting_volcanoes"] = new[] { "iavceiNumber" },
            ["icing"] = new[] { "center", "circleSegments", "droppedInteriorRings", "patchCount", "radius" },
            ["radiation_incidents"] = new[] { "siteName" },
            ["sigmet_volumes"] = new[] { "droppedInteriorRings" },
            ["space_weather_regions"] = new[] { "droppedInteriorRings" },
            ["tca_cumulonimbus_clouds"] = new[] { "droppedInteriorRings", "lowerLimit" },
            ["tropopause_contours"] = new[] { "droppedInteriorRings", "levelModification" },
            ["turbulence"] = new[] { "center", "circleSegments", "droppedInteriorRings", "patchCount", "radius" },
            ["vaa_ash_clouds"] = new[] { "center", "circleSegments", "droppedInteriorRings", "radius" },
            ["volcanoes"] = new[] { "activityStatus" },
        };

        // The feature records of every sample, read once: feature type, geometry table and the properties JSON as the file holds it.
        private sealed class Record
        {
            public Record(string sample, string featureType, string table, string json)
            {
                Sample = sample;
                FeatureType = featureType;
                Table = table;
                Json = json;
            }

            public string Sample { get; }

            public string FeatureType { get; }

            public string Table { get; }

            public string Json { get; }
        }

        private static readonly Lazy<List<Record>> Records = new Lazy<List<Record>>(ReadRecords);

        private static List<Record> ReadRecords()
        {
            var records = new List<Record>();
            foreach (string path in SampleFiles.AllPaths())
            {
                var parsed = IwxxmParser.ParseFile(path);
                Assert.True(parsed.IsSuccess, string.Join(" | ", parsed.Errors));
                foreach (var feature in GeoPackageFeatureSource.Read(parsed.Value).Features)
                {
                    if (feature.Geometry == null)
                        continue;

                    records.Add(new Record(Path.GetFileName(path), feature.FeatureType!, GeoPackageDataTables.TableFor(feature.Geometry.Kind), GeoPackagePropertiesJson.Write(feature.Properties)));
                }
            }

            return records;
        }

        private static IEnumerable<string> KeysOf(Record record)
        {
            using (System.Text.Json.JsonDocument document = System.Text.Json.JsonDocument.Parse(record.Json))
                return document.RootElement.EnumerateObject().Select(p => p.Name).ToList();
        }

        private static string SourceOfTheBuilders()
        {
            string root = RepositoryRoot();
            string directory = Path.Combine(root, "src", "Iwxxm.Net", "Infrastructure", "GeoJson");
            return string.Concat(Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal).Select(File.ReadAllText));
        }

        private static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Iwxxm.Net.slnx")))
                directory = directory.Parent;

            Assert.True(directory != null, "Iwxxm.Net.slnx was not found above the test output directory.");
            return directory!.FullName;
        }

        [Fact]
        public void TheViews_HaveUniqueNames_AndUniqueColumns_ThatDoNotRepeatAFixedColumn()
        {
            IReadOnlyList<GeoPackageViewDefinition> views = GeoPackageViewRegistry.Views;
            Assert.NotEmpty(views);
            Assert.Equal(views.Count, views.Select(v => v.Name).Distinct(StringComparer.Ordinal).Count());
            Assert.All(views, v => Assert.StartsWith("iwxxm_v_", v.Name, StringComparison.Ordinal));
            Assert.All(views, v => Assert.Matches("^[a-z0-9_]+$", v.Name));

            foreach (GeoPackageViewDefinition view in views)
            {
                List<string> names = view.ColumnNames.ToList();
                Assert.Equal(names.Count, names.Distinct(StringComparer.Ordinal).Count());
                Assert.Equal(new[] { "fid", "geom" }, names.Take(2));
                Assert.Equal("properties", names.Last());
                Assert.Contains(view.BaseTable, BaseTables);
                Assert.NotEmpty(view.FeatureTypes);
                Assert.All(view.Columns, c => Assert.Matches("^[a-z][a-z0-9_]*$", c.Name));
            }
        }

        [Fact]
        public void EveryGeometryFeatureTypeOfTheSamples_HasAView_OnTheTableItIsWrittenTo()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Record record in Records.Value)
            {
                if (GeoPackageViewRegistry.Find(record.FeatureType, record.Table) == null)
                    problems.Add(record.FeatureType + " in " + record.Table);
            }

            AssertNone(problems);
        }

        [Fact]
        public void EveryFeatureTypeOfTheViews_IsSelectedByOneViewOnly()
        {
            var seen = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                foreach (string type in view.FeatureTypes)
                {
                    string key = view.BaseTable + "/" + type;
                    Assert.False(seen.ContainsKey(key), key + " is selected by " + view.Name + " and by " + (seen.ContainsKey(key) ? seen[key] : string.Empty));
                    seen[key] = view.Name;
                }
            }
        }

        // The point of the whole registry: a key that a builder writes and that nobody classified is a failure.
        [Fact]
        public void EveryKeyTheBuildersEmit_IsAColumn_OrNotPromotedWithAReason()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Record record in Records.Value)
            {
                GeoPackageViewDefinition? view = GeoPackageViewRegistry.Find(record.FeatureType, record.Table);
                if (view == null)
                    continue;

                HashSet<string> classified = view.ClassifiedKeys;
                foreach (string key in KeysOf(record))
                {
                    if (!classified.Contains(key))
                        problems.Add(view.Name + ": the key '" + key + "' of " + record.FeatureType + " (" + record.Sample + ") is neither a column nor classified as not promoted");
                }
            }

            AssertNone(problems);
        }

        [Fact]
        public void TheNotPromotedKeys_HaveAReason_AndAreNotAlsoColumns()
        {
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                HashSet<string> promoted = view.PromotedKeys;
                foreach (KeyValuePair<string, string> entry in view.NotPromoted)
                {
                    Assert.False(string.IsNullOrWhiteSpace(entry.Value), view.Name + ": " + entry.Key);
                    Assert.DoesNotContain(entry.Key, promoted);
                    Assert.DoesNotContain(entry.Key, GeoPackageViewDefinition.FixedKeys.Keys);
                }

                // Nothing is claimed twice.
                List<string> claimed = view.KeyGroups.SelectMany(g => g.Keys).ToList();
                Assert.Equal(claimed.Count, claimed.Distinct(StringComparer.Ordinal).Count());
                Assert.Equal(
                    view.PromotedKeys.Concat(view.NotPromoted.Keys).OrderBy(k => k, StringComparer.Ordinal),
                    claimed.Where(k => view.PromotedKeys.Contains(k) || view.NotPromoted.ContainsKey(k)).OrderBy(k => k, StringComparer.Ordinal));
            }
        }

        // The other direction: the registry names no key that the builders do not write. A key counts when a sample exercises it, or
        // when it is listed as builder-only and the builder source has it as a literal.
        [Fact]
        public void TheRegistry_NamesNoKeyThatNoBuilderEmits()
        {
            string source = SourceOfTheBuilders();
            var problems = new SortedSet<string>(StringComparer.Ordinal);

            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                string shortName = view.Name.Substring(GeoPackageViewDefinition.NamePrefix.Length);
                HashSet<string> declared = new HashSet<string>(BuilderOnly.TryGetValue(shortName, out string[]? stems) ? stems : Array.Empty<string>(), StringComparer.Ordinal);
                HashSet<string> observed = ObservedKeys(view);

                foreach (GeoPackageViewKeyGroup group in view.KeyGroups)
                {
                    bool exercised = group.Keys.Any(observed.Contains);
                    if (!exercised && !declared.Contains(group.Stem))
                        problems.Add(view.Name + ": '" + group.Stem + "' is not emitted by any sample and is not declared as builder-only");

                    if (!source.Contains("\"" + group.Stem + "\""))
                        problems.Add(view.Name + ": no builder has the key '" + group.Stem + "'");
                }

                foreach (string stem in declared)
                {
                    if (!view.KeyGroups.Any(g => g.Stem == stem))
                        problems.Add(view.Name + ": builder-only stem '" + stem + "' is not in the registry");
                }

                foreach (string type in view.FeatureTypes)
                {
                    if (!source.Contains("\"" + type + "\""))
                        problems.Add(view.Name + ": no builder has the feature type '" + type + "'");
                }
            }

            AssertNone(problems);
        }

        [Fact]
        public void TheBuilderOnlyList_HoldsOnlyWhatNoSampleExercises()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string[]> entry in BuilderOnly)
            {
                GeoPackageViewDefinition? view = GeoPackageViewRegistry.Views.FirstOrDefault(v => v.Name == GeoPackageViewDefinition.NamePrefix + entry.Key);
                if (view == null)
                {
                    problems.Add(entry.Key + " is not a view");
                    continue;
                }

                HashSet<string> observed = ObservedKeys(view);
                foreach (string stem in entry.Value)
                {
                    GeoPackageViewKeyGroup? group = view.KeyGroups.FirstOrDefault(g => g.Stem == stem);
                    if (group != null && group.Keys.Any(observed.Contains))
                        problems.Add(view.Name + ": '" + stem + "' is exercised by a sample now; remove it from the builder-only list");
                }
            }

            AssertNone(problems);
        }

        [Fact]
        public void TheMeasureSuffixes_AreTheOnesTheGeoJsonPropertiesWrite()
        {
            string properties = File.ReadAllText(Path.Combine(RepositoryRoot(), "src", "Iwxxm.Net", "Infrastructure", "GeoJson", "GeoJsonProperties.cs"));
            foreach (string suffix in new[] { "Uom", "Reference", "SpecialValue", "NilReason", "FlightLevel" })
                Assert.Contains("name + \"" + suffix + "\"", properties);
        }

        // A feature type that a builder emits and nobody classified (neither a view nor "no geometry") is a failure.
        [Fact]
        public void EveryFeatureTypeOfTheBuilders_HasAView_OrIsWrittenWithoutGeometry()
        {
            string featureBuilders = string.Concat(
                Directory.EnumerateFiles(Path.Combine(RepositoryRoot(), "src", "Iwxxm.Net", "Infrastructure", "GeoJson", "Features"), "*.cs")
                    .OrderBy(f => f, StringComparer.Ordinal)
                    .Select(File.ReadAllText));

            var known = new HashSet<string>(StringComparer.Ordinal);
            known.UnionWith(GeoPackageViewRegistry.Views.SelectMany(v => v.FeatureTypes));
            known.UnionWith(FeatureTypesWithoutGeometry);
            known.UnionWith(ValueLiterals);

            var unknown = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Match match in Regex.Matches(featureBuilders, "\"([A-Z][A-Z0-9]*(?:_[A-Z0-9]+)*)\""))
            {
                if (!known.Contains(match.Groups[1].Value))
                    unknown.Add(match.Groups[1].Value);
            }

            AssertNone(unknown);
        }

        // Every value of a promoted key in the samples has the JSON kind that the column's type expects, so a CAST never loses a value.
        [Fact]
        public void TheValuesOfEveryPromotedKey_HaveTheKindOfTheirColumnType()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Record record in Records.Value)
            {
                GeoPackageViewDefinition? view = GeoPackageViewRegistry.Find(record.FeatureType, record.Table);
                if (view == null)
                    continue;

                using (System.Text.Json.JsonDocument document = System.Text.Json.JsonDocument.Parse(record.Json))
                {
                    foreach (GeoPackageViewColumn column in view.Columns.Where(c => c.Keys.Count == 1))
                    {
                        if (column.Keys.Count != 1 || !document.RootElement.TryGetProperty(column.Keys[0], out System.Text.Json.JsonElement value))
                            continue;

                        bool ok;
                        switch (column.SqlType)
                        {
                            case "REAL":
                                ok = value.ValueKind == System.Text.Json.JsonValueKind.Number;
                                break;
                            case "INTEGER":
                                ok = value.ValueKind == System.Text.Json.JsonValueKind.True
                                    || value.ValueKind == System.Text.Json.JsonValueKind.False
                                    || (value.ValueKind == System.Text.Json.JsonValueKind.Number && value.TryGetInt64(out _));
                                break;
                            default:
                                ok = column.Normalisation != null && column.Normalisation.StartsWith("JSON", StringComparison.Ordinal)
                                    ? value.ValueKind == System.Text.Json.JsonValueKind.Array
                                    : value.ValueKind == System.Text.Json.JsonValueKind.String;
                                break;
                        }

                        if (!ok)
                            problems.Add(view.Name + "." + column.Name + " is " + column.SqlType + " but " + record.FeatureType + " (" + record.Sample + ") has a JSON " + value.ValueKind);
                    }
                }
            }

            AssertNone(problems);
        }

        private static void AssertNone(IEnumerable<string> problems)
        {
            string[] list = problems.ToArray();
            Assert.True(list.Length == 0, Environment.NewLine + string.Join(Environment.NewLine, list));
        }

        private static HashSet<string> ObservedKeys(GeoPackageViewDefinition view)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (Record record in Records.Value.Where(r => r.Table == view.BaseTable && view.FeatureTypes.Contains(r.FeatureType)))
                keys.UnionWith(KeysOf(record));
            return keys;
        }

        // The DDL of every view runs on the bundled SQLite (which needs the JSON functions) against a table with the columns of the base tables.
        [Fact]
        public void TheDdlOfEveryView_RunsOnTheBundledSqlite_AndTheTypesAreTheDeclaredOnes()
        {
            using (SqliteConnection connection = BaseTablesInMemory())
            {
                foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
                {
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText = view.CreateSql;
                        command.ExecuteNonQuery();
                    }

                    var columns = Rows(connection, $"SELECT name, type FROM pragma_table_info('{view.Name}') ORDER BY cid");
                    Assert.Equal(view.ColumnNames, columns.Select(c => c[0]!).ToList());

                    // The validator reads these types: the first column is an INTEGER, the typed ones are what the CAST says.
                    Assert.Equal("INTEGER", columns[0][1]);
                    foreach (GeoPackageViewColumn column in view.Columns)
                    {
                        string declared = columns.Single(c => c[0] == column.Name)[1]!;
                        Assert.Equal(column.SqlType == "INTEGER" ? "INT" : column.SqlType, declared);
                    }

                    Assert.Equal("DATETIME", columns.Single(c => c[0] == "issue_time_utc")[1]);
                    Assert.Equal("TEXT", columns.Single(c => c[0] == "properties")[1]);
                }
            }
        }

        [Fact]
        public void EveryExpression_IsACast_ToTheTypeOfItsColumn()
        {
            foreach (GeoPackageViewColumn column in GeoPackageViewRegistry.Views.SelectMany(v => v.Columns))
            {
                Assert.StartsWith("CAST(", column.Expression, StringComparison.Ordinal);
                Assert.EndsWith(" AS " + column.SqlType + ")", column.Expression, StringComparison.Ordinal);
                Assert.Contains(column.SqlType, new[] { "INTEGER", "REAL", "TEXT" });
                Assert.False(string.IsNullOrWhiteSpace(column.Alias));
                Assert.False(string.IsNullOrWhiteSpace(column.Description));
                Assert.True(column.Alias.Length <= 24, "the alias is a column header and must stay short: " + column.Name);
                Assert.NotEqual(column.Name, column.Alias, StringComparer.OrdinalIgnoreCase);
            }
        }

        // ---- the normalised columns: exact conversions, a unit that is not known gives NULL, nothing is turned into a flight level ----

        private static double? Evaluate(string view, string column, string json)
        {
            using (SqliteConnection connection = BaseTablesInMemory())
            {
                GeoPackageViewDefinition definition = GeoPackageViewRegistry.Views.Single(v => v.Name == "iwxxm_v_" + view);
                using (SqliteCommand create = connection.CreateCommand())
                {
                    create.CommandText = definition.CreateSql;
                    create.ExecuteNonQuery();
                }

                using (SqliteCommand insert = connection.CreateCommand())
                {
                    insert.CommandText = $"INSERT INTO \"{definition.BaseTable}\" (geom, feature_type, properties) VALUES (x'00', '{definition.FeatureTypes[0]}', $json)";
                    insert.Parameters.AddWithValue("$json", json);
                    insert.ExecuteNonQuery();
                }

                string? text = Scalar(connection, $"SELECT \"{column}\" FROM \"{definition.Name}\"");
                return text == null ? (double?)null : double.Parse(text, CultureInfo.InvariantCulture);
            }
        }

        [Theory]
        [InlineData("[kn_i]", 100.0, 100.0)]
        [InlineData("m/s", 50.0, 50.0 * 3600.0 / 1852.0)]
        [InlineData("km/h", 185.2, 185.2 * 1000.0 / 1852.0)]
        [InlineData("m/s", 0.0, 0.0)]
        public void TheSpeedInKnots_IsConvertedExactly_FromTheUnitsTheLibraryEmits(string unit, double value, double expected)
        {
            double? knots = Evaluate("jetstream_symbols", "wind_kt", "{\"windSpeed\":" + value.ToString("R", CultureInfo.InvariantCulture) + ",\"windSpeedUom\":\"" + unit + "\"}");
            Assert.NotNull(knots);
            Assert.Equal(expected, knots!.Value, 12);
        }

        [Theory]
        [InlineData("mph")]
        [InlineData("kt")]
        [InlineData("")]
        public void TheSpeedInKnots_IsNull_ForAUnitTheLibraryDoesNotEmit(string unit)
        {
            Assert.Null(Evaluate("jetstream_symbols", "wind_kt", "{\"windSpeed\":100,\"windSpeedUom\":\"" + unit + "\"}"));
            Assert.Null(Evaluate("jetstream_symbols", "wind_kt", "{\"windSpeed\":100}"));
            Assert.Equal(100.0, Evaluate("jetstream_symbols", "wind_speed", "{\"windSpeed\":100,\"windSpeedUom\":\"" + unit + "\"}"));
        }

        [Theory]
        [InlineData("FL", "MSL", 350.0, 350.0)]
        [InlineData("FL", "STD", 350.0, 350.0)]
        [InlineData("FL", null, 100.0, 100.0)]
        public void TheFlightLevel_IsReadFromAValueInFl_WhateverTheReference(string unit, string? reference, double value, double expected)
        {
            string json = "{\"level\":" + value.ToString("R", CultureInfo.InvariantCulture) + ",\"levelUom\":\"" + unit + "\"" + (reference == null ? string.Empty : ",\"levelReference\":\"" + reference + "\"") + "}";
            Assert.Equal(expected, Evaluate("jetstream_symbols", "level_fl", json));
            Assert.Null(Evaluate("jetstream_symbols", "level_m", json)); // a flight level is not a length
        }

        [Theory]
        [InlineData("FT", 35000.0)]
        [InlineData("M", 10668.0)]
        [InlineData("km", 10.668)]
        [InlineData("SM", 10668.0)]
        public void AHeightInMetresOrFeet_IsNeverAFlightLevel(string unit, double value)
        {
            string json = "{\"level\":" + value.ToString("R", CultureInfo.InvariantCulture) + ",\"levelUom\":\"" + unit + "\",\"levelReference\":\"STD\"}";
            Assert.Null(Evaluate("jetstream_symbols", "level_fl", json));
            Assert.Equal(value, Evaluate("jetstream_symbols", "level", json));
        }

        [Theory]
        [InlineData("M", 1000.0, 1000.0)]
        [InlineData("FT", 1000.0, 304.8)]
        [InlineData("km", 2.5, 2500.0)]
        public void TheLevelInMetres_IsConvertedExactly_FromMetresFeetAndKilometres(string unit, double value, double expected)
        {
            string json = "{\"level\":" + value.ToString("R", CultureInfo.InvariantCulture) + ",\"levelUom\":\"" + unit + "\",\"levelReference\":\"MSL\"}";
            Assert.Equal(expected, Evaluate("jetstream_symbols", "level_m", json)!.Value, 9);
        }

        [Fact]
        public void TheLevelInMetres_IsNull_ForAStandardMeterAndForAnUnknownUnit()
        {
            Assert.Null(Evaluate("jetstream_symbols", "level_m", "{\"level\":100,\"levelUom\":\"SM\"}"));
            Assert.Null(Evaluate("jetstream_symbols", "level_m", "{\"level\":100,\"levelUom\":\"yd\"}"));
        }

        [Fact]
        public void ASpecialValue_StaysVisible_InItsOwnColumn_AndTheNumberIsNull()
        {
            using (SqliteConnection connection = BaseTablesInMemory())
            {
                GeoPackageViewDefinition view = GeoPackageViewRegistry.Views.Single(v => v.Name == "iwxxm_v_sigmet_volumes");
                using (SqliteCommand create = connection.CreateCommand())
                {
                    create.CommandText = view.CreateSql;
                    create.ExecuteNonQuery();
                }

                using (SqliteCommand insert = connection.CreateCommand())
                {
                    insert.CommandText = "INSERT INTO iwxxm_polygons (geom, feature_type, properties) VALUES (x'00', 'SIGMET_EVOLVING_VOLUME', $json)";
                    insert.Parameters.AddWithValue("$json", "{\"lowerLimitSpecialValue\":\"GND\",\"lowerLimitReference\":\"SFC\",\"upperLimitNilReason\":\"http://codes.wmo.int/common/nil/missing\"}");
                    insert.ExecuteNonQuery();
                }

                string?[] row = Assert.Single(Rows(connection, "SELECT lower_limit, lower_limit_special_value, lower_limit_reference, lower_limit_fl, lower_limit_m, upper_limit, upper_limit_nil_reason FROM iwxxm_v_sigmet_volumes"));
                Assert.Equal(new string?[] { null, "GND", "SFC", null, null, null, "http://codes.wmo.int/common/nil/missing" }, row);
            }
        }

        [Fact]
        public void AnInstant_IsTheDateTimeTextOfTheBaseTables_AndAListStaysJson()
        {
            using (SqliteConnection connection = BaseTablesInMemory())
            {
                GeoPackageViewDefinition view = GeoPackageViewRegistry.Views.Single(v => v.Name == "iwxxm_v_aerodrome_observations");
                using (SqliteCommand create = connection.CreateCommand())
                {
                    create.CommandText = view.CreateSql;
                    create.ExecuteNonQuery();
                }

                using (SqliteCommand insert = connection.CreateCommand())
                {
                    insert.CommandText = "INSERT INTO iwxxm_points (geom, feature_type, properties) VALUES (x'00', 'METAR_OBSERVATION', $json)";
                    insert.Parameters.AddWithValue("$json", "{\"observationTimeUtc\":\"2026-11-14T03:11:00.0000000+02:00\",\"isAutomatedStation\":true,\"isNilObservation\":false,\"presentWeatherUris\":[\"http://a\",\"http://b\"]}");
                    insert.ExecuteNonQuery();
                }

                string?[] row = Assert.Single(Rows(connection, "SELECT observation_time_utc, is_automated_station, is_nil_observation, cloud_and_visibility_ok, present_weather_uris FROM iwxxm_v_aerodrome_observations"));
                Assert.Equal(new string?[] { "2026-11-14T01:11:00.000Z", "1", "0", null, "[\"http://a\",\"http://b\"]" }, row);
                Assert.Equal("1", Scalar(connection, "SELECT json_valid(present_weather_uris) FROM iwxxm_v_aerodrome_observations"));
            }
        }

        // The reference documents every view and every typed column (it is documentation of a file format: a change is a visible change).
        [Fact]
        public void TheReference_ListsEveryViewAndEveryTypedColumn()
        {
            string reference = File.ReadAllText(Path.Combine(RepositoryRoot(), "docs", "REFERENCE.md"));
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                Assert.Contains("#### `" + view.Name + "`", reference, StringComparison.Ordinal);
                Assert.Contains("| [`" + view.Name + "`](#" + view.Name + ") | `" + view.GeometryType + "` (`" + view.BaseTable + "`) | " +
                    string.Join(", ", view.FeatureTypes.Select(t => "`" + t + "`")) + " | " + view.ColumnNames.Count.ToString(CultureInfo.InvariantCulture) + " |", reference, StringComparison.Ordinal);
                foreach (GeoPackageViewColumn column in view.Columns)
                {
                    Assert.Contains(
                        "| `" + column.Name + "` | " + column.SqlType + " | " + column.Origin + " | " + (column.Normalisation ?? "as reported") + " | " + column.Alias + " | " + column.Description + " |",
                        reference,
                        StringComparison.Ordinal);
                }

                if (view.NotPromoted.Count > 0)
                    Assert.Contains("Not promoted: " + string.Join(", ", view.NotPromoted.Keys.Select(k => "`" + k + "`")) + ".", reference, StringComparison.Ordinal);
            }
        }

        private static SqliteConnection BaseTablesInMemory()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            foreach (string table in BaseTables)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        $"CREATE TABLE \"{table}\" (\"fid\" INTEGER PRIMARY KEY NOT NULL, \"geom\" BLOB, \"feature_id\" TEXT, \"feature_type\" TEXT, \"report_id\" TEXT, \"report_type\" TEXT, " +
                        "\"bulletin_identifier\" TEXT, \"issue_time_utc\" DATETIME, \"valid_from_utc\" DATETIME, \"valid_until_utc\" DATETIME, \"properties\" TEXT NOT NULL)";
                    command.ExecuteNonQuery();
                }
            }

            return connection;
        }
    }
}
