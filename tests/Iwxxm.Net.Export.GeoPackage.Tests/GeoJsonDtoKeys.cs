using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The keys of the <c>properties</c> object of each feature type, derived by reflection from the public properties DTOs
    /// (<see cref="IGeoJsonProperties"/>): the serialized name of every member that is written (<see cref="JsonPropertyNameAttribute"/>,
    /// or the member name), without the members that are ignored or that the serializer keeps for the members a DTO does not declare.
    /// The DTO of a feature type is the class named <c>{GeoJsonFeatureType member}Properties</c>; its <c>FeatureType</c> must be the wire
    /// name of the member, so a renamed or missing DTO is a failure here and not a silent gap.
    /// </summary>
    internal static class GeoJsonDtoKeys
    {
        private static readonly Lazy<IReadOnlyDictionary<string, Type>> Dtos = new Lazy<IReadOnlyDictionary<string, Type>>(FindDtos);

        /// <summary>The DTO of each feature type, by the wire name of the feature type.</summary>
        internal static IReadOnlyDictionary<string, Type> DtoByFeatureType => Dtos.Value;

        private static IReadOnlyDictionary<string, Type> FindDtos()
        {
            Assembly assembly = typeof(IGeoJsonProperties).Assembly;
            var dtos = new Dictionary<string, Type>(StringComparer.Ordinal);
            foreach (GeoJsonFeatureType member in Enum.GetValues(typeof(GeoJsonFeatureType)).Cast<GeoJsonFeatureType>().Where(m => m != GeoJsonFeatureType.Unknown))
            {
                string name = GeoJsonFeatureTypes.ToName(member);
                Type dto = assembly.GetType("Iwxxm.Net.Reports." + member + "Properties", throwOnError: true)!;
                if (!typeof(IGeoJsonProperties).IsAssignableFrom(dto) || dto.IsAbstract)
                    throw new InvalidOperationException(dto.FullName + " is not a properties DTO.");

                // The FeatureType member is a constant of the DTO: a default instance tells which feature type the DTO is the contract of.
                var instance = (IGeoJsonProperties)Activator.CreateInstance(dto)!;
                string? declared = (string?)dto.GetProperty("FeatureType")!.GetValue(instance);
                if (!string.Equals(declared, name, StringComparison.Ordinal))
                    throw new InvalidOperationException(dto.FullName + " declares the feature type '" + declared + "', not '" + name + "'.");

                dtos.Add(name, dto);
            }

            return dtos;
        }

        /// <summary>The serialized names of the members that a DTO writes, with the order of the members left out.</summary>
        internal static HashSet<string> KeysOfDto(Type dto)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (PropertyInfo property in dto.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.GetCustomAttribute<JsonIgnoreAttribute>() is JsonIgnoreAttribute ignore && ignore.Condition == JsonIgnoreCondition.Always)
                    continue;
                if (property.GetIndexParameters().Length > 0 || property.GetMethod == null)
                    continue;

                keys.Add(property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name);
            }

            return keys;
        }

        /// <summary>
        /// The keys of the <c>properties</c> of a feature type, besides the ones of the report header and the validity that the views carry in
        /// fixed columns (<see cref="GeoPackageViewDefinition.FixedKeys"/>).
        /// </summary>
        internal static HashSet<string> KeysOf(string featureType)
        {
            HashSet<string> keys = KeysOfDto(DtoByFeatureType[featureType]);
            keys.ExceptWith(GeoPackageViewDefinition.FixedKeys.Keys);
            return keys;
        }
    }
}
