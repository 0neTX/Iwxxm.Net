using System.Text.Json;

namespace Iwxxm.Net.Reports
{
    /// <summary>Checks the constant discriminators (<c>type</c>, <c>featureType</c>) of the GeoJSON DTOs while reading.</summary>
    internal static class GeoJsonConstants
    {
        /// <summary>Accepts only <paramref name="expected"/>.</summary>
        /// <exception cref="JsonException">The member holds another value, or none (<c>null</c>).</exception>
        public static void Check(string member, string expected, string? actual)
        {
            if (!string.Equals(expected, actual, System.StringComparison.Ordinal))
            {
                throw new JsonException("The member '" + member + "' must be '" + expected + "', not " + (actual == null ? "null" : "'" + actual + "'") + ".");
            }
        }
    }
}
