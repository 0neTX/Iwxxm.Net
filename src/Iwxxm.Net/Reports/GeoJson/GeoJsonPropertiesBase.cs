using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The base of every properties DTO (<see cref="MetarObservationProperties"/>, <see cref="MetadataProperties"/>, ...).
    /// It keeps the members of the JSON object that the DTO does not declare, such as a member added by a later 2.x release,
    /// so that reading a document and writing it again keeps them: they are written after the declared members.
    /// Unknown members of the <c>FeatureCollection</c> and <c>Feature</c> objects are not kept. Only this assembly can derive from it.
    /// </summary>
    public abstract class GeoJsonPropertiesBase : IGeoJsonProperties
    {
        private static readonly IReadOnlyDictionary<string, JsonElement> NoMembers =
            new ReadOnlyDictionary<string, JsonElement>(new Dictionary<string, JsonElement>());

        // Only the metadata of the declared members is read from these options; they never serialise a value.
        private static readonly JsonSerializerOptions NameOptions = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver() };

        private static readonly ConcurrentDictionary<Type, HashSet<string>> DeclaredNames = new ConcurrentDictionary<Type, HashSet<string>>();

        private Dictionary<string, JsonElement>? _additional;
        private IReadOnlyDictionary<string, JsonElement>? _view;

        private protected GeoJsonPropertiesBase()
        {
        }

        /// <summary>
        /// The members of the JSON object that this DTO does not declare, by name, with their raw values; empty when there
        /// are none. They are written back after the declared members, and nothing is written when the collection is empty.
        /// A name must not repeat a declared member of the DTO (the JSON would then hold it twice) and a value must not be the default
        /// <see cref="JsonElement"/>: assigning either throws an <see cref="ArgumentException"/>. Reading is tolerant: a JSON member with a
        /// declared name is bound to the declared member, never to this collection.
        /// </summary>
        [JsonIgnore]
        public IReadOnlyDictionary<string, JsonElement> AdditionalProperties
        {
            get
            {
                if (_additional == null || _additional.Count == 0)
                {
                    return NoMembers;
                }

                // The view wraps the live dictionary, so one wrapper serves every call; a racing second wrapper is equivalent.
                return _view ??= new ReadOnlyDictionary<string, JsonElement>(_additional);
            }
            init
            {
                if (value == null || value.Count == 0)
                {
                    _additional = null;
                    _view = null;
                    return;
                }

                HashSet<string> declared = DeclaredNames.GetOrAdd(GetType(), ReadDeclaredNames);
                var copy = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                foreach (KeyValuePair<string, JsonElement> pair in value)
                {
                    if (declared.Contains(pair.Key))
                    {
                        throw new ArgumentException("The additional member '" + pair.Key + "' repeats a member that " + GetType().FullName + " declares; set the declared member instead.", nameof(value));
                    }

                    if (pair.Value.ValueKind == JsonValueKind.Undefined)
                    {
                        throw new ArgumentException("The additional member '" + pair.Key + "' has no JSON value (the default JsonElement).", nameof(value));
                    }

                    copy.Add(pair.Key, pair.Value);
                }

                _additional = copy;
                _view = null;
            }
        }

        // The serializer fills and writes this member; it is not part of the contract and not a schema property.
        [JsonExtensionData, JsonInclude]
        private Dictionary<string, JsonElement> ExtensionData
        {
            get => _additional ??= new Dictionary<string, JsonElement>(System.StringComparer.Ordinal);
            set
            {
                _additional = value;
                _view = null;
            }
        }

        // The declared JSON names come from the serializer metadata (the same ones it writes), so no System.Reflection is needed.
        private static HashSet<string> ReadDeclaredNames(Type type)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonPropertyInfo property in NameOptions.GetTypeInfo(type).Properties)
            {
                if (!property.IsExtensionData)
                {
                    names.Add(property.Name);
                }
            }

            return names;
        }
    }
}
