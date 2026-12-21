using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Iwxxm.Net.Tests.GeoJsonSchema
{
    /// <summary>
    /// Validates a JSON value against the subset of JSON Schema (draft 2020-12) that
    /// <see cref="GeoJsonSchemaGenerator"/> emits: <c>type</c>, <c>const</c>, <c>format: date-time</c>,
    /// <c>required</c>, <c>properties</c>, <c>additionalProperties: false</c> and <c>items</c>. Any other keyword is an error,
    /// so a schema that uses more than this subset cannot pass silently.
    /// </summary>
    internal static class GeoJsonSchemaValidator
    {
        private static readonly HashSet<string> SupportedKeywords = new HashSet<string>(StringComparer.Ordinal)
        {
            "$schema", "$id", "title", "type", "const", "format", "required", "properties", "additionalProperties", "items"
        };

        /// <summary>Returns the list of violations; an empty list means the value conforms.</summary>
        public static IReadOnlyList<string> Validate(JsonElement value, JsonNode schema)
        {
            var errors = new List<string>();
            Check(value, schema, "$", errors);
            return errors;
        }

        private static void Check(JsonElement value, JsonNode? schemaNode, string path, List<string> errors)
        {
            if (schemaNode is not JsonObject schema)
            {
                errors.Add($"{path}: schema node is not an object");
                return;
            }

            foreach (string keyword in schema.Select(p => p.Key))
            {
                if (!SupportedKeywords.Contains(keyword))
                {
                    errors.Add($"{path}: unsupported schema keyword '{keyword}'");
                    return;
                }
            }

            if (schema["const"] is JsonNode constant && (value.ValueKind != JsonValueKind.String || value.GetString() != constant.GetValue<string>()))
            {
                errors.Add($"{path}: expected the constant '{constant}'");
            }

            List<string> types = TypesOf(schema);
            if (types.Count > 0 && !types.Any(t => IsOfType(value, t)))
            {
                errors.Add($"{path}: expected {string.Join(" or ", types)}, found {value.ValueKind}");
                return;
            }

            string? type = types.FirstOrDefault(t => t != "null" && IsOfType(value, t));

            if (type == "string" && schema["format"]?.GetValue<string>() == "date-time")
            {
                if (!DateTimeOffset.TryParse(value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    errors.Add($"{path}: '{value.GetString()}' is not a date-time");
                }
            }

            if (type == "object")
            {
                CheckObject(value, schema, path, errors);
            }

            if (type == "array" && schema["items"] is JsonNode items)
            {
                int index = 0;
                foreach (JsonElement element in value.EnumerateArray())
                {
                    Check(element, items, $"{path}[{index}]", errors);
                    index++;
                }
            }
        }

        private static void CheckObject(JsonElement value, JsonObject schema, string path, List<string> errors)
        {
            var properties = schema["properties"] as JsonObject ?? new JsonObject();
            foreach (string name in (schema["required"] as JsonArray ?? new JsonArray()).Select(n => n!.GetValue<string>()))
            {
                if (!value.TryGetProperty(name, out _))
                {
                    errors.Add($"{path}: missing required property '{name}'");
                }
            }

            foreach (JsonProperty property in value.EnumerateObject())
            {
                if (!properties.TryGetPropertyValue(property.Name, out JsonNode? propertySchema))
                {
                    if (schema["additionalProperties"]?.GetValue<bool>() == false)
                    {
                        errors.Add($"{path}: property '{property.Name}' is not declared");
                    }

                    continue;
                }

                Check(property.Value, propertySchema, $"{path}.{property.Name}", errors);
            }
        }

        private static List<string> TypesOf(JsonObject schema)
        {
            JsonNode? node = schema["type"];
            if (node is JsonArray array)
            {
                return array.Select(n => n!.GetValue<string>()).ToList();
            }

            return node == null ? new List<string>() : new List<string> { node.GetValue<string>() };
        }

        private static bool IsOfType(JsonElement value, string type) => type switch
        {
            "null" => value.ValueKind == JsonValueKind.Null,
            "object" => value.ValueKind == JsonValueKind.Object,
            "array" => value.ValueKind == JsonValueKind.Array,
            "string" => value.ValueKind == JsonValueKind.String,
            "boolean" => value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False,
            "number" => value.ValueKind == JsonValueKind.Number,
            "integer" => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
            _ => false
        };
    }
}
