using System;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>
    /// Writes the <c>properties</c> column of a feature table from the properties DTO of the feature. It uses the same
    /// serializer as the GeoJSON exporter, so the text is the <c>properties</c> member of the feature in compact form.
    /// </summary>
    internal static class GeoPackagePropertiesJson
    {
        /// <summary>Writes the properties of a feature as a compact JSON object (the DTO decides the members and their order).</summary>
        /// <exception cref="ArgumentNullException"><paramref name="feature"/> is <c>null</c>.</exception>
        public static string Write(GeoPackageFeature feature)
        {
            if (feature == null)
                throw new ArgumentNullException(nameof(feature));

            object properties = GeoJsonFeatureCollectionWriter.PropertiesOf(feature.Feature.Properties);
            return GeoJsonSerializer.Serialize(properties, indented: false);
        }
    }
}
