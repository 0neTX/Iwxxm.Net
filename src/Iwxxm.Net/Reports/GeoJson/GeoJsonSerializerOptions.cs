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
    /// The converters of the contract (positions, geometries, instants, the properties of a feature, and the rule for
    /// non-finite numbers) are attached to the DTOs by attributes, so a plain <c>new JsonSerializerOptions()</c> (or none) already
    /// reads and writes them: <c>JsonSerializer.Deserialize&lt;GeoJsonFeatureCollectionDto&gt;(json)</c> gives typed properties
    /// and reads <c>null</c> back as <see cref="double.NaN"/>. These options add the string escaping of the exporter
    /// (<see cref="JavaScriptEncoder.UnsafeRelaxedJsonEscaping"/>), the line feed of indented output, and the same non-finite
    /// rule at the options level. Serialization is reflection-based: the library provides no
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
        /// Adds to your own options the rule that a non-finite <c>double</c> is written as <c>null</c> and read back as
        /// <see cref="double.NaN"/> (the DTOs already carry it by attributes; this keeps it for values that are not members of a DTO).
        /// The encoder, naming policy and every other setting of <paramref name="options"/> are kept.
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
