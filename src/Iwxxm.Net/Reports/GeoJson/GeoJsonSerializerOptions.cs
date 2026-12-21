using System;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The <see cref="JsonSerializerOptions"/> that the library uses for the GeoJSON DTOs, for code that reads or writes
    /// <see cref="GeoJsonFeatureCollectionDto"/> (or one of the DTOs it holds) itself and wants its own settings on top.
    /// </summary>
    /// <remarks>
    /// The converters of the contract (positions, geometries, instants) are attached to the DTOs by attributes, so a plain
    /// <c>new JsonSerializerOptions()</c> already reads and writes them. These options add what attributes cannot:
    /// the string escaping of the exporter (<see cref="JavaScriptEncoder.UnsafeRelaxedJsonEscaping"/>) and the rule that a
    /// non-finite <c>double</c> property is written as <c>null</c>. Serialization is reflection-based: the library provides no
    /// <c>JsonSerializerContext</c>, so it is not compatible with Native AOT or trimming.
    /// </remarks>
    public static class GeoJsonSerializerOptions
    {
        /// <summary>
        /// Creates a new options instance with the settings of the GeoJSON exporter. The caller owns it and can change it
        /// until it is first used by a serializer (<c>System.Text.Json</c> then makes it read-only).
        /// </summary>
        /// <param name="indented"><c>true</c> to write indented, multi-line JSON; <c>false</c> (default) for compact JSON.</param>
        public static JsonSerializerOptions Create(bool indented = false)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = indented,
                // Indented output uses LF on every platform; System.Text.Json would otherwise use Environment.NewLine (CRLF on Windows).
                NewLine = "\n",
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            options.Converters.Add(new NonFiniteAsNullDoubleConverter());
            return options;
        }

        /// <summary>
        /// Adds to your own options the one rule that the DTO attributes cannot carry: a non-finite <c>double</c> property is
        /// written as <c>null</c>. The encoder, naming policy and every other setting of <paramref name="options"/> are kept.
        /// </summary>
        /// <param name="options">Options that no serializer has used yet.</param>
        /// <returns><paramref name="options"/>, to chain the call.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">A serializer already used <paramref name="options"/>.</exception>
        public static JsonSerializerOptions Configure(JsonSerializerOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (!options.Converters.Any(converter => converter is NonFiniteAsNullDoubleConverter))
            {
                options.Converters.Add(new NonFiniteAsNullDoubleConverter());
            }

            return options;
        }
    }
}
