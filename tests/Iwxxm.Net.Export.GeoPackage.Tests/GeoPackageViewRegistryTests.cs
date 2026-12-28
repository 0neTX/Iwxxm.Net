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
    /// The registry of typed views (<see cref="GeoPackageViewRegistry"/>) against what the GeoJSON properties DTOs declare. The core of
    /// it is the contract: every key the DTO of a feature type of a view declares is a column of the view or is listed, with a
    /// reason, as not promoted, so the views cannot fall behind the GeoJSON without a test failing, and the registry cannot name a
    /// key that no DTO declares.
    /// </summary>
    public sealed class GeoPackageViewRegistryTests
    {
        private static readonly string[] BaseTables = { GeoPackageDataTables.PointsTable, GeoPackageDataTables.LinesTable, GeoPackageDataTables.PolygonsTable };

        // Feature types that the builders emit without a geometry: they are written to iwxxm_attributes and have no view.
        private static readonly string[] FeatureTypesWithoutGeometry = { "OBSERVED_ASH_CONDITIONS", "FORECAST_ASH_CONDITIONS", "SPACE_WEATHER_ANALYSIS_NIL" };

        // Notes on how a polygon was built that every properties DTO declares, though only the features built from a surface can carry them;
        // the registry classifies them only for the views of such features, so a view of another feature type need not list them.
        private static readonly string[] GeometryNoteKeys = { "droppedInteriorRings", "patchCount" };

        // Upper-case literals of the builders that are values of a property, not feature types.
        private static readonly string[] ValueLiterals =
        {
            "OBSERVATION", "FORECAST", "NO_CHANGE", "WEAKEN", "INTENSIFY",
            "PROVIDED", "NOT_PROVIDED", "NOT_AVAILABLE", "NOT_IDENTIFIABLE", "NO_VOLCANIC_ASH_EXPECTED",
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

                    records.Add(new Record(Path.GetFileName(path), feature.FeatureType!, GeoPackageDataTables.TableFor(feature.Geometry.Kind), GeoPackagePropertiesJson.Write(feature)));
                }
            }

            return records;
        }

        private static IEnumerable<string> KeysOf(Record record)
        {
            using (System.Text.Json.JsonDocument document = System.Text.Json.JsonDocument.Parse(record.Json))
                return document.RootElement.EnumerateObject().Select(p => p.Name).ToList();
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

        // The properties DTOs, not the samples, are the account of what a feature can carry: a key in a branch that no sample reaches counts too.
        [Fact]
        public void EveryKeyTheDtosDeclare_IsAColumn_OrNotPromotedWithAReason()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                HashSet<string> classified = view.ClassifiedKeys;
                foreach (string type in view.FeatureTypes)
                {
                    if (!GeoJsonDtoKeys.DtoByFeatureType.ContainsKey(type))
                    {
                        problems.Add(view.Name + ": no properties DTO declares the feature type '" + type + "'");
                        continue;
                    }

                    foreach (string key in GeoJsonDtoKeys.KeysOf(type).Where(k => !classified.Contains(k) && !GeometryNoteKeys.Contains(k)))
                        problems.Add(view.Name + ": the DTO of " + type + " declares the key '" + key + "', which is neither a column nor classified as not promoted");
                }
            }

            AssertNone(problems);
        }

        // The other direction, per view: every key of every entry of the registry is declared by the DTO of one of the feature types of the view.
        [Fact]
        public void TheRegistry_NamesNoKeyThatTheDtosOfItsFeatureTypesDoNotDeclare()
        {
            var problems = new SortedSet<string>(StringComparer.Ordinal);
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                var written = new HashSet<string>(view.FeatureTypes.Where(GeoJsonDtoKeys.DtoByFeatureType.ContainsKey).SelectMany(GeoJsonDtoKeys.KeysOf), StringComparer.Ordinal);
                foreach (GeoPackageViewKeyGroup group in view.KeyGroups)
                {
                    foreach (string key in group.Keys.Where(k => !written.Contains(k)))
                        problems.Add(view.Name + ": no DTO of " + string.Join("/", view.FeatureTypes) + " declares the key '" + key + "' (entry '" + group.Stem + "')");
                }

                foreach (string key in view.Columns.SelectMany(c => c.Keys).Where(k => !written.Contains(k)))
                    problems.Add(view.Name + ": a column reads the key '" + key + "', which no DTO of its feature types declares");
            }

            AssertNone(problems);
        }

        [Fact]
        public void TheDtoKeys_AreDerivedFromTheSerializedNamesOfEveryFeatureType_AndHoldTheKnownKeys()
        {
            // One DTO per feature type of the library (31), each found by its name and declaring that feature type.
            Assert.Equal(31, GeoJsonDtoKeys.DtoByFeatureType.Count);
            Assert.All(GeoJsonDtoKeys.DtoByFeatureType.Values, dto => Assert.True(typeof(Iwxxm.Net.Reports.IGeoJsonProperties).IsAssignableFrom(dto)));
            Assert.All(GeoJsonDtoKeys.DtoByFeatureType, pair => Assert.Contains("featureType", GeoJsonDtoKeys.KeysOfDto(pair.Value)));

            HashSet<string> sigmet = GeoJsonDtoKeys.KeysOf("SIGMET_EVOLVING_VOLUME");
            HashSet<string> airmet = GeoJsonDtoKeys.KeysOf("AIRMET_EVOLVING_VOLUME");
            Assert.Subset(sigmet, new HashSet<string> { "firDesignator", "lowerLimitSpecialValue", "speedOfMotionUom", "center", "radiusUom", "circleSegments", "droppedInteriorRings" });
            Assert.DoesNotContain("cloudTopAbove", sigmet);
            Assert.Subset(airmet, new HashSet<string> { "cloudTopAbove", "cloudBaseFlightLevel", "surfaceVisibilityUom", "surfaceWindSpeedUom", "surfaceVisibilityCauseUris" });
            Assert.Contains("patchCount", GeoJsonDtoKeys.KeysOf("CLOUD"));
            Assert.Subset(GeoJsonDtoKeys.KeysOf("SPACE_WEATHER_REGION"), new HashSet<string> { "issuingSwxcName", "intensity", "locationIndicatorUris", "center", "upperLimitNilReason" });
            Assert.Subset(GeoJsonDtoKeys.KeysOf("VOLCANO"), new HashSet<string> { "issuingVaacName", "originatingCentreName", "sourceElevationReference", "activityStatus", "iavceiNumber" });
            Assert.Equal(new[] { "droppedInteriorRings", "level", "levelFlightLevel", "levelModification", "levelNilReason", "levelReference", "levelSpecialValue", "levelUom" }, GeoJsonDtoKeys.KeysOf("TROPOPAUSE_CONTOUR").OrderBy(k => k, StringComparer.Ordinal));
            Assert.DoesNotContain("center", GeoJsonDtoKeys.KeysOf("JETSTREAM_CORE_POINT"));
        }

        // The registry spells the feature types again: each must be one of the 31 names of the library, and together with the ones that are
        // written without geometry they are all of them (a renamed type would otherwise leave the view selecting nothing).
        [Fact]
        public void EveryFeatureTypeOfTheViews_IsAKnownName_AndTogetherWithTheTypesWithoutGeometryTheyAreAllTheNames()
        {
            string[] names = Enum.GetValues(typeof(Iwxxm.Net.Reports.GeoJsonFeatureType)).Cast<Iwxxm.Net.Reports.GeoJsonFeatureType>()
                .Where(m => m != Iwxxm.Net.Reports.GeoJsonFeatureType.Unknown)
                .Select(Iwxxm.Net.Reports.GeoJsonFeatureTypes.ToName)
                .ToArray();
            Assert.Equal(31, names.Length);

            string[] inViews = GeoPackageViewRegistry.Views.SelectMany(v => v.FeatureTypes).Distinct(StringComparer.Ordinal).ToArray();
            Assert.All(inViews, t => Assert.Contains(t, names));
            Assert.All(FeatureTypesWithoutGeometry, t => Assert.Contains(t, names));
            Assert.Empty(inViews.Intersect(FeatureTypesWithoutGeometry, StringComparer.Ordinal));
            Assert.Equal(names.OrderBy(n => n, StringComparer.Ordinal), inViews.Concat(FeatureTypesWithoutGeometry).OrderBy(n => n, StringComparer.Ordinal));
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
                    foreach (GeoPackageViewColumn column in view.Columns.Where(c => c.Keys.Count == 1 && !IsElementOfArray(c)))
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

        // center_lon and center_lat read one number of the array of the key: the key's own kind is an array.
        private static bool IsElementOfArray(GeoPackageViewColumn column) =>
            column.Normalisation != null && column.Normalisation.StartsWith("element", StringComparison.Ordinal);

        private static void AssertNone(IEnumerable<string> problems)
        {
            string[] list = problems.ToArray();
            Assert.True(list.Length == 0, Environment.NewLine + string.Join(Environment.NewLine, list));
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

        [Fact]
        public void TheAliases_AreUniqueWithinAView_WithTheFixedOnesIncluded()
        {
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                // The names of gpkg_data_columns, the fixed columns and properties included: (table_name, name) is unique in the standard.
                List<string> aliases = GeoPackageSchemaExtension.ColumnsOf(view.Name).Select(e => e.Name).ToList();
                Assert.Equal(view.ColumnNames.Count, aliases.Count);
                Assert.Equal(aliases.Count, aliases.Distinct(StringComparer.OrdinalIgnoreCase).Count());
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

                // The value itself, not its text: on .NET Framework and Mono a double converts to 15 digits, which would lose the 17 of a coordinate.
                using (SqliteCommand select = connection.CreateCommand())
                {
                    select.CommandText = $"SELECT \"{column}\" FROM \"{definition.Name}\"";
                    object? value = select.ExecuteScalar();
                    return value == null || value is DBNull ? (double?)null : Convert.ToDouble(value, CultureInfo.InvariantCulture);
                }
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

        // The factors below are written again here, from the definitions of the units (1 ft = 0.3048 m, 1 NM = 1852 m, 1 mile = 1609.344 m).
        private static readonly (string Unit, double Factor)[] LengthUnits =
            { ("m", 1.0), ("[ft_i]", 0.3048), ("km", 1000.0), ("[nmi_i]", 1852.0), ("[mi_i]", 1609.344) };

        private static readonly (string Unit, double Factor)[] VerticalUnits = { ("M", 1.0), ("FT", 0.3048), ("km", 1000.0) };

        private static readonly (string Unit, double Factor)[] SpeedUnits = { ("[kn_i]", 1.0), ("m/s", 3600.0 / 1852.0), ("km/h", 1000.0 / 1852.0) };

        private static string ValueJson(GeoPackageViewColumn column, double value, string unit) =>
            "{\"" + column.Keys[0] + "\":" + value.ToString("R", CultureInfo.InvariantCulture) + ",\"" + column.Keys[1] + "\":\"" + unit + "\"}";

        private static void AssertConverts(GeoPackageViewDefinition view, string columnName, (string Unit, double Factor)[] known, string[] unknown)
        {
            GeoPackageViewColumn column = view.Columns.Single(c => c.Name == columnName);
            string shortName = view.Name.Substring(GeoPackageViewDefinition.NamePrefix.Length);
            const double value = 12.5;
            foreach ((string unit, double factor) in known)
            {
                double? actual = Evaluate(shortName, columnName, ValueJson(column, value, unit));
                Assert.True(actual.HasValue, view.Name + "." + columnName + " is NULL for " + unit);
                Assert.True(Math.Abs(actual!.Value - value * factor) <= Math.Abs(value * factor) * 1e-12, view.Name + "." + columnName + " for " + unit + ": " + actual.Value.ToString("R", CultureInfo.InvariantCulture));
            }

            foreach (string unit in unknown)
                Assert.Null(Evaluate(shortName, columnName, ValueJson(column, value, unit)));
        }

        private static GeoPackageViewDefinition ViewNamed(string shortName) =>
            GeoPackageViewRegistry.Views.Single(v => v.Name == GeoPackageViewDefinition.NamePrefix + shortName);

        [Theory]
        [InlineData("airmet_volumes", "surface_visibility_m")]
        [InlineData("sigmet_volumes", "radius_m")]
        public void ALengthInMetres_IsConverted_FromEveryLengthUnit_AndOtherUnitsGiveNull(string view, string column) =>
            AssertConverts(ViewNamed(view), column, LengthUnits, new[] { "M", "FT", "FL", "SM", "yd", string.Empty });

        [Fact]
        public void AVerticalLimitInMetres_IsConverted_FromMetresFeetAndKilometresOnly()
        {
            AssertConverts(ViewNamed("jetstream_symbols"), "level_m", VerticalUnits, new[] { "FL", "SM", "m", "[ft_i]", "[nmi_i]", "[mi_i]", "yd" });
            AssertConverts(ViewNamed("vona_volcanoes"), "source_elevation_m", VerticalUnits, new[] { "FL", "SM", "m", "[ft_i]", "[nmi_i]", "[mi_i]" });
        }

        // An elevation can be a vertical limit (QVACI) or a length (a volcanic ash advisory): the volcano view reads both.
        [Fact]
        public void TheVolcanoElevationInMetres_IsConverted_FromTheVerticalAndTheLengthUnits()
        {
            AssertConverts(ViewNamed("volcanoes"), "source_elevation_m", VerticalUnits.Concat(LengthUnits).ToArray(), new[] { "FL", "SM", "yd" });
        }

        [Fact]
        public void EverySpeedInKnots_OfEveryView_IsConverted_FromTheThreeUnitsOfTheLibrary()
        {
            int columns = 0;
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                foreach (GeoPackageViewColumn column in view.Columns.Where(c => c.Keys.Count == 2 && c.Name.EndsWith("_kt", StringComparison.Ordinal)))
                {
                    AssertConverts(view, column.Name, SpeedUnits, new[] { "mph", "kt", "m", string.Empty });
                    columns++;
                }
            }

            Assert.True(columns >= 8, "the speed columns were not found");
        }

        [Fact]
        public void EveryFlightLevel_OfEveryView_IsReadFromFlOnly()
        {
            int columns = 0;
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                foreach (GeoPackageViewColumn column in view.Columns.Where(c => c.Keys.Count == 2 && c.Name.EndsWith("_fl", StringComparison.Ordinal)))
                {
                    AssertConverts(view, column.Name, new[] { ("FL", 1.0) }, new[] { "FT", "M", "km", "SM", "m", "[ft_i]", "STD" });
                    columns++;
                }
            }

            Assert.True(columns >= 15, "the flight level columns were not found");
        }

        // The circle centre: the array stays in `center`, and its two numbers are also in center_lon and center_lat, exactly.
        [Fact]
        public void TheCircleCentre_IsAlsoTwoNumbers_InEveryViewThatHasIt()
        {
            string[] views = GeoPackageViewRegistry.Views.Where(v => v.Columns.Any(c => c.Name == "center")).Select(v => v.Name.Substring(GeoPackageViewDefinition.NamePrefix.Length)).ToArray();
            Assert.Equal(new[] { "airmet_volumes", "clouds", "icing", "sigmet_volumes", "space_weather_regions", "tca_cumulonimbus_clouds", "turbulence", "vaa_ash_clouds" }, views.OrderBy(v => v, StringComparer.Ordinal));

            foreach (string view in views)
            {
                Assert.True(ViewNamed(view).Columns.Any(c => c.Name == "center_lon" && c.SqlType == "REAL"), view);
                Assert.Equal(-77.7752162, Evaluate(view, "center_lon", "{\"center\":[-77.7752162,23.25]}"));
                Assert.Equal(23.25, Evaluate(view, "center_lat", "{\"center\":[-77.7752162,23.25]}"));
                // 17 significant digits: the numbers the JSON writer produces are read back exactly.
                Assert.Equal(-179.99999999999997, Evaluate(view, "center_lon", "{\"center\":[-179.99999999999997,89.12345678901234]}"));
                Assert.Equal(89.12345678901234, Evaluate(view, "center_lat", "{\"center\":[-179.99999999999997,89.12345678901234]}"));
                Assert.Null(Evaluate(view, "center_lon", "{\"radius\":5}"));
                Assert.Null(Evaluate(view, "center_lat", "{\"radius\":5}"));
            }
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

        // The reference documents every view and every typed column, each in the section of its own view, and nothing else: no section of a
        // view that does not exist and no row of a column that was removed (it is documentation of a file format: a change is a visible change).
        [Fact]
        public void TheReference_HasASectionForEveryView_WithExactlyItsTypedColumns()
        {
            string reference = File.ReadAllText(Path.Combine(RepositoryRoot(), "docs", "REFERENCE.md")).Replace("\r\n", "\n");
            MatchCollection headings = Regex.Matches(reference, "(?m)^#### `(iwxxm_v_\\w+)`[ \\t]*$");
            Assert.Equal(
                GeoPackageViewRegistry.Views.Select(v => v.Name).OrderBy(n => n, StringComparer.Ordinal),
                headings.Cast<Match>().Select(m => m.Groups[1].Value).OrderBy(n => n, StringComparer.Ordinal));

            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                Assert.Contains("| [`" + view.Name + "`](#" + view.Name + ") | `" + view.GeometryType + "` (`" + view.BaseTable + "`) | " +
                    string.Join(", ", view.FeatureTypes.Select(t => "`" + t + "`")) + " | " + view.ColumnNames.Count.ToString(CultureInfo.InvariantCulture) + " |", reference, StringComparison.Ordinal);

                Match heading = headings.Cast<Match>().Single(m => m.Groups[1].Value == view.Name);
                string rest = reference.Substring(heading.Index + heading.Length);
                Match next = Regex.Match(rest, "(?m)^(?:#{1,4} |---)");
                string section = next.Success ? rest.Substring(0, next.Index) : rest;

                Assert.Contains("; " + view.ColumnNames.Count.ToString(CultureInfo.InvariantCulture) + " columns (10 fixed, " + view.Columns.Count.ToString(CultureInfo.InvariantCulture) + " typed, `properties`).", section, StringComparison.Ordinal);

                string[] expected = view.Columns
                    .Select(c => "| `" + c.Name + "` | " + c.SqlType + " | " + c.Origin + " | " + (c.Normalisation ?? "as reported") + " | " + c.Alias + " | " + c.Description + " |")
                    .ToArray();
                string[] actual = section.Split('\n').Where(l => Regex.IsMatch(l, "^\\| `\\w+` \\| (?:REAL|INTEGER|TEXT) \\|")).ToArray();
                Assert.Equal(expected, actual); // the same rows, in the same order, and no other

                string notPromoted = "Not promoted: " + string.Join(", ", view.NotPromoted.Keys.Select(k => "`" + k + "`")) + ".";
                if (view.NotPromoted.Count > 0)
                    Assert.Contains(notPromoted, section, StringComparison.Ordinal);
                else
                    Assert.DoesNotContain("Not promoted:", section, StringComparison.Ordinal);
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
