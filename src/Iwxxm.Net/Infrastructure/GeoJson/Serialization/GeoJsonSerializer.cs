using System.Text.Encodings.Web;
using System.Text.Json;

namespace Iwxxm.Net.Infrastructure.GeoJson.Serialization
{
    /// <summary>
    /// Serializes the GeoJSON DTOs with <see cref="JsonSerializer"/>. The options are the only place where the text format
    /// is decided: the escaping of strings (<see cref="JavaScriptEncoder.UnsafeRelaxedJsonEscaping"/>, decision D11), the
    /// non-finite property numbers as <c>null</c> (D13), and the layout (indented or compact).
    /// </summary>
    internal static class GeoJsonSerializer
    {
        private static readonly JsonSerializerOptions Compact = CreateOptions(indented: false);

        private static readonly JsonSerializerOptions Indented = CreateOptions(indented: true);

        /// <summary>Serializes a DTO by its runtime type.</summary>
        public static string Serialize(object value, bool indented) =>
            JsonSerializer.Serialize(value, value.GetType(), indented ? Indented : Compact);

        private static JsonSerializerOptions CreateOptions(bool indented)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = indented,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            options.Converters.Add(new NonFiniteAsNullDoubleConverter());
            options.Converters.Add(new GeoJsonPositionConverter());
            return options;
        }
    }
}
