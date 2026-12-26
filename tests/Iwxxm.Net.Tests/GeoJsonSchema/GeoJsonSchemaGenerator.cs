using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// Generates the JSON Schema (draft 2020-12) of each GeoJSON properties type from the public DTOs of
    /// <c>Iwxxm.Net.Reports</c>, with <see cref="JsonSchemaExporter"/>. The DTOs are the single source of truth; the
    /// transform below only adds what the exporter does not express: the <c>$id</c>, the fixed <c>featureType</c>, the
    /// closed object, and the null rules (a non-finite number is written as <c>null</c>; an optional value that is
    /// omitted when null is not nullable). The output is deterministic.
    /// </summary>
    internal static class GeoJsonSchemaGenerator
    {
        public const string Dialect = "https://json-schema.org/draft/2020-12/schema";

        public const string SchemaVersion = "1";

        /// <summary>The file name of the schema of the root <c>metadata</c> object.</summary>
        public const string MetadataFileName = "metadata.schema.json";

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
        };

        private static readonly JsonSchemaExporterOptions ExporterOptions = new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = Transform,
        };

        /// <summary>The file name of a schema, for example <c>METAR_OBSERVATION.schema.json</c> or <c>metadata.schema.json</c>.</summary>
        public static string FileNameOf(string schemaName) => schemaName + ".schema.json";

        /// <summary>The properties types, keyed by schema name (a <c>featureType</c>, or <c>metadata</c>).</summary>
        public static IReadOnlyDictionary<string, Type> SchemaTypes() =>
            typeof(GeoJsonSchemaAttribute).Assembly.GetTypes()
                .Select(t => (Type: t, Attribute: t.GetCustomAttribute<GeoJsonSchemaAttribute>()))
                .Where(x => x.Attribute != null)
                .ToDictionary(x => x.Attribute!.Name, x => x.Type, StringComparer.Ordinal);

        /// <summary>Every schema of the contract: file name to text (LF line endings, final newline).</summary>
        public static IReadOnlyDictionary<string, string> GenerateAll()
        {
            var result = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, Type> entry in SchemaTypes())
            {
                result[FileNameOf(entry.Key)] = Generate(entry.Value);
            }

            return result;
        }

        /// <summary>The schema of one properties type, as text.</summary>
        public static string Generate(Type propertiesType)
        {
            JsonNode exported = JsonSchemaExporter.GetJsonSchemaAsNode(Options, propertiesType, ExporterOptions);
            var schema = new JsonObject { ["$schema"] = Dialect };
            foreach (KeyValuePair<string, JsonNode?> property in (JsonObject)exported)
            {
                schema[property.Key] = property.Value?.DeepClone();
            }

            return schema.ToJsonString(Options).Replace("\r\n", "\n") + "\n";
        }

        private static JsonNode Transform(JsonSchemaExporterContext context, JsonNode node)
        {
            Type type = context.TypeInfo.Type;

            // An instant has a converter of its own (GeoJsonInstantConverter), so the exporter gives it no schema node:
            // it is written as the same string with the date-time format as before.
            if (node is JsonValue && (type == typeof(DateTimeOffset) || Nullable.GetUnderlyingType(type) == typeof(DateTimeOffset)))
            {
                return new JsonObject { ["type"] = "string", ["format"] = "date-time" };
            }

            // A double and a list of doubles have converters of their own (the non-finite rule), so the exporter gives them
            // no schema node either: they are the number and the array of numbers that they were before the converters.
            if (node is JsonValue && IsDouble(type))
            {
                node = new JsonObject { ["type"] = "number" };
            }
            else if (node is JsonValue && type == typeof(IReadOnlyList<double>))
            {
                node = new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["type"] = new JsonArray("number", "null") } };
            }

            if (node is not JsonObject schema)
            {
                return node;
            }

            if (context.PropertyInfo == null)
            {
                GeoJsonSchemaAttribute? named = type.GetCustomAttribute<GeoJsonSchemaAttribute>();
                if (named != null)
                {
                    schema["$id"] = $"urn:iwxxm.net:geojson-properties:{SchemaVersion}:{named.Name}";
                }
            }
            else
            {
                GeoJsonConstAttribute? fixedValue = context.PropertyInfo.AttributeProvider?
                    .GetCustomAttributes(typeof(GeoJsonConstAttribute), false)
                    .OfType<GeoJsonConstAttribute>()
                    .FirstOrDefault();
                if (fixedValue != null)
                {
                    schema["const"] = fixedValue.Value;
                }
            }

            if (IsDouble(type))
            {
                AllowNull(schema);
            }
            else if (context.PropertyInfo != null && IsOmittedWhenNull(context.PropertyInfo))
            {
                DisallowNull(schema);
            }

            if (schema["type"] is JsonValue typeValue && typeValue.GetValue<string>() == "object")
            {
                schema["additionalProperties"] = false;
            }

            return node;
        }

        private static bool IsDouble(Type type) => type == typeof(double) || type == typeof(double?);

        private static bool IsOmittedWhenNull(JsonPropertyInfo property) =>
            (property.AttributeProvider?.GetCustomAttributes(typeof(JsonIgnoreAttribute), false) ?? Array.Empty<object>())
            .OfType<JsonIgnoreAttribute>()
            .Any(a => a.Condition == JsonIgnoreCondition.WhenWritingNull);

        private static void AllowNull(JsonObject schema)
        {
            List<string> types = TypesOf(schema);
            if (types.Count > 0 && !types.Contains("null"))
            {
                types.Add("null");
                SetTypes(schema, types);
            }
        }

        private static void DisallowNull(JsonObject schema)
        {
            List<string> types = TypesOf(schema);
            if (types.Remove("null"))
            {
                SetTypes(schema, types);
            }
        }

        private static List<string> TypesOf(JsonObject schema)
        {
            JsonNode? type = schema["type"];
            if (type is JsonArray array)
            {
                return array.Select(n => n!.GetValue<string>()).ToList();
            }

            return type is JsonValue ? new List<string> { type.GetValue<string>() } : new List<string>();
        }

        private static void SetTypes(JsonObject schema, List<string> types)
        {
            schema["type"] = types.Count == 1 ? (JsonNode)types[0] : new JsonArray(types.Select(t => (JsonNode)t).ToArray());
        }
    }
}
