using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Serialization
{
    /// <summary>
    /// Binds the property entries that the builders produce (<c>key</c>, <c>value</c>) to the properties DTO of a
    /// <c>featureType</c>. A key without a DTO property is an error: the DTO is the contract, the builders must follow it.
    /// Entries with a <c>null</c> value are not bound, so the DTO property stays <c>null</c> and is not written.
    /// </summary>
    internal static class GeoJsonPropertyBinder
    {
        private static readonly ConcurrentDictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> Members =
            new ConcurrentDictionary<Type, IReadOnlyDictionary<string, PropertyInfo>>();

        private static readonly ConcurrentDictionary<Type, string[]> Required = new ConcurrentDictionary<Type, string[]>();

        /// <summary>Creates an instance of <paramref name="type"/> and sets the properties named by the entries.</summary>
        public static object Bind(Type type, IReadOnlyList<(string Key, object? Value)> entries)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            if (!typeof(IGeoJsonProperties).IsAssignableFrom(type))
            {
                throw new ArgumentException(type.FullName + " is not a GeoJSON properties DTO (IGeoJsonProperties).", nameof(type));
            }

            object instance = Activator.CreateInstance(type)!;
            IReadOnlyDictionary<string, PropertyInfo> members = MembersOf(type);
            var bound = new HashSet<string>(StringComparer.Ordinal);
            foreach ((string key, object? value) in entries)
            {
                if (value == null)
                {
                    continue;
                }

                if (!members.TryGetValue(key, out PropertyInfo? property))
                {
                    throw new InvalidOperationException($"'{key}' is not a property of {type.Name}: the GeoJSON contract does not declare it.");
                }

                object converted = Convert(value, property.PropertyType, key);
                if (property.GetSetMethod() == null)
                {
                    // A constant member (type, featureType) has no setter: the entry must agree with the DTO.
                    if (!Equals(property.GetValue(instance), converted))
                    {
                        throw new InvalidOperationException($"'{key}' of {type.Name} is the constant '{property.GetValue(instance)}', not '{converted}'.");
                    }
                }
                else
                {
                    property.SetValue(instance, converted);
                }

                bound.Add(key);
            }

            // A required member keeps its default value when no builder sets it, so the absence is an error here.
            foreach (string required in RequiredKeysOf(type))
            {
                if (!bound.Contains(required))
                {
                    throw new InvalidOperationException($"'{required}' is required by {type.Name}, but the GeoJSON feature does not carry it.");
                }
            }

            return instance;
        }

        /// <summary>Binds the entries to <typeparamref name="T"/>.</summary>
        public static T Bind<T>(IReadOnlyList<(string Key, object? Value)> entries) where T : class, IGeoJsonProperties => (T)Bind(typeof(T), entries);

        private static IReadOnlyDictionary<string, PropertyInfo> MembersOf(Type type) => Members.GetOrAdd(type, t =>
            t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => (Property: p, Attribute: p.GetCustomAttribute<JsonPropertyNameAttribute>()))
                .Where(x => x.Attribute != null)
                .ToDictionary(x => x.Attribute!.Name, x => x.Property, StringComparer.Ordinal));

        private static string[] RequiredKeysOf(Type type) => Required.GetOrAdd(type, t =>
            t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<JsonRequiredAttribute>() != null)
                .Select(p => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name)
                .Where(name => name != null)
                .Select(name => name!)
                .ToArray());

        /// <summary>
        /// Parses an instant that carries its own offset (<c>Z</c> or <c>±hh:mm</c>). A text without an offset would be
        /// read in the local time zone of the machine, so the same document could bind to different instants.
        /// </summary>
        private static DateTimeOffset ParseInstant(string key, string instant)
        {
            try
            {
                return GeoJsonInstantConverter.Parse(instant);
            }
            catch (System.Text.Json.JsonException error)
            {
                throw new InvalidOperationException($"'{key}' is not a GeoJSON instant with an offset: {error.Message}", error);
            }
        }

        private static object Convert(object value, Type target, string key)
        {
            Type underlying = Nullable.GetUnderlyingType(target) ?? target;

            if (underlying == typeof(string) && value is string text) return text;
            if (underlying == typeof(bool) && value is bool flag) return flag;
            if (underlying == typeof(int) && value is int number) return number;
            if (underlying == typeof(double))
            {
                if (value is double real) return real;
                if (value is int integer) return (double)integer;
            }

            if (underlying == typeof(DateTimeOffset) && value is string instant)
            {
                return ParseInstant(key, instant);
            }

            if (underlying == typeof(IReadOnlyList<double>) && value is IEnumerable<double> reals) return reals.ToArray();
            if (underlying == typeof(IReadOnlyList<string>) && value is IEnumerable<string?> texts) return texts.ToArray();
            if (underlying == typeof(IReadOnlyList<SigwxReportMetadata>) && value is IEnumerable<SigwxReportMetadata> reports) return reports.ToArray();

            if (target.IsInstanceOfType(value)) return value;

            throw new InvalidOperationException($"'{key}' holds a {value.GetType().Name}, which the GeoJSON contract does not accept as {target.Name}.");
        }
    }
}
