using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// A <c>[JsonRequired]</c> member keeps its default value (<c>""</c>, <c>default</c>) when a builder forgets to set it, and the
    /// serializer then writes that default without any error. This guard replaces the required-key check of the old binder: across
    /// the sample exports, every required member of every feature DTO must carry a real (non-default) value at least once.
    /// </summary>
    public sealed class GeoJsonRequiredMembersTests
    {
        // A required bool or number is meaningful when it is false or zero, so only the members that can be told from their
        // default (text, instants, lists, objects) are checked.
        private static bool IsCheckable(Type type) => !(type == typeof(bool) || type == typeof(int) || type == typeof(double) || type == typeof(long));

        private static bool IsDefault(object? value) => value switch
        {
            null => true,
            string text => text.Length == 0,
            DateTimeOffset instant => instant == default,
            System.Collections.ICollection collection => collection.Count == 0,
            _ => false,
        };

        [Fact]
        public void EveryRequiredMemberOfEveryFeatureDto_IsSetInAtLeastOneSampleExport()
        {
            var seen = new Dictionary<PropertyInfo, bool>();
            foreach (string file in Directory.GetFiles(SamplesRoot(), "*.xml", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
            {
                var result = IwxxmParser.ParseFileToGeoJson(file);
                if (!result.IsSuccess)
                {
                    continue;
                }

                GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(result.Value)!;
                foreach (GeoJsonFeatureDto feature in document.Features)
                {
                    Record(feature.Properties, seen);
                }
            }

            Assert.True(seen.Count > 100, "required members seen: " + seen.Count);
            string[] unset = seen.Where(p => !p.Value).Select(p => p.Key.DeclaringType!.Name + "." + p.Key.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
            Assert.True(unset.Length == 0, "Required members that no sample export sets: " + string.Join(", ", unset));
        }

        [Fact]
        public void EveryFeatureDtoWithRequiredMembers_IsExercisedBySomeSampleExport()
        {
            var exercised = new HashSet<Type>();
            foreach (string file in Directory.GetFiles(SamplesRoot(), "*.xml", SearchOption.AllDirectories))
            {
                var result = IwxxmParser.ParseFileToGeoJson(file);
                if (result.IsSuccess)
                {
                    foreach (GeoJsonFeatureDto feature in JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(result.Value)!.Features)
                    {
                        exercised.Add(feature.Properties.GetType());
                    }
                }
            }

            // No sample has an observed advisory with an empty ash-conditions block (the case this DTO is built for); its forecast sibling is covered.
            string[] missing = GeoJsonPropertyTypes.All.Values.Where(t => !exercised.Contains(t) && t != typeof(ObservedAshConditionsProperties)).Select(t => t.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
            Assert.True(missing.Length == 0, "Feature DTOs that no sample export produces: " + string.Join(", ", missing));
        }

        private static void Record(IGeoJsonProperties properties, Dictionary<PropertyInfo, bool> seen)
        {
            foreach (PropertyInfo property in properties.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.GetCustomAttribute<JsonRequiredAttribute>() == null || !IsCheckable(property.PropertyType))
                {
                    continue;
                }

                bool set = !IsDefault(property.GetValue(properties));
                seen[property] = seen.TryGetValue(property, out bool before) && before || set;
            }
        }

        private static string SamplesRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return Path.Combine(directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found."), "tests", "Iwxxm.Net.Tests", "Samples");
        }
    }
}
