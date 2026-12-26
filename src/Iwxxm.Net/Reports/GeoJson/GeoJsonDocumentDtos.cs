using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// An RFC 7946 <c>FeatureCollection</c>: the report metadata and the features, as the GeoJSON exporter writes it.
    /// Member order is the order of the declarations. Read a document with
    /// <c>JsonSerializer.Deserialize&lt;GeoJsonFeatureCollectionDto&gt;(json)</c>; see <see cref="GeoJsonSerializerOptions"/>
    /// to pass your own options.
    /// </summary>
    public sealed class GeoJsonFeatureCollectionDto
    {
        /// <summary>The GeoJSON object type; always <c>FeatureCollection</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("FeatureCollection")]
        public string Type { get => "FeatureCollection"; private set => GeoJsonConstants.Check("type", "FeatureCollection", value); }

        /// <summary>The bounding box <c>[minLon, minLat, maxLon, maxLat]</c> in degrees, when requested and known; <c>null</c> otherwise.</summary>
        [JsonPropertyName("bbox"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull), JsonConverter(typeof(GeoJsonDoubleListConverter))]
        public IReadOnlyList<double>? BoundingBox { get => _boundingBox; init => _boundingBox = GeoJsonLists.FreezeOrNull(value, "bbox"); }
        private IReadOnlyList<double>? _boundingBox;

        /// <summary>The report-level metadata: identification, status, usage and, for a SIGWX chart, its vertical bounds.</summary>
        [JsonPropertyName("metadata"), JsonRequired]
        public MetadataProperties Metadata { get; init; } = new MetadataProperties();

        /// <summary>The features of the document, in the order of the report.</summary>
        [JsonPropertyName("features"), JsonRequired]
        public IReadOnlyList<GeoJsonFeatureDto> Features { get => _features; init => _features = GeoJsonLists.Freeze(value, "features"); }
        private IReadOnlyList<GeoJsonFeatureDto> _features = GeoJsonLists.Empty<GeoJsonFeatureDto>();
    }

    /// <summary>
    /// An RFC 7946 <c>Feature</c>. <see cref="Geometry"/> is one of the geometry DTOs, or <c>null</c>. Read the properties
    /// with <see cref="GetProperties()"/> or <see cref="GetProperties{T}()"/>, which give the DTO of the feature's
    /// <c>featureType</c>.
    /// </summary>
    public sealed class GeoJsonFeatureDto
    {
        /// <summary>The GeoJSON object type; always <c>Feature</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("Feature")]
        public string Type { get => "Feature"; private set => GeoJsonConstants.Check("type", "Feature", value); }

        /// <summary>The identifier of the feature (the <c>gml:id</c> of its source element); <c>null</c> when the source has none.</summary>
        [JsonPropertyName("id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; init; }

        /// <summary>
        /// The geometry as the DTO of its concrete type (<see cref="GeoJsonPointGeometryDto"/>, <see cref="GeoJsonPolygonGeometryDto"/>, ...),
        /// or <c>null</c> for a feature without geometry.
        /// </summary>
        [JsonPropertyName("geometry"), JsonRequired, JsonConverter(typeof(GeoJsonGeometryConverter))]
        public GeoJsonGeometryDto? Geometry { get; init; }

        /// <summary>
        /// The raw <c>properties</c> of the feature, typed as <see cref="object"/> because the DTO depends on the
        /// <c>featureType</c>. After a read it is a <see cref="JsonElement"/>; do not cast it, call
        /// <see cref="GetProperties()"/> or <see cref="GetProperties{T}()"/> instead. A feature that was not given properties
        /// holds an empty object, which is written as <c>{}</c> and which <see cref="GetProperties()"/> rejects.
        /// </summary>
        [JsonPropertyName("properties"), JsonRequired]
        public object Properties { get; init; } = new object();

        /// <summary>
        /// Returns the <c>featureType</c> of the feature as an enumeration, without reading the other properties. It never
        /// throws: <see cref="GeoJsonFeatureType.Unknown"/> means that the properties have no <c>featureType</c> string, or
        /// that it is not known to this version of the library (for example one added by a later 2.x release; use
        /// <see cref="GeoJsonFeatureTypes.Parse"/> on the raw string to log it). A feature built by hand with a properties
        /// DTO gives the featureType of that DTO. The serialized output is not affected.
        /// </summary>
        public GeoJsonFeatureType GetFeatureType()
        {
            if (Properties is IGeoJsonProperties typed)
            {
                return GeoJsonFeatureTypes.Parse(GeoJsonPropertyTypes.FeatureTypeOf(typed.GetType()));
            }

            if (Properties is JsonElement element
                && element.ValueKind == JsonValueKind.Object
                && element.TryGetProperty("featureType", out JsonElement featureType)
                && featureType.ValueKind == JsonValueKind.String)
            {
                return GeoJsonFeatureTypes.Parse(featureType.GetString());
            }

            return GeoJsonFeatureType.Unknown;
        }

        /// <summary>
        /// Returns the properties as the DTO of the feature's <c>featureType</c>, for example
        /// <see cref="MetarObservationProperties"/> for <c>METAR_OBSERVATION</c>. Switch on the returned type to handle every
        /// featureType.
        /// </summary>
        /// <exception cref="JsonException">
        /// The properties have no <c>featureType</c>, the featureType is not one of the library
        /// (<see cref="GeoJsonSchemas.Names"/> lists them), or the members do not match the DTO.
        /// </exception>
        public IGeoJsonProperties GetProperties()
        {
            if (Properties is IGeoJsonProperties typed)
            {
                return typed;
            }

            if (!(Properties is JsonElement element)
                || element.ValueKind != JsonValueKind.Object
                || !element.TryGetProperty("featureType", out JsonElement featureType)
                || featureType.ValueKind != JsonValueKind.String)
            {
                throw new JsonException("The properties of the feature have no 'featureType' member, so the DTO to read them with cannot be chosen.");
            }

            string name = featureType.GetString() ?? string.Empty;
            if (!GeoJsonPropertyTypes.TryFor(name, out Type? dto))
            {
                throw new JsonException("No GeoJSON properties DTO is declared for the featureType '" + name + "'. GeoJsonSchemas.Names lists the featureTypes of the library.");
            }

            return (IGeoJsonProperties)(JsonSerializer.Deserialize(element.GetRawText(), dto!, ReadOptions)
                ?? throw new JsonException("The properties of the feature are null."));
        }

        /// <summary>
        /// Returns the properties as the DTO <typeparamref name="T"/>, after checking that the feature's <c>featureType</c>
        /// is the one of <typeparamref name="T"/>: a <c>SPECI_OBSERVATION</c> feature is not read as
        /// <see cref="MetarObservationProperties"/>.
        /// </summary>
        /// <typeparam name="T">The properties DTO of the featureType of this feature.</typeparam>
        /// <exception cref="InvalidOperationException"><typeparamref name="T"/> is not the properties DTO of a featureType (it is a metadata DTO).</exception>
        /// <exception cref="JsonException">The feature has another featureType, or the properties do not match the DTO.</exception>
        public T GetProperties<T>() where T : class, IGeoJsonProperties
        {
            string expected = GeoJsonPropertyTypes.FeatureTypeOf(typeof(T))
                ?? throw new InvalidOperationException(typeof(T).FullName + " is not the properties DTO of a GeoJSON featureType.");

            IGeoJsonProperties properties = GetProperties();
            if (properties is T typed)
            {
                return typed;
            }

            string actual = GeoJsonPropertyTypes.FeatureTypeOf(properties.GetType()) ?? properties.GetType().FullName;
            throw new JsonException("The feature has the featureType '" + actual + "', not '" + expected + "' (" + typeof(T).FullName + ").");
        }

        private static readonly JsonSerializerOptions ReadOptions = GeoJsonSerializerOptions.Create();
    }
}
