using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Reads the <c>properties</c> of a feature as the DTO of its <c>featureType</c>, and writes it as the DTO it is at run time.
    /// The <c>featureType</c> is a member of the <c>properties</c> object itself, so the object is buffered once and the
    /// order of the members, inside it or in the feature, does not matter. A featureType that the library does not
    /// declare, or none, gives an <see cref="UnknownGeoJsonProperties"/>; a featureType that it declares and members that do
    /// not match its DTO are a <see cref="JsonException"/>.
    /// </summary>
    internal sealed class GeoJsonPropertiesConverter : JsonConverter<IGeoJsonProperties>
    {
        /// <summary>A <c>null</c> token must reach <see cref="Read"/>, which keeps it as the raw value.</summary>
        public override bool HandleNull => true;

        /// <inheritdoc />
        public override IGeoJsonProperties Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            JsonElement root = document.RootElement;

            // Anything that is not an object with a featureType string is kept as it is: the library neither rejects
            // nor drops what it cannot type: the raw value is written back as it was read.
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("featureType", out JsonElement featureType)
                || featureType.ValueKind != JsonValueKind.String)
            {
                return UnknownGeoJsonProperties.FromDocument(null, root.Clone());
            }

            string name = featureType.GetString() ?? string.Empty;
            if (!GeoJsonPropertyTypes.TryFor(name, out Type? dto))
            {
                return UnknownGeoJsonProperties.FromDocument(name, root.Clone());
            }

            return (IGeoJsonProperties)(JsonSerializer.Deserialize(root.GetRawText(), dto!, options)
                ?? throw new JsonException("The properties of the feature are null."));
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, IGeoJsonProperties value, JsonSerializerOptions options)
        {
            if (value is UnknownGeoJsonProperties unknown)
            {
                unknown.Raw.WriteTo(writer);
                return;
            }

            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}
