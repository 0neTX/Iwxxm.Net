using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Iwxxm.Net.Infrastructure.GeoJson;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// Compares the candidate writer (<c>Utf8GeoJsonWriter</c>, over <c>Utf8JsonWriter</c>) with the production writer
    /// (<c>Rfc8259JsonWriter</c>) on every golden document, pretty and compact. The JSON values must be the same. The
    /// layout differences are listed in <c>writer-differences.txt</c> in the test output folder, which is the input of the
    /// approval recorded in <c>docs/specs/json-schema-upgrade.md</c>.
    /// </summary>
    public sealed class Utf8WriterComparisonTests
    {
        private static readonly GeoJsonExportOptions CompactWithoutBoundingBox = new GeoJsonExportOptions(indented: false, includeBoundingBox: false);

        public static IEnumerable<object[]> Cases() => SuiteFiles().Concat(SigwxFiles());

        [Theory]
        [MemberData(nameof(Cases))]
        public void Utf8Writer_ProducesTheSameJsonValues_AsTheProductionWriter(string sample)
        {
            foreach (GeoJsonExportOptions options in new[] { GeoJsonExportOptions.Pretty, CompactWithoutBoundingBox })
            {
                string production = Write(sample, options, (sb, indented) => new Rfc8259JsonWriter(sb, indented));
                string candidate = Write(sample, options, (sb, indented) => new Utf8GeoJsonWriter(sb, indented));

                Assert.True(JsonNode.DeepEquals(JsonNode.Parse(production), JsonNode.Parse(candidate)),
                    $"{Path.GetFileName(sample)} ({(options.Indented ? "pretty" : "compact")}): the JSON values differ.");
            }
        }

        [Fact]
        public void Utf8Writer_LayoutDifferences_AreWrittenToTheReport()
        {
            var report = new StringBuilder();
            int identical = 0;
            int total = 0;

            foreach (string sample in SuiteFiles().Concat(SigwxFiles()).Select(p => (string)p.Single()))
            {
                foreach (GeoJsonExportOptions options in new[] { GeoJsonExportOptions.Pretty, CompactWithoutBoundingBox })
                {
                    total++;
                    string production = Write(sample, options, (sb, indented) => new Rfc8259JsonWriter(sb, indented));
                    string candidate = Write(sample, options, (sb, indented) => new Utf8GeoJsonWriter(sb, indented));
                    string mode = options.Indented ? "pretty" : "compact";

                    if (production == candidate)
                    {
                        identical++;
                        continue;
                    }

                    // The same tokens once the insignificant whitespace is removed: the difference is layout only.
                    bool sameTokens = JsonNode.Parse(production)!.ToJsonString() == JsonNode.Parse(candidate)!.ToJsonString();
                    int firstDifference = FirstDifference(production, candidate);
                    report.AppendLine($"{Path.GetFileName(sample)} [{mode}] layout only: {(sameTokens ? "yes" : "no")}; " +
                        $"first difference at character {firstDifference}: " +
                        $"production '{Excerpt(production, firstDifference)}' | candidate '{Excerpt(candidate, firstDifference)}'");
                }
            }

            string header = $"Byte-identical: {identical} of {total} documents.{Environment.NewLine}";
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "writer-differences.txt"), header + report, new UTF8Encoding(false));
        }

        private static string Write(string sample, GeoJsonExportOptions options, Func<StringBuilder, bool, IGeoJsonWriter> create)
        {
            var document = Parse(sample);
            IReadOnlyList<GeoJsonFeature> features = document.Accept(new GeoJsonFeatureCollector());
            return GeoJsonFeatureCollectionWriter.Write(document, features, options, create);
        }

        private static IwxxmDocument Parse(string sample)
        {
            if (Path.GetFileName(sample) == "sigwx-swh-2025-2.xml")
            {
                return IwxxmSigwxParser.ParseFile(sample).Value;
            }

            return IwxxmParser.ParseFile(sample).Value;
        }

        private static IEnumerable<object[]> SuiteFiles() =>
            Directory.GetFiles("Samples/wmo-examples", "*.xml")
                .OrderBy(p => p, StringComparer.Ordinal)
                .Select(p => new object[] { p });

        private static IEnumerable<object[]> SigwxFiles() =>
            new[] { Path.Combine("Samples", "sigwx-swh-2025-2.xml") }.Select(p => new object[] { p });

        private static int FirstDifference(string a, string b)
        {
            int n = Math.Min(a.Length, b.Length);
            for (int i = 0; i < n; i++)
            {
                if (a[i] != b[i]) return i;
            }

            return n;
        }

        private static string Excerpt(string text, int at) =>
            text.Substring(Math.Min(at, text.Length), Math.Min(40, Math.Max(0, text.Length - at))).Replace("\n", "\\n");
    }
}
