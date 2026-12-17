using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Serialization
{
    /// <summary>The properties DTO of each <c>featureType</c>, found through <see cref="GeoJsonSchemaAttribute"/>.</summary>
    internal static class GeoJsonPropertyTypes
    {
        private static readonly Lazy<IReadOnlyDictionary<string, Type>> Registry = new Lazy<IReadOnlyDictionary<string, Type>>(() =>
            typeof(GeoJsonSchemaAttribute).Assembly.GetTypes()
                .Select(t => (Type: t, Name: t.GetCustomAttribute<GeoJsonSchemaAttribute>()?.Name))
                .Where(x => x.Name != null && x.Name != "metadata")
                .ToDictionary(x => x.Name!, x => x.Type, StringComparer.Ordinal));

        /// <summary>The properties DTO of a featureType.</summary>
        /// <exception cref="InvalidOperationException">No DTO declares the featureType.</exception>
        public static Type For(string featureType) =>
            Registry.Value.TryGetValue(featureType, out Type? type)
                ? type!
                : throw new InvalidOperationException($"No GeoJSON properties contract declares the featureType '{featureType}'.");
    }
}
