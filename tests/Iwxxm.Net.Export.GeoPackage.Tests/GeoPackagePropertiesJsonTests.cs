using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The <c>properties</c> column must hold the <c>properties</c> member of the GeoJSON exporter, in compact form.
    /// The members, their order, the escaping and the number format are decided by the properties DTO and the shared
    /// serializer, so these tests compare against the real exporter output of the sample documents.
    /// </summary>
    public sealed class GeoPackagePropertiesJsonTests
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
        public void Properties_AreTheCompactGeoJsonPropertiesText_Verbatim(string sample)
        {
            IwxxmDocument document = Parse(sample);
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(document);
            var geoJson = IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Default);
            Assert.True(geoJson.IsSuccess);
            using JsonDocument parsed = JsonDocument.Parse(geoJson.Value);
            JsonElement[] expected = parsed.RootElement.GetProperty("features").EnumerateArray().ToArray();

            Assert.Equal(expected.Length, model.Features.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                // The raw text of a parsed element is the text as written, so this also checks key order and number formatting.
                string expectedText = expected[i].GetProperty("properties").GetRawText();
                Assert.Equal(expectedText, GeoPackagePropertiesJson.Write(model.Features[i]));
            }
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void Properties_ParsedAreJsonEqualToThePrettyGeoJsonProperties_InTheSameOrder(string sample)
        {
            IwxxmDocument document = Parse(sample);
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(document);
            var geoJson = IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Pretty);
            Assert.True(geoJson.IsSuccess);
            using JsonDocument parsed = JsonDocument.Parse(geoJson.Value);
            JsonElement[] expected = parsed.RootElement.GetProperty("features").EnumerateArray().ToArray();

            for (int i = 0; i < expected.Length; i++)
            {
                using JsonDocument actual = JsonDocument.Parse(GeoPackagePropertiesJson.Write(model.Features[i]));
                AssertJsonEqual(expected[i].GetProperty("properties"), actual.RootElement, sample + " feature " + i);
            }
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void Properties_AreCompactObjectsStartingWithTheFeatureType(string sample)
        {
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(Parse(sample));

            foreach (GeoPackageFeature feature in model.Features)
            {
                string text = GeoPackagePropertiesJson.Write(feature);

                Assert.DoesNotContain("\n", text);
                Assert.StartsWith("{\"featureType\":\"" + feature.FeatureType + "\"", text, StringComparison.Ordinal);
            }
        }

        [Fact]
        public void Write_NullFeature_Throws() =>
            Assert.Throws<ArgumentNullException>(() => GeoPackagePropertiesJson.Write(null!));

        [Fact]
        public void Samples_IncludeFeaturesWithArraysAndMeasures()
        {
            var all = SampleFiles.All().Select(a => (string)a[0])
                .SelectMany(n => GeoPackageFeatureSource.Read(Parse(n)).Features)
                .Select(GeoPackagePropertiesJson.Write)
                .ToList();

            Assert.Contains(all, text => text.Contains("[") && text.Contains("]"));
            Assert.Contains(all, text => text.Contains("Uom"));
        }

        private static void AssertJsonEqual(JsonElement expected, JsonElement actual, string where)
        {
            Assert.True(expected.ValueKind == actual.ValueKind, where + ": kind");
            switch (expected.ValueKind)
            {
                case JsonValueKind.Object:
                    JsonProperty[] e = expected.EnumerateObject().ToArray();
                    JsonProperty[] a = actual.EnumerateObject().ToArray();
                    Assert.Equal(e.Select(p => p.Name), a.Select(p => p.Name));
                    for (int i = 0; i < e.Length; i++)
                        AssertJsonEqual(e[i].Value, a[i].Value, where + "/" + e[i].Name);
                    break;
                case JsonValueKind.Array:
                    JsonElement[] ea = expected.EnumerateArray().ToArray();
                    JsonElement[] aa = actual.EnumerateArray().ToArray();
                    Assert.Equal(ea.Length, aa.Length);
                    for (int i = 0; i < ea.Length; i++)
                        AssertJsonEqual(ea[i], aa[i], where + "[" + i + "]");
                    break;
                case JsonValueKind.String:
                    Assert.True(expected.GetString() == actual.GetString(), where);
                    break;
                case JsonValueKind.Number:
                    Assert.Equal(expected.GetDouble(), actual.GetDouble());
                    break;
            }
        }
    }
}
