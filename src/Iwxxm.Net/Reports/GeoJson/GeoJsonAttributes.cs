using System;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Names the JSON Schema of a GeoJSON properties type. The name becomes the last segment of the schema's
    /// <c>$id</c>: <c>urn:iwxxm.net:geojson-properties:1:{name}</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    internal sealed class GeoJsonSchemaAttribute : Attribute
    {
        /// <summary>Initializes the attribute with the schema name: a <c>featureType</c>, or <c>metadata</c>.</summary>
        /// <param name="name">The schema name.</param>
        public GeoJsonSchemaAttribute(string name)
        {
            Name = name;
        }

        /// <summary>The schema name: a <c>featureType</c>, or <c>metadata</c>.</summary>
        public string Name { get; }
    }

    /// <summary>Fixes the value of a GeoJSON property in its JSON Schema (<c>const</c>).</summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    internal sealed class GeoJsonConstAttribute : Attribute
    {
        /// <summary>Initializes the attribute with the fixed value.</summary>
        /// <param name="value">The value the property always has.</param>
        public GeoJsonConstAttribute(string value)
        {
            Value = value;
        }

        /// <summary>The value the property always has.</summary>
        public string Value { get; }
    }
}
