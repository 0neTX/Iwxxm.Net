using System;
using System.Text.Json;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The properties of a feature whose <c>featureType</c> this version of the library does not know, for example one
    /// added by a later 2.x release, or that has none. Reading such a document does not fail: the feature keeps its raw
    /// properties, and writing it again writes them unchanged. <see cref="GeoJsonFeatureDto.GetFeatureType"/> is
    /// <see cref="GeoJsonFeatureType.Unknown"/> for it.
    /// </summary>
    public sealed class UnknownGeoJsonProperties : IGeoJsonProperties
    {
        private static readonly JsonElement EmptyObject = JsonDocument.Parse("{}").RootElement.Clone();

        /// <summary>The properties of a feature that was not given any: an empty <see cref="Raw"/> object and no <see cref="FeatureType"/>.</summary>
        internal static readonly UnknownGeoJsonProperties Empty = new UnknownGeoJsonProperties(null, EmptyObject, true);

        /// <summary>Initializes the properties of a feature of an unknown type.</summary>
        /// <param name="featureType">The <c>featureType</c> string as it is in the document; <c>null</c> when the document has none.</param>
        /// <param name="raw">The <c>properties</c> value as it is in the document.</param>
        /// <exception cref="ArgumentException"><paramref name="raw"/> is not a JSON object, or <paramref name="featureType"/> is a name that the library declares.</exception>
        public UnknownGeoJsonProperties(string? featureType, JsonElement raw)
        {
            if (raw.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("The raw properties must be a JSON object.", nameof(raw));
            }

            if (featureType != null && GeoJsonFeatureTypes.TryParse(featureType, out _))
            {
                throw new ArgumentException("The featureType '" + featureType + "' is known to the library: use its typed properties DTO.", nameof(featureType));
            }

            FeatureType = featureType;
            Raw = raw;
        }

        private UnknownGeoJsonProperties(string? featureType, JsonElement raw, bool trusted)
        {
            FeatureType = featureType;
            Raw = raw;
        }

        /// <summary>Keeps what the reader found, whatever its kind (a <c>null</c> or non-object <c>properties</c> value round-trips unchanged).</summary>
        internal static UnknownGeoJsonProperties FromDocument(string? featureType, JsonElement raw) => new UnknownGeoJsonProperties(featureType, raw, true);

        /// <summary>
        /// The <c>featureType</c> string as it is in the document; <c>null</c> when the properties have no <c>featureType</c>
        /// string (and for a feature that was not given properties).
        /// </summary>
        public string? FeatureType { get; }

        /// <summary>The whole <c>properties</c> value as it is in the document (an object, including <c>featureType</c>, in a document of the library).</summary>
        public JsonElement Raw { get; }
    }
}
