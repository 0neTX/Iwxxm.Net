using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The base of every properties DTO (<see cref="MetarObservationProperties"/>, <see cref="MetadataProperties"/>, ...).
    /// It keeps the members of the JSON object that the DTO does not declare, such as a member added by a later 2.x release,
    /// so that reading a document and writing it again loses nothing. Only this assembly can derive from it.
    /// </summary>
    public abstract class GeoJsonPropertiesBase : IGeoJsonProperties
    {
        private static readonly IReadOnlyDictionary<string, JsonElement> NoMembers =
            new ReadOnlyDictionary<string, JsonElement>(new Dictionary<string, JsonElement>());

        private Dictionary<string, JsonElement>? _additional;

        private protected GeoJsonPropertiesBase()
        {
        }

        /// <summary>
        /// The members of the JSON object that this DTO does not declare, by name, with their raw values; empty when there
        /// are none. They are written back after the declared members, and nothing is written when the collection is empty.
        /// A name must not repeat a declared member: the JSON would then hold it twice.
        /// </summary>
        [JsonIgnore]
        public IReadOnlyDictionary<string, JsonElement> AdditionalProperties
        {
            get => _additional == null || _additional.Count == 0 ? NoMembers : new ReadOnlyDictionary<string, JsonElement>(_additional);
            init => _additional = value == null || value.Count == 0
                ? null
                : value.ToDictionary(pair => pair.Key, pair => pair.Value, System.StringComparer.Ordinal);
        }

        // The serializer fills and writes this member; it is not part of the contract and not a schema property.
        [JsonExtensionData, JsonInclude]
        private Dictionary<string, JsonElement> ExtensionData
        {
            get => _additional ??= new Dictionary<string, JsonElement>(System.StringComparer.Ordinal);
            set => _additional = value;
        }
    }
}
