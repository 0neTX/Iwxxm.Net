using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// The featureType names are written in several places (the enum map, the DTO table, each properties DTO, the builders). These
    /// tests keep the copies equal, so a rename or a typo in one of them fails here and not in a consumer.
    /// </summary>
    public sealed class GeoJsonFeatureTypeTablesConsistencyTests
    {
        // Upper-case literals of the GeoJSON feature builders that are values of a property, not feature types.
        private static readonly string[] GeoJsonValueLiterals =
        {
            "NOT_AVAILABLE", "NOT_IDENTIFIABLE", "NOT_PROVIDED", "NO_VOLCANIC_ASH_EXPECTED", "PROVIDED",
        };

        // Upper-case literals of the CSV row builders that are not GeoJSON feature types: the feature types that only the CSV has,
        // and values of a column.
        private static readonly string[] CsvOnlyLiterals =
        {
            "AIRMET_CANCELLATION", "AIRMET_TRANSLATION_FAILED", "QVACI_TRANSLATION_FAILED", "SIGMET_CANCELLATION", "SIGMET_TRANSLATION_FAILED",
            "SPACEWX_TRANSLATION_FAILED", "TCA_TRANSLATION_FAILED", "VAA_TRANSLATION_FAILED", "VOLCANIC_ASH", "VONA_NOTICE",
            "CANCEL", "CAVOK", "CB", "G17", "NIL", "RADIATION", "TROPOPAUSE",
        };

        private static string[] AllNames() =>
            Enum.GetValues(typeof(GeoJsonFeatureType)).Cast<GeoJsonFeatureType>()
                .Where(m => m != GeoJsonFeatureType.Unknown)
                .Select(GeoJsonFeatureTypes.ToName)
                .ToArray();

        [Fact]
        public void TheThirtyOneNames_AreTheKeysOfTheDtoTable_AndEachParsesToAMember()
        {
            string[] names = AllNames();
            Assert.Equal(31, names.Length);
            Assert.Equal(names.OrderBy(n => n, StringComparer.Ordinal), GeoJsonPropertyTypes.All.Keys.OrderBy(n => n, StringComparer.Ordinal));

            foreach (string name in GeoJsonPropertyTypes.All.Keys)
            {
                Assert.NotEqual(GeoJsonFeatureType.Unknown, GeoJsonFeatureTypes.Parse(name));
            }
        }

        [Fact]
        public void TheSingleTable_HasExactlyOneRowPerEnumMember_PerSchemaName_AndPerNameConstant()
        {
            var rows = GeoJsonFeatureTypeTable.Rows;

            GeoJsonFeatureType[] members = Enum.GetValues(typeof(GeoJsonFeatureType)).Cast<GeoJsonFeatureType>().Where(m => m != GeoJsonFeatureType.Unknown).ToArray();
            Assert.Equal(members.OrderBy(m => m), rows.Select(r => r.Member).OrderBy(m => m));
            Assert.Equal(rows.Length, rows.Select(r => r.Member).Distinct().Count());
            Assert.Equal(rows.Length, rows.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
            Assert.Equal(rows.Length, rows.Select(r => r.Dto).Distinct().Count());

            string[] schemaNames = GeoJsonSchemas.Names.Where(n => n != "metadata").OrderBy(n => n, StringComparer.Ordinal).ToArray();
            Assert.Equal(schemaNames, rows.Select(r => r.Name).OrderBy(n => n, StringComparer.Ordinal));

            string[] constants = typeof(GeoJsonFeatureTypeNames).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral)
                .Select(f => (string)f.GetRawConstantValue()!)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToArray();
            Assert.Equal(schemaNames, constants);

            // The constant is named like the enum member, so a row cannot point a member at another member's name.
            foreach (var row in rows)
            {
                Assert.Equal(row.Member.ToString(), typeof(GeoJsonFeatureTypeNames).GetFields(BindingFlags.Public | BindingFlags.Static).Single(f => (string?)f.GetRawConstantValue() == row.Name).Name);
            }
        }

        [Fact]
        public void EveryPropertiesDto_DeclaresTheSameName_InItsSchemaAttribute_ItsConstAttribute_AndItsDefaultFeatureType()
        {
            foreach (KeyValuePair<string, Type> pair in GeoJsonPropertyTypes.All)
            {
                string name = pair.Key;
                Type dto = pair.Value;

                GeoJsonSchemaAttribute schema = Assert.Single(dto.GetCustomAttributes(typeof(GeoJsonSchemaAttribute), false).Cast<GeoJsonSchemaAttribute>());
                Assert.Equal(name, schema.Name);

                PropertyInfo property = Assert.IsAssignableFrom<PropertyInfo>(dto.GetProperty("FeatureType", BindingFlags.Instance | BindingFlags.Public));
                Assert.Equal(typeof(string), property.PropertyType);
                Assert.Equal("featureType", Assert.Single(property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).Cast<JsonPropertyNameAttribute>()).Name);

                GeoJsonConstAttribute constant = Assert.Single(property.GetCustomAttributes(typeof(GeoJsonConstAttribute), false).Cast<GeoJsonConstAttribute>());
                Assert.Equal(name, constant.Value);

                object instance = Activator.CreateInstance(dto)!;
                Assert.Equal(name, (string?)property.GetValue(instance));
                Assert.Equal(name, GeoJsonFeatureTypes.ToName(GeoJsonFeatureTypes.Parse((string?)property.GetValue(instance))));
                Assert.Equal(name, GeoJsonPropertyTypes.FeatureTypeOf(dto));
            }
        }

        [Fact]
        public void EveryFeatureTypeLiteralOfTheGeoJsonBuilders_IsAKnownName_OrAValueLiteral()
        {
            AssertLiteralsAreKnown(Path.Combine("src", "Iwxxm.Net", "Infrastructure", "GeoJson", "Features"), GeoJsonValueLiterals);
        }

        [Fact]
        public void EveryFeatureTypeLiteralOfTheCsvRowBuilders_IsAKnownName_OrACsvOnlyLiteral()
        {
            AssertLiteralsAreKnown(Path.Combine("src", "Iwxxm.Net", "Infrastructure", "Csv", "Rows"), GeoJsonValueLiterals.Concat(CsvOnlyLiterals).ToArray());
        }

        [Fact]
        public void TheLiteralAllowLists_AreNotStale_AndNeverRepeatAKnownName()
        {
            string[] names = AllNames();
            Assert.Empty(GeoJsonValueLiterals.Concat(CsvOnlyLiterals).Intersect(names, StringComparer.Ordinal));

            string geoJson = LiteralsIn(Path.Combine("src", "Iwxxm.Net", "Infrastructure", "GeoJson", "Features"));
            string csv = LiteralsIn(Path.Combine("src", "Iwxxm.Net", "Infrastructure", "Csv", "Rows"));
            Assert.All(GeoJsonValueLiterals, l => Assert.Contains("\"" + l + "\"", geoJson, StringComparison.Ordinal));
            Assert.All(CsvOnlyLiterals, l => Assert.Contains("\"" + l + "\"", csv, StringComparison.Ordinal));
        }

        private static void AssertLiteralsAreKnown(string relativeFolder, string[] allowed)
        {
            var known = new HashSet<string>(AllNames(), StringComparer.Ordinal);
            known.UnionWith(allowed);

            var unknown = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Match match in Regex.Matches(LiteralsIn(relativeFolder), "\"([A-Z][A-Z0-9]*(?:_[A-Z0-9]+)*)\""))
            {
                if (!known.Contains(match.Groups[1].Value))
                {
                    unknown.Add(match.Groups[1].Value);
                }
            }

            Assert.True(unknown.Count == 0, relativeFolder + " has upper-case literals that are neither a featureType nor allowed: " + string.Join(", ", unknown));
        }

        private static string LiteralsIn(string relativeFolder)
        {
            string folder = Path.Combine(RepositoryRoot(), relativeFolder);
            string[] files = Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal).ToArray();
            Assert.NotEmpty(files);
            return string.Concat(files.Select(File.ReadAllText));
        }

        private static string RepositoryRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found above " + AppContext.BaseDirectory + ".");
        }
    }
}
