using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// An RFC 7946 <c>FeatureCollection</c>: the report metadata and the features, as the GeoJSON exporter writes it.
    /// Member order is the order of the declarations. Read a document with
    /// <c>JsonSerializer.Deserialize&lt;GeoJsonFeatureCollectionDto&gt;(json)</c>, with or without options; see <see cref="GeoJsonSerializerOptions"/>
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

        /// <summary>
        /// Returns a new collection that holds <paramref name="features"/> and a <see cref="BoundingBox"/> computed from them
        /// (<see cref="GeoJsonBoundingBoxes.Of"/>; <c>null</c> when they have no position), so a filtered subset gets a tight
        /// box. It works from any C# language version (no <c>init</c> accessors needed). The list is copied, so later changes
        /// to the argument do not affect the collection.
        /// <para>
        /// <see cref="Metadata"/> is kept as it is: it describes the source document (identification, status, usage, vertical
        /// bounds), not the features. In particular <see cref="MetadataProperties.ReportCount"/> and
        /// <see cref="MetadataProperties.SigwxReports"/> are NOT recomputed and still describe the whole source bulletin.
        /// </para>
        /// </summary>
        /// <param name="features">The features of the new collection, in the order to keep.</param>
        /// <returns>The new collection; this instance is not changed.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="features"/> is <c>null</c>.</exception>
        /// <exception cref="JsonException"><paramref name="features"/> contains <c>null</c>.</exception>
        public GeoJsonFeatureCollectionDto WithFeatures(IEnumerable<GeoJsonFeatureDto> features)
        {
            if (features == null)
            {
                throw new ArgumentNullException(nameof(features));
            }

            IReadOnlyList<GeoJsonFeatureDto> frozen = GeoJsonLists.Freeze(new List<GeoJsonFeatureDto>(features), "features");
            return new GeoJsonFeatureCollectionDto
            {
                BoundingBox = GeoJsonBoundingBoxes.Of(frozen),
                Metadata = Metadata,
                Features = frozen,
            };
        }
    }

    /// <summary>
    /// An RFC 7946 <c>Feature</c>. <see cref="Geometry"/> is one of the geometry DTOs, or <c>null</c>. <see cref="Properties"/> is
    /// the DTO of the feature's <c>featureType</c>, chosen while the feature is read (<see cref="UnknownGeoJsonProperties"/> for a
    /// featureType that this version of the library does not know), so <c>switch (feature.Properties)</c> needs no other call.
    /// </summary>
    public sealed class GeoJsonFeatureDto
    {
        /// <summary>The GeoJSON object type; always <c>Feature</c>. A document with another value is rejected when it is read.</summary>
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
        /// The properties of the feature, as the DTO of its <c>featureType</c> (for example <see cref="MetarObservationProperties"/>
        /// for <c>METAR_OBSERVATION</c>), or an <see cref="UnknownGeoJsonProperties"/> for a featureType that this version of the
        /// library does not declare. Properties without a <c>featureType</c> string are an <see cref="UnknownGeoJsonProperties"/> too. A feature that was
        /// not given properties holds an empty <see cref="UnknownGeoJsonProperties"/>, which is written as <c>{}</c>. A document
        /// whose members do not match the DTO of its featureType is rejected with a <see cref="JsonException"/> when it is read.
        /// </summary>
        [JsonPropertyName("properties"), JsonRequired]
        public IGeoJsonProperties Properties { get => _properties; init => _properties = value ?? throw new ArgumentNullException(nameof(value)); }
        private IGeoJsonProperties _properties = UnknownGeoJsonProperties.Empty;

        /// <summary>
        /// Returns the <c>featureType</c> of the feature as an enumeration, without reading the other properties. It never
        /// throws: <see cref="GeoJsonFeatureType.Unknown"/> means that the properties are an <see cref="UnknownGeoJsonProperties"/>
        /// (no <c>featureType</c> string, or one that is not known to this version of the library, for example one added by a
        /// later 2.x release; its raw string is <see cref="UnknownGeoJsonProperties.FeatureType"/>) or a metadata DTO. The serialized output is not affected.
        /// </summary>
        public GeoJsonFeatureType GetFeatureType()
        {
            if (Properties is UnknownGeoJsonProperties unknown)
            {
                return GeoJsonFeatureTypes.Parse(unknown.FeatureType);
            }

            return GeoJsonFeatureTypes.Parse(GeoJsonPropertyTypes.FeatureTypeOf(Properties.GetType()));
        }

        /// <summary>
        /// Returns <see cref="Properties"/> as the DTO of the feature's <c>featureType</c>. It is kept as a convenience for code
        /// written before <see cref="Properties"/> was typed: switch on the returned type to handle every featureType.
        /// Read <see cref="Properties"/> itself to get an <see cref="UnknownGeoJsonProperties"/> instead of an exception.
        /// </summary>
        /// <exception cref="JsonException">
        /// The properties have no <c>featureType</c>, or the featureType is not one of the library
        /// (<see cref="GeoJsonSchemas.Names"/> lists them).
        /// </exception>
        public IGeoJsonProperties GetProperties()
        {
            if (Properties is UnknownGeoJsonProperties unknown)
            {
                if (unknown.FeatureType == null)
                {
                    throw new JsonException("The properties of the feature have no 'featureType' member, so the DTO to read them with cannot be chosen.");
                }

                throw new JsonException("No GeoJSON properties DTO is declared for the featureType '" + unknown.FeatureType + "'. GeoJsonSchemas.Names lists the featureTypes of the library.");
            }

            return Properties;
        }

        /// <summary>
        /// Returns the properties as the DTO <typeparamref name="T"/>, after checking that the feature's <c>featureType</c>
        /// is the one of <typeparamref name="T"/>: a <c>SPECI_OBSERVATION</c> feature is not read as
        /// <see cref="MetarObservationProperties"/>.
        /// </summary>
        /// <typeparam name="T">The properties DTO of the featureType of this feature.</typeparam>
        /// <exception cref="InvalidOperationException"><typeparamref name="T"/> is not the properties DTO of a featureType (it is a metadata DTO).</exception>
        /// <exception cref="JsonException">The feature has another featureType (or one that the library does not know).</exception>
        public T GetProperties<T>() where T : class, IGeoJsonProperties
        {
            string expected = GeoJsonPropertyTypes.FeatureTypeOf(typeof(T))
                ?? throw new InvalidOperationException(typeof(T).FullName + " is not the properties DTO of a GeoJSON featureType.");

            IGeoJsonProperties properties = Properties;
            if (properties is T typed)
            {
                return typed;
            }

            string actual = properties is UnknownGeoJsonProperties unknown
                ? unknown.FeatureType ?? "(none)"
                : GeoJsonPropertyTypes.FeatureTypeOf(properties.GetType()) ?? properties.GetType().FullName;
            throw new JsonException("The feature has the featureType '" + actual + "', not '" + expected + "' (" + typeof(T).FullName + ").");
        }
    }
}
