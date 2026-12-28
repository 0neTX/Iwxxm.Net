using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Iwxxm.Net
{
    /// <summary>
    /// The JSON Schemas (draft 2020-12) of the GeoJSON properties: one per <c>featureType</c> and one for the root
    /// <c>metadata</c>. A consumer validates an exported document against them with its own JSON Schema validator
    /// (the core package has no third-party dependency), and then reads it with the DTOs of <c>Iwxxm.Net.Reports</c>.
    /// </summary>
    public static class GeoJsonSchemas
    {
        private const string ResourcePrefix = "Iwxxm.Net/Resources/GeoJsonSchema/";
        private const string ResourceSuffix = ".schema.json";

        private static readonly Lazy<IReadOnlyList<string>> AvailableNames = new Lazy<IReadOnlyList<string>>(() =>
            Array.AsReadOnly(typeof(GeoJsonSchemas).Assembly.GetManifestResourceNames()
                .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal) && name.EndsWith(ResourceSuffix, StringComparison.Ordinal))
                .Select(name => name.Substring(ResourcePrefix.Length, name.Length - ResourcePrefix.Length - ResourceSuffix.Length))
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray()));

        /// <summary>
        /// The names accepted by <see cref="GetSchema"/>: every <c>featureType</c> (for example <c>METAR_OBSERVATION</c>)
        /// and <c>metadata</c>.
        /// </summary>
        public static IReadOnlyList<string> Names => AvailableNames.Value;

        /// <summary>Returns the JSON Schema text of a featureType, or of <c>metadata</c>.</summary>
        /// <param name="name">A name from <see cref="Names"/>.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException"><paramref name="name"/> is not a name of <see cref="Names"/>.</exception>
        public static string GetSchema(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (!AvailableNames.Value.Contains(name))
            {
                throw new ArgumentException("No GeoJSON schema is named '" + name + "'. The names are listed by GeoJsonSchemas.Names.", nameof(name));
            }

            using (Stream stream = typeof(GeoJsonSchemas).Assembly.GetManifestResourceStream(ResourcePrefix + name + ResourceSuffix)
                ?? throw new InvalidOperationException("The embedded schema '" + name + "' is missing from the assembly."))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
