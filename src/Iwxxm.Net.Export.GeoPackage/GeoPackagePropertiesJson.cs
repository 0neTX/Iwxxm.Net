using System;
using System.Text.Json;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>
    /// Writes the <c>properties</c> column of a feature table from the properties DTO of the feature. It uses the same
    /// serializer options as the GeoJSON exporter, so the text is the <c>properties</c> member of the feature in compact form.
    /// </summary>
    internal static class GeoPackagePropertiesJson
    {
        private static readonly JsonSerializerOptions Compact = GeoJsonSerializerOptions.Create(indented: false);

        /// <summary>Writes the properties of a feature as a compact JSON object (the DTO decides the members and their order).</summary>
        /// <exception cref="ArgumentNullException"><paramref name="feature"/> is <c>null</c>.</exception>
        public static string Write(GeoPackageFeature feature)
        {
            if (feature == null)
                throw new ArgumentNullException(nameof(feature));

            IGeoJsonProperties properties = feature.Properties;
            return JsonSerializer.Serialize(properties, properties.GetType(), Compact);
        }
    }
}
