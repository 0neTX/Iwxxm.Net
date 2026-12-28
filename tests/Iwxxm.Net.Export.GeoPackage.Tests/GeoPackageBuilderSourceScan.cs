using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// Reads the source of the GeoJSON feature builders to find the properties keys that they write for one feature type, whether or
    /// not a sample document reaches the branch that writes them. It is a reading of the source text, not a parser of C#: it relies on
    /// the shape the builders have (a <c>CreateBase(..., GeoJsonFeatureTypeNames.Type, ...)</c> statement followed by the keys added to that
    /// <c>props</c> list up to <c>features.Add(...)</c>, or a feature type handed to a helper method of the same file).
    /// </summary>
    /// <remarks>
    /// A key is a tuple <c>("key", value)</c>, or the stem of <c>AddVerticalLimit</c>, <c>AddSpeed</c> or <c>AddLength</c>, which stand for
    /// the keys that <c>GeoJsonProperties.cs</c> lists for them (read from that file, not written again here). The keys that the
    /// <c>GeoJsonFeature</c> factory adds for a surface (<c>center</c>, <c>radius</c>, <c>patchCount</c>, ...) come from the factory the block
    /// calls. A helper that a block calls in the same file is read too, so the keys of a type are never fewer than the builder writes (a helper
    /// shared by two types gives each type the keys of both: the registry must cover that superset or a test explains why not).
    /// </remarks>
    internal static class GeoPackageBuilderSourceScan
    {
        private static readonly Regex Declaration = new Regex(@"\n {8}(?:public|private|internal) (?:[^\n]*?(?<=[> ]))?(\w+)(?:<[^>\n]*>)?\(", RegexOptions.CultureInvariant);
        private static readonly Regex TupleKey = new Regex(@"\(\s*""([A-Za-z0-9]+)""\s*,", RegexOptions.CultureInvariant);
        private static readonly Regex Helper = new Regex(@"\b(AddVerticalLimit|AddSpeed|AddLength)\(\s*\w+\s*,\s*""(\w+)""", RegexOptions.CultureInvariant);
        private static readonly Regex Call = new Regex(@"\b(\w+)\(", RegexOptions.CultureInvariant);
        private static readonly Regex Factory = new Regex(@"GeoJsonFeature\.(For\w+|WithoutGeometry)\(", RegexOptions.CultureInvariant);

        private sealed class Source
        {
            public Source(string text)
            {
                Text = text;
                Starts = Declaration.Matches(text).Cast<Match>().Select(m => (m.Groups[1].Value, m.Index)).ToList();
            }

            public string Text { get; }

            public List<(string Name, int Index)> Starts { get; }

            public bool Declares(string name) => Starts.Any(s => s.Name == name);

            // The text of every method of that name, from its declaration to the next one.
            public string Body(string name)
            {
                var body = new System.Text.StringBuilder();
                for (int i = 0; i < Starts.Count; i++)
                {
                    if (Starts[i].Name == name)
                        body.Append(Text, Starts[i].Index, (i + 1 < Starts.Count ? Starts[i + 1].Index : Text.Length) - Starts[i].Index);
                }

                return body.ToString();
            }

            public string? MethodAt(int index) => Starts.LastOrDefault(s => s.Index <= index).Name;
        }

        private static readonly Lazy<Dictionary<string, Source>> Sources = new Lazy<Dictionary<string, Source>>(() =>
        {
            string directory = Path.Combine(RepositoryRoot(), "src", "Iwxxm.Net", "Infrastructure", "GeoJson");
            return Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains(Path.DirectorySeparatorChar + "Writing" + Path.DirectorySeparatorChar))
                .ToDictionary(f => Path.GetFileName(f), f => new Source(File.ReadAllText(f)), StringComparer.Ordinal);
        });

        private static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Iwxxm.Net.slnx")))
                directory = directory.Parent;

            if (directory == null)
                throw new InvalidOperationException("Iwxxm.Net.slnx was not found above the test output directory.");
            return directory.FullName;
        }

        /// <summary>The keys that a measure helper writes besides its stem, read from <c>GeoJsonProperties.cs</c> (<c>name + "Uom"</c> and so on).</summary>
        internal static IReadOnlyList<string> Suffixes(string helper)
        {
            Source properties = Sources.Value["GeoJsonProperties.cs"];
            return Regex.Matches(properties.Body(helper), @"name \+ ""(\w+)""", RegexOptions.CultureInvariant).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
        }

        /// <summary>
        /// Every key that the builders write for <paramref name="featureType"/>, with the number of places (blocks) that write that type; no block
        /// means the scan did not find the type, which a test treats as a failure.
        /// </summary>
        internal static (HashSet<string> Keys, int Blocks) KeysOf(string featureType)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            int blocks = 0;
            // The builders name a feature type through the GeoJsonFeatureTypeNames constant whose value is the name.
            string constant = "GeoJsonFeatureTypeNames." + typeof(Iwxxm.Net.Reports.GeoJsonFeatureType).Assembly
                .GetType("Iwxxm.Net.Reports.GeoJsonFeatureTypeNames", throwOnError: true)!
                .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
                .Where(f => (string?)f.GetRawConstantValue() == featureType).Select(f => f.Name).DefaultIfEmpty("?").First();
            string[] needles = { "\"" + featureType + "\"", constant };

            foreach (KeyValuePair<string, Source> file in Sources.Value.Where(f => f.Key.EndsWith("FeatureBuilder.cs", StringComparison.Ordinal)))
            {
                Source source = file.Value;
                string text = source.Text;
                foreach (string needle in needles)
                for (int at = text.IndexOf(needle, StringComparison.Ordinal); at >= 0; at = text.IndexOf(needle, at + needle.Length, StringComparison.Ordinal))
                {
                    if (needle == constant && at + needle.Length < text.Length && char.IsLetterOrDigit(text[at + needle.Length]))
                        continue; // a longer constant that starts with this one (TropicalCyclone, TropicalCycloneCentre)

                    int start = Math.Max(text.LastIndexOf(';', at), Math.Max(text.LastIndexOf('{', at), text.LastIndexOf('}', at))) + 1;
                    int statementEnd = text.IndexOf(';', at) + 1;
                    string statement = text.Substring(start, statementEnd - start);
                    string block = statement;

                    if (statement.Contains("CreateBase(") || statement.Contains("CreateAnalysisBase("))
                    {
                        // The keys added to the new list, up to the statement that adds the feature (or returns the list).
                        int add = text.IndexOf("features.Add(", statementEnd, StringComparison.Ordinal);
                        int ret = text.IndexOf("return props;", statementEnd, StringComparison.Ordinal);
                        int end = new[] { add, ret }.Where(i => i >= 0).DefaultIfEmpty(text.Length - 1).Min();
                        end = Math.Min(text.Length, text.IndexOf(';', end) + 1);
                        block = text.Substring(start, end - start);
                    }
                    else if (!Call.Matches(statement).Cast<Match>().Any(m => source.Declares(m.Groups[1].Value)))
                    {
                        continue; // the literal is not a feature type that is written here
                    }

                    blocks++;
                    var visited = new HashSet<string>(StringComparer.Ordinal);
                    Collect(block, source, keys, visited);

                    if (!Factory.IsMatch(Expand(block, source)))
                    {
                        // The list is built by a helper and the caller adds the feature: look for the factory call that uses the helper.
                        string? method = source.MethodAt(at);
                        foreach (Match call in Regex.Matches(text, @"features\.Add\(GeoJsonFeature\.(For\w+|WithoutGeometry)\([^;]*?\b" + Regex.Escape(method ?? "?") + @"\(", RegexOptions.CultureInvariant | RegexOptions.Singleline))
                            AddFactoryKeys(call.Groups[1].Value, keys);
                    }
                }
            }

            return (keys, blocks);
        }

        // The text of a block and of the helpers of the same file that it calls (depth first, each once).
        private static string Expand(string block, Source source)
        {
            var text = new System.Text.StringBuilder(block);
            foreach (string name in CalledHelpers(block, source))
                text.Append(source.Body(name));
            return text.ToString();
        }

        private static IEnumerable<string> CalledHelpers(string text, Source source) =>
            Call.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).Where(source.Declares).Distinct();

        private static void Collect(string text, Source source, HashSet<string> keys, HashSet<string> visited)
        {
            foreach (Match m in TupleKey.Matches(text))
                keys.Add(m.Groups[1].Value);

            foreach (Match m in Helper.Matches(text))
            {
                string stem = m.Groups[2].Value;
                keys.Add(stem);
                foreach (string suffix in Suffixes(m.Groups[1].Value))
                    keys.Add(stem + suffix);
            }

            foreach (Match m in Factory.Matches(text))
                AddFactoryKeys(m.Groups[1].Value, keys);

            foreach (string name in CalledHelpers(text, source))
            {
                if (visited.Add(name))
                    Collect(source.Body(name), source, keys, visited);
            }
        }

        // The keys the GeoJsonFeature factory adds itself (centre and radius of a circle, patch count, dropped rings).
        private static void AddFactoryKeys(string factory, HashSet<string> keys)
        {
            Source feature = Sources.Value["GeoJsonFeature.cs"];
            var visited = new HashSet<string>(StringComparer.Ordinal) { "GeoJsonFeature" }; // not the constructor: it is read below for the polygon factories only
            Collect(feature.Body(factory), feature, keys, visited);
            if (factory == "ForPolygon" || factory == "ForSurface" || factory == "ForSurfaces")
                Collect(feature.Body("GeoJsonFeature"), feature, keys, new HashSet<string>(StringComparer.Ordinal) { "GeoJsonFeature" });
        }
    }
}
