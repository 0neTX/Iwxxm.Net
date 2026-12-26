using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        // featureType values that only the CSV export writes. The CSV has one row per report, so a report that has no GeoJSON
        // feature of its own still gets a row: a cancellation (SIGMET_CANCELLATION) and a report whose translation failed (the
        // *_TRANSLATION_FAILED values, one per report family). Keep this list to the names the samples make the exporter write.
        private static readonly string[] CsvOnlyFeatureTypes =
        {
            "AIRMET_TRANSLATION_FAILED", "SIGMET_CANCELLATION", "SIGMET_TRANSLATION_FAILED", "SPACEWX_TRANSLATION_FAILED",
            "TCA_TRANSLATION_FAILED", "VAA_TRANSLATION_FAILED",
        };

        // Feature types that no sample under Samples produces, so the coverage guard cannot check them. Add a sample that
        // produces one and remove it from this list; the guard fails when a listed type is produced.
        private static readonly string[] FeatureTypesWithoutSample =
        {
            "OBSERVED_ASH_CONDITIONS",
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
        public void EveryFeatureTypeTheGeoJsonExportEmitsForTheSamples_IsAKnownName()
        {
            var unknown = new SortedSet<string>(StringComparer.Ordinal);
            foreach (string name in EmittedGeoJsonFeatureTypes.Value.SelectMany(pair => pair.Value))
            {
                if (!GeoJsonFeatureTypes.TryParse(name, out GeoJsonFeatureType parsed) || parsed == GeoJsonFeatureType.Unknown)
                {
                    unknown.Add(name);
                }
            }

            Assert.True(unknown.Count == 0, "The GeoJSON export wrote featureType values that are not known: " + string.Join(", ", unknown));
        }

        [Fact]
        public void EveryFeatureTypeTheCsvExportEmitsForTheSamples_IsAKnownName_OrACsvOnlyType()
        {
            var known = new HashSet<string>(AllNames(), StringComparer.Ordinal);
            known.UnionWith(CsvOnlyFeatureTypes);

            var unexpected = new SortedSet<string>(StringComparer.Ordinal);
            foreach (string name in EmittedCsvFeatureTypes.Value.SelectMany(pair => pair.Value))
            {
                if (!known.Contains(name))
                {
                    unexpected.Add(name);
                }
            }

            Assert.True(unexpected.Count == 0, "The CSV export wrote featureType values that are neither a GeoJSON feature type nor a CSV-only type: " + string.Join(", ", unexpected));
        }

        [Fact]
        public void TheSamples_ProduceEveryFeatureType_ExceptTheListedOnes()
        {
            Assert.Empty(FeatureTypesWithoutSample.Intersect(EmittedGeoJsonFeatureTypes.Value.SelectMany(pair => pair.Value), StringComparer.Ordinal));

            string[] produced = EmittedGeoJsonFeatureTypes.Value.SelectMany(pair => pair.Value).Distinct(StringComparer.Ordinal).ToArray();
            Assert.Equal(
                AllNames().Except(FeatureTypesWithoutSample, StringComparer.Ordinal).OrderBy(n => n, StringComparer.Ordinal),
                produced.OrderBy(n => n, StringComparer.Ordinal));
        }

        // Every sample that the parser reads; a sample that does not read is skipped, as the other sample-driven tests do.
        private static readonly Lazy<List<(string Sample, IwxxmDocument Document)>> ParsedSamples = new Lazy<List<(string, IwxxmDocument)>>(() =>
        {
            var parsed = new List<(string, IwxxmDocument)>();
            foreach (string file in Directory.GetFiles("Samples", "*.xml", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
            {
                Result<IwxxmDocument> result = IwxxmParser.ParseFile(file);
                if (result.IsSuccess)
                {
                    parsed.Add((file, result.Value!));
                }
            }

            Assert.NotEmpty(parsed);
            return parsed;
        });

        // The featureType strings of the GeoJSON export of every sample, read back with the library's own DTOs.
        private static readonly Lazy<Dictionary<string, string[]>> EmittedGeoJsonFeatureTypes = new Lazy<Dictionary<string, string[]>>(() =>
        {
            JsonSerializerOptions options = GeoJsonSerializerOptions.Create();
            var emitted = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var item in ParsedSamples.Value)
            {
                string sample = item.Sample;
                IwxxmDocument document = item.Document;
                Result<string> exported = IwxxmGeoJsonExporter.Default.Export(document);
                Assert.True(exported.IsSuccess, sample + " was read but could not be exported: " + string.Join(" | ", exported.Errors));

                GeoJsonFeatureCollectionDto collection = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(exported.Value!, options)!;
                emitted[sample] = collection.Features.Select(FeatureTypeString).ToArray();
            }

            Assert.NotEmpty(emitted);
            return emitted;
        });

        // The FeatureType column of every row of the CSV export of every sample.
        private static readonly Lazy<Dictionary<string, string[]>> EmittedCsvFeatureTypes = new Lazy<Dictionary<string, string[]>>(() =>
        {
            var emitted = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var item in ParsedSamples.Value)
            {
                string sample = item.Sample;
                IwxxmDocument document = item.Document;
                Result<string> exported = IwxxmCsvExporter.Default.Export(document);
                Assert.True(exported.IsSuccess, sample + " was read but could not be exported: " + string.Join(" | ", exported.Errors));

                List<List<string>> rows = ReadCsv(exported.Value!);
                int column = rows[0].IndexOf("FeatureType");
                Assert.True(column >= 0, "The CSV of " + sample + " has no FeatureType column.");
                emitted[sample] = rows.Skip(1).Select(row => row[column]).ToArray();
            }

            Assert.NotEmpty(emitted);
            return emitted;
        });

        private static string FeatureTypeString(GeoJsonFeatureDto feature)
        {
            if (feature.Properties is JsonElement element)
            {
                return element.GetProperty("featureType").GetString()!;
            }

            // A typed properties DTO: its FeatureType member holds the string that was read.
            return (string)feature.Properties.GetType().GetProperty("FeatureType")!.GetValue(feature.Properties)!;
        }

        // A minimal RFC 4180 reader: quoted fields, doubled quotes and line breaks inside quotes.
        private static List<List<string>> ReadCsv(string csv)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < csv.Length; i++)
            {
                char c = csv[i];
                if (quoted)
                {
                    if (c == '"' && i + 1 < csv.Length && csv[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        quoted = false;
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
                else if (c == '"')
                {
                    quoted = true;
                }
                else if (c == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < csv.Length && csv[i + 1] == '\n')
                    {
                        i++;
                    }

                    row.Add(field.ToString());
                    field.Clear();
                    rows.Add(row);
                    row = new List<string>();
                }
                else
                {
                    field.Append(c);
                }
            }

            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }

            return rows;
        }
    }
}
