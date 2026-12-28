using System;
using System.Collections.Generic;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Converts between <see cref="GeoJsonFeatureType"/> and the <c>featureType</c> string of a GeoJSON feature. The match
    /// is case-sensitive and ordinal. Both directions derive from <see cref="GeoJsonFeatureTypeTable"/> (no reflection).
    /// </summary>
    public static class GeoJsonFeatureTypes
    {
        private static readonly IReadOnlyDictionary<GeoJsonFeatureType, string> Names = BuildNames();

        private static readonly IReadOnlyDictionary<string, GeoJsonFeatureType> ByName = BuildByName();

        /// <summary>Returns the wire name (the <c>featureType</c> string) of a member, for example <c>JETSTREAM</c>.</summary>
        /// <param name="featureType">A member other than <see cref="GeoJsonFeatureType.Unknown"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="featureType"/> is <see cref="GeoJsonFeatureType.Unknown"/> or not a defined member.</exception>
        public static string ToName(GeoJsonFeatureType featureType)
        {
            if (Names.TryGetValue(featureType, out string? name) && name != null)
            {
                return name;
            }

            throw new ArgumentOutOfRangeException(nameof(featureType), featureType, "The value has no featureType name.");
        }

        /// <summary>
        /// Returns the member of a wire name, or <see cref="GeoJsonFeatureType.Unknown"/> when the text is <c>null</c>, empty,
        /// differs in case, or is not a featureType of this version of the library. It never throws.
        /// </summary>
        /// <param name="name">A <c>featureType</c> string, for example <c>JETSTREAM</c>.</param>
        public static GeoJsonFeatureType Parse(string? name) => TryParse(name, out GeoJsonFeatureType featureType) ? featureType : GeoJsonFeatureType.Unknown;

        /// <summary>Converts a wire name to its member.</summary>
        /// <param name="name">A <c>featureType</c> string, for example <c>JETSTREAM</c>.</param>
        /// <param name="featureType">The member; <see cref="GeoJsonFeatureType.Unknown"/> when the method returns <c>false</c>.</param>
        /// <returns><c>true</c> when <paramref name="name"/> is a featureType of this version of the library.</returns>
        public static bool TryParse(string? name, out GeoJsonFeatureType featureType)
        {
            if (name != null && ByName.TryGetValue(name, out featureType))
            {
                return true;
            }

            featureType = GeoJsonFeatureType.Unknown;
            return false;
        }

        private static IReadOnlyDictionary<GeoJsonFeatureType, string> BuildNames()
        {
            var names = new Dictionary<GeoJsonFeatureType, string>();
            foreach ((GeoJsonFeatureType member, string name, Type _) in GeoJsonFeatureTypeTable.Rows)
            {
                names.Add(member, name);
            }

            return names;
        }

        private static IReadOnlyDictionary<string, GeoJsonFeatureType> BuildByName()
        {
            var byName = new Dictionary<string, GeoJsonFeatureType>(StringComparer.Ordinal);
            foreach (KeyValuePair<GeoJsonFeatureType, string> pair in Names)
            {
                byName.Add(pair.Value, pair.Key);
            }

            return byName;
        }
    }
}
