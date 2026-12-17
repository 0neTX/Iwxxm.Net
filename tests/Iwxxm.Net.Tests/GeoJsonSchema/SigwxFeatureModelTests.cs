using System.Collections.Generic;
using System.IO;
using System.Linq;
using Iwxxm.Net.Infrastructure.GeoJson;
using Iwxxm.Net.Infrastructure.GeoJson.Features;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// Equivalence of the typed SIGWX models and the GeoJSON features: for every feature of a chart, the typed model and the
    /// GeoJSON feature with the same <c>id</c> carry the same properties, with the same keys in the same order.
    /// </summary>
    public sealed class SigwxFeatureModelTests
    {
        public static IEnumerable<object[]> Samples() =>
            new[] { "WAFS-Example.xml", "sigwx-swh-2025-2.xml" }.Select(name => new object[] { name });

        [Theory]
        [MemberData(nameof(Samples))]
        public void TypedFeatures_CarryTheSameProperties_AsTheGeoJsonFeaturesWithTheSameId(string sampleName)
        {
            string path = sampleName == "WAFS-Example.xml"
                ? Path.Combine("Samples", "wmo-examples", sampleName)
                : Path.Combine("Samples", sampleName);

            var result = IwxxmSigwxParser.ParseFile(path);
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));
            var sigwx = Assert.IsType<Sigwx>(result.Value);

            IReadOnlyList<SigwxFeature> typed = SigwxFeatureFactory.Create(sigwx);
            IReadOnlyList<GeoJsonFeature> geoJson = sigwx.Accept(new GeoJsonFeatureCollector());

            Assert.Equal(geoJson.Count, typed.Count);
            Assert.Equal(typed.Count, typed.Select(t => t.Id).Distinct().Count());

            foreach (SigwxFeature model in typed)
            {
                GeoJsonFeature feature = Assert.Single(geoJson, f => f.Id == model.Id);

                var expected = feature.Properties.Where(p => p.Value != null).ToList();
                var actual = SigwxFeatureProperties.Of(model).Where(p => p.Value != null).ToList();

                Assert.Equal(expected.Select(p => p.Key), actual.Select(p => p.Key));
                for (int i = 0; i < expected.Count; i++)
                {
                    Assert.True(Equals(expected[i].Value, actual[i].Value),
                        $"{model.Id} ({model.FeatureType}), property '{expected[i].Key}': GeoJSON '{expected[i].Value}', typed '{actual[i].Value}'.");
                }
            }
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void TypedFeatures_HaveTheFeatureTypeOfTheirGeoJsonFeature(string sampleName)
        {
            string path = sampleName == "WAFS-Example.xml"
                ? Path.Combine("Samples", "wmo-examples", sampleName)
                : Path.Combine("Samples", sampleName);

            var sigwx = Assert.IsType<Sigwx>(IwxxmSigwxParser.ParseFile(path).Value);
            IReadOnlyList<GeoJsonFeature> geoJson = sigwx.Accept(new GeoJsonFeatureCollector());

            foreach (SigwxFeature model in SigwxFeatureFactory.Create(sigwx))
            {
                GeoJsonFeature feature = Assert.Single(geoJson, f => f.Id == model.Id);
                Assert.Equal(model.FeatureType, feature.Properties.First(p => p.Key == "featureType").Value);
            }
        }
    }
}
