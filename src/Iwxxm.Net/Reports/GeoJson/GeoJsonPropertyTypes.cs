using System;
using System.Collections.Generic;
using System.Linq;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The properties DTO of each <c>featureType</c>. Derived from <see cref="GeoJsonFeatureTypeTable"/> (no reflection in the Domain layer); a test checks
    /// that it lists every DTO that declares a <c>featureType</c> through <see cref="GeoJsonSchemaAttribute"/>.
    /// </summary>
    internal static class GeoJsonPropertyTypes
    {
        private static readonly IReadOnlyDictionary<string, Type> ByFeatureType = BuildByFeatureType();

        private static IReadOnlyDictionary<string, Type> BuildByFeatureType()
        {
            var byFeatureType = new Dictionary<string, Type>(StringComparer.Ordinal);
            foreach ((GeoJsonFeatureType _, string name, Type dto) in GeoJsonFeatureTypeTable.Rows)
            {
                byFeatureType.Add(name, dto);
            }

            return byFeatureType;
        }

        private static readonly IReadOnlyDictionary<Type, string> ByType = ByFeatureType.ToDictionary(pair => pair.Value, pair => pair.Key);

        /// <summary>Every <c>featureType</c> the library produces, with the DTO of its properties.</summary>
        public static IReadOnlyDictionary<string, Type> All => ByFeatureType;

        /// <summary>The properties DTO of a featureType.</summary>
        /// <exception cref="InvalidOperationException">No DTO declares the featureType.</exception>
        public static Type For(string featureType) =>
            TryFor(featureType, out Type? type)
                ? type!
                : throw new InvalidOperationException($"No GeoJSON properties contract declares the featureType '{featureType}'.");

        /// <summary>The properties DTO of a featureType, when one declares it.</summary>
        public static bool TryFor(string featureType, out Type? type)
        {
            if (ByFeatureType.TryGetValue(featureType, out Type? found))
            {
                type = found;
                return true;
            }

            type = null;
            return false;
        }

        /// <summary>The <c>featureType</c> of a properties DTO, or <c>null</c> for a type that is not the properties of a feature.</summary>
        public static string? FeatureTypeOf(Type dto) => ByType.TryGetValue(dto, out string? featureType) ? featureType : null;
    }
}
