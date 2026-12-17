using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// The JSON Schemas of the GeoJSON properties: the embedded resources are the schemas generated from the public DTOs
    /// (synchronisation), and every feature of the golden GeoJSON files conforms to the schema of its <c>featureType</c>
    /// (conformance). Set <c>IWXXM_UPDATE_SCHEMAS=1</c> to rewrite the resource files from the DTOs.
    /// </summary>
    public sealed class GeoJsonSchemaTests
    {
        private const string ResourcePrefix = "Iwxxm.Net/Resources/GeoJsonSchema/";
        private const string UpdateVariable = "IWXXM_UPDATE_SCHEMAS";

        [Fact]
        public void EmbeddedSchemas_AreTheSchemasGeneratedFromTheKeyTable()
        {
            IReadOnlyDictionary<string, string> generated = GeoJsonSchemaGenerator.GenerateAll();
            var embeddedNames = typeof(IwxxmParser).Assembly.GetManifestResourceNames()
                .Where(n => n.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                .Select(n => n.Substring(ResourcePrefix.Length))
                .ToList();

            Assert.Equal(generated.Keys.OrderBy(n => n, StringComparer.Ordinal), embeddedNames.OrderBy(n => n, StringComparer.Ordinal));

            foreach (KeyValuePair<string, string> schema in generated)
            {
                Assert.Equal(schema.Value, ReadEmbedded(ResourcePrefix + schema.Key));
            }
        }

        [Fact]
        public void SchemaTypes_HaveOneSchemaPerFeatureTypeAndTheMetadata()
        {
            // 31 featureTypes of the chart and the reports, plus the root metadata.
            IReadOnlyDictionary<string, Type> types = GeoJsonSchemaGenerator.SchemaTypes();

            Assert.Equal(32, types.Count);
            Assert.Contains("metadata", types.Keys);
            Assert.Equal(types.Count, GeoJsonSchemaGenerator.GenerateAll().Count);
        }

        [Fact]
        public void NonFiniteNumbers_AreNullInTheSchema_AndOptionalStringsAreNot()
        {
            JsonNode schema = Schema("TURBULENCE.schema.json");
            JsonNode? degreeNumericCode = schema["properties"]!["degreeNumericCode"];
            JsonNode? degreeUri = schema["properties"]!["degreeUri"];
            JsonNode? top = schema["properties"]!["top"];

            Assert.Equal("integer", degreeNumericCode!["type"]!.GetValue<string>());
            Assert.Equal("string", degreeUri!["type"]!.GetValue<string>());
            Assert.Equal(new[] { "number", "null" }, top!["type"]!.AsArray().Select(n => n!.GetValue<string>()));
        }

        [Fact]
        public void EveryFeatureOfTheGoldenFiles_ConformsToTheSchemaOfItsFeatureType()
        {
            var checkedFeatures = new List<string>();
            var errors = new List<string>();

            foreach (string file in GoldenPrettyFiles())
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
                JsonElement root = document.RootElement;
                string name = Path.GetFileName(file);

                if (root.TryGetProperty("metadata", out JsonElement metadata))
                {
                    AddErrors(errors, name + " metadata", metadata, Schema(GeoJsonSchemaGenerator.MetadataFileName));
                }

                foreach (JsonElement feature in root.GetProperty("features").EnumerateArray())
                {
                    JsonElement properties = feature.GetProperty("properties");
                    string featureType = properties.GetProperty("featureType").GetString()!;
                    checkedFeatures.Add(featureType);
                    AddErrors(errors, $"{name} {featureType} {feature.GetProperty("id").GetString()}", properties,
                        Schema(GeoJsonSchemaGenerator.FileNameOf(featureType)));
                }
            }

            Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            Assert.NotEmpty(checkedFeatures);
        }

        [Fact]
        public void Validator_RejectsAnUndeclaredKey()
        {
            using JsonDocument document = JsonDocument.Parse("{\"featureType\":\"CLOUD\",\"reportId\":\"x\",\"reportType\":\"WAFS\",\"issueTimeUtc\":\"2026-12-17T00:00:00Z\",\"unknownKey\":1}");

            IReadOnlyList<string> errors = GeoJsonSchemaValidator.Validate(document.RootElement, Schema("TURBULENCE.schema.json"));

            Assert.Contains(errors, e => e.Contains("unknownKey", StringComparison.Ordinal));
        }

        [Fact]
        public void UpdateSchemas_WhenRequested()
        {
            if (Environment.GetEnvironmentVariable(UpdateVariable) != "1")
            {
                return;
            }

            string directory = Path.Combine(RepositoryRoot(), "src", "Iwxxm.Net", "Resources", "GeoJsonSchema");
            Directory.CreateDirectory(directory);
            foreach (string stale in Directory.GetFiles(directory, "*.schema.json"))
            {
                File.Delete(stale);
            }

            foreach (KeyValuePair<string, string> schema in GeoJsonSchemaGenerator.GenerateAll())
            {
                File.WriteAllText(Path.Combine(directory, schema.Key), schema.Value, new UTF8Encoding(false));
            }
        }

        private static void AddErrors(List<string> errors, string where, JsonElement value, JsonNode schema)
        {
            foreach (string error in GeoJsonSchemaValidator.Validate(value, schema))
            {
                errors.Add($"{where}: {error}");
            }
        }

        private static JsonNode Schema(string fileName) => JsonNode.Parse(ReadEmbedded(ResourcePrefix + fileName))!;

        private static string ReadEmbedded(string resourceName)
        {
            using Stream stream = typeof(IwxxmParser).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException("Embedded schema not found: " + resourceName);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        private static IEnumerable<string> GoldenPrettyFiles() =>
            Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Golden"), "*.pretty.geojson", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal);

        private static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Iwxxm.Net.slnx")))
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? throw new InvalidOperationException("Iwxxm.Net.slnx was not found above the test output directory.");
        }
    }
}
