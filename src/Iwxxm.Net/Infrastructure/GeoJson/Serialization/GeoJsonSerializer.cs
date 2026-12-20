using System.Text.Json;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Serialization
{
    /// <summary>
    /// Serializes the GeoJSON DTOs with <see cref="JsonSerializer"/>. The options are the only place where the text format
    /// is decided (<see cref="GeoJsonSerializerOptions"/>): the escaping of strings, the non-finite property numbers as
    /// <c>null</c> (D13), and the layout (indented or compact).
    /// </summary>
    internal static class GeoJsonSerializer
    {
        private static readonly JsonSerializerOptions Compact = GeoJsonSerializerOptions.Create(indented: false);

        private static readonly JsonSerializerOptions Indented = GeoJsonSerializerOptions.Create(indented: true);

        /// <summary>Serializes a DTO by its runtime type.</summary>
        public static string Serialize(object value, bool indented) =>
            JsonSerializer.Serialize(value, value.GetType(), indented ? Indented : Compact);
    }
}
