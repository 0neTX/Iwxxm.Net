using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using Xunit;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// The table of the minimum members that reading requires (<c>docs/REFERENCE.md</c>, "Minimum members for reading") is
    /// derived from the <c>required</c> keys of the embedded JSON Schemas. It fails when the two drift apart.
    /// </summary>
    public sealed class GeoJsonRequiredMembersDocumentationTests
    {
        private static readonly string[] CommonKeys = { "featureType", "reportId", "reportType", "issueTimeUtc" };

        [Fact]
        public void TheRequiredMembersTable_MatchesTheRequiredKeysOfTheSchemas()
        {
            string section = Section();
            var expectedRows = new List<string>();
            var withoutExtras = new List<string>();

            foreach (string name in GeoJsonSchemas.Names.Where(n => n != "metadata").OrderBy(n => n, StringComparer.Ordinal))
            {
                string[] required = Required(name);
                Assert.True(CommonKeys.All(k => required.Contains(k)), name + " must require the four common members.");
                string[] extra = required.Except(CommonKeys).ToArray();
                if (extra.Length == 0)
                {
                    withoutExtras.Add("`" + name + "`");
                }
                else
                {
                    expectedRows.Add("| `" + name + "` | " + string.Join(", ", extra.Select(k => "`" + k + "`")) + " |");
                }
            }

            string[] documentedRows = section.Split('\n').Where(l => l.StartsWith("| `", StringComparison.Ordinal) && !l.StartsWith("| `featureType`", StringComparison.Ordinal)).ToArray();
            Assert.Equal(expectedRows, documentedRows);
            Assert.Contains("only the four common members: " + string.Join(", ", withoutExtras) + ".", section, StringComparison.Ordinal);
        }

        [Fact]
        public void TheMetadataRequiredMembers_AreInTheDocumentationSentence()
        {
            string section = Section();
            string[] quoted = Required("metadata").Select(k => "`" + k + "`").ToArray();
            string list = string.Join(", ", quoted.Take(quoted.Length - 1)) + " and " + quoted[quoted.Length - 1];

            Assert.Contains("`metadata` needs " + list + " (an entry", section, StringComparison.Ordinal);
        }

        private static string[] Required(string name)
        {
            string text = GeoJsonSchemas.GetSchema(name);
            JsonNode schema = JsonNode.Parse(text)!;
            return schema["required"]!.AsArray().Select(n => n!.GetValue<string>()).ToArray();
        }

        private static string Section()
        {
            string text = File.ReadAllText(Path.Combine(RepositoryRoot(), "docs", "REFERENCE.md")).Replace("\r\n", "\n");
            int start = text.IndexOf("**Minimum members for reading.**", StringComparison.Ordinal);
            Assert.True(start >= 0, "docs/REFERENCE.md must have a 'Minimum members for reading' paragraph.");
            int end = text.IndexOf("\n**To a stream or a writer.**", start, StringComparison.Ordinal);
            Assert.True(end > start, "The 'Minimum members for reading' paragraph must be followed by 'To a stream or a writer'.");
            return text.Substring(start, end - start);
        }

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
