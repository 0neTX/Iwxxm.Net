using System;
using System.Collections;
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
    /// The typed GeoJSON contract on the read side: polymorphic properties, constant discriminators, read-only lists,
    /// preserved unknown members and the null-as-NaN rule without options.
    /// </summary>
    public sealed class GeoJsonContractHardeningTests
    {
        private static readonly JsonSerializerOptions Plain = new JsonSerializerOptions();

        private static IEnumerable<string> GoldenGeoJsonFiles()
        {
            string golden = Path.Combine(RepositoryRoot(), "tests", "Iwxxm.Net.Tests", "Golden");
            return Directory.GetFiles(golden, "*.geojson", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal);
        }

        private static string RepositoryRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found.");
        }

        // ---- P1: typed properties without options --------------------------------------------------------------------

        [Fact]
        public void PlainDeserialize_GivesTheTypedPropertiesOfEveryFeatureOfEverySample()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int features = 0;
            foreach (string file in GoldenGeoJsonFiles())
            {
                string json = File.ReadAllText(file);
                GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
                using JsonDocument raw = JsonDocument.Parse(json);
                JsonElement[] rawFeatures = raw.RootElement.GetProperty("features").EnumerateArray().ToArray();
                Assert.Equal(rawFeatures.Length, document.Features.Count);

                for (int i = 0; i < rawFeatures.Length; i++)
                {
                    string featureType = rawFeatures[i].GetProperty("properties").GetProperty("featureType").GetString()!;
                    IGeoJsonProperties properties = document.Features[i].Properties;

                    Assert.IsType(GeoJsonPropertyTypes.For(featureType), properties);
                    Assert.Equal(GeoJsonFeatureTypes.Parse(featureType), document.Features[i].GetFeatureType());
                    seen.Add(featureType);
                    features++;
                }
            }

            Assert.True(features > 0);
            Assert.NotEmpty(seen);
        }

        [Fact]
        public void PlainDeserialize_OfEverySampleExport_GivesTheTypedPropertiesAndRoundTrips()
        {
            string samples = Path.Combine(RepositoryRoot(), "tests", "Iwxxm.Net.Tests", "Samples");
            int exported = 0;
            int features = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string file in Directory.GetFiles(samples, "*.xml", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
            {
                var result = IwxxmParser.ParseFileToGeoJson(file);
                if (!result.IsSuccess)
                {
                    continue;
                }

                exported++;
                string json = result.Value;
                GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
                using JsonDocument raw = JsonDocument.Parse(json);
                JsonElement[] rawFeatures = raw.RootElement.GetProperty("features").EnumerateArray().ToArray();
                Assert.Equal(rawFeatures.Length, document.Features.Count);
                for (int i = 0; i < rawFeatures.Length; i++)
                {
                    string featureType = rawFeatures[i].GetProperty("properties").GetProperty("featureType").GetString()!;
                    Assert.IsType(GeoJsonPropertyTypes.For(featureType), document.Features[i].Properties);
                    Assert.Equal(GeoJsonFeatureTypes.Parse(featureType), document.Features[i].GetFeatureType());
                    seen.Add(featureType);
                    features++;
                }

                Assert.Equal(json, JsonSerializer.Serialize(document, GeoJsonSerializerOptions.Create()));
            }

            Assert.True(exported >= 30, "exported " + exported);
            Assert.True(features > 0);
            Assert.True(seen.Count > 20, "feature types seen: " + seen.Count);
        }

        [Fact]
        public void PlainRoundTrip_OfEveryFeatureTypeBuiltInCode_KeepsTheDtoType()
        {
            foreach (KeyValuePair<string, Type> pair in GeoJsonPropertyTypes.All)
            {
                var feature = new GeoJsonFeatureDto { Properties = (IGeoJsonProperties)Activator.CreateInstance(pair.Value)! };

                GeoJsonFeatureDto back = JsonSerializer.Deserialize<GeoJsonFeatureDto>(JsonSerializer.Serialize(feature))!;

                Assert.IsType(pair.Value, back.Properties);
                Assert.Equal(GeoJsonFeatureTypes.Parse(pair.Key), back.GetFeatureType());
            }
        }

        [Fact]
        public void WriteReadWrite_OfEverySample_IsByteIdentical()
        {
            foreach (string file in GoldenGeoJsonFiles())
            {
                bool indented = file.EndsWith(".pretty.geojson", StringComparison.Ordinal);
                string json = File.ReadAllText(file).TrimEnd('\n', '\r');

                GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
                string again = JsonSerializer.Serialize(document, GeoJsonSerializerOptions.Create(indented));
                GeoJsonFeatureCollectionDto second = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(again)!;

                Assert.Equal(json, again);
                Assert.Equal(again, JsonSerializer.Serialize(second, GeoJsonSerializerOptions.Create(indented)));
            }
        }

        [Fact]
        public void Read_ResolvesThePropertiesWhateverTheOrderOfTheMembers()
        {
            string metar = JsonSerializer.Serialize(new MetarObservationProperties { AerodromeDesignator = "LEMD" });
            // featureType last inside the properties, and the properties before the geometry and the type of the feature.
            string reordered = "{\"featureType\":\"METAR_OBSERVATION\"," + metar.Substring(1);
            string withoutType = metar.Replace("\"featureType\":\"METAR_OBSERVATION\",", string.Empty);
            string last = withoutType.Substring(0, withoutType.Length - 1) + ",\"featureType\":\"METAR_OBSERVATION\"}";
            string json = "{\"properties\":" + last + ",\"geometry\":null,\"id\":\"f1\",\"type\":\"Feature\"}";
            Assert.NotEqual(reordered, last);

            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;

            Assert.Equal("LEMD", Assert.IsType<MetarObservationProperties>(feature.Properties).AerodromeDesignator);
            Assert.Equal("f1", feature.Id);
        }

        [Fact]
        public void SerializingTheInterface_WritesTheMembersOfTheRuntimeDto()
        {
            IGeoJsonProperties properties = new MetarObservationProperties { AerodromeDesignator = "LEMD" };

            string json = JsonSerializer.Serialize(properties);

            Assert.Contains("\"aerodromeDesignator\":\"LEMD\"", json);
            Assert.IsType<MetarObservationProperties>(JsonSerializer.Deserialize<IGeoJsonProperties>(json));
        }

        // ---- P5: unknown featureType --------------------------------------------------------------------------------

        [Fact]
        public void UnknownFeatureType_IsReadAsUnknownProperties_AndWrittenBackUnchanged()
        {
            const string json = "{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":\"FUTURE_THING\",\"n\":1.50,\"nested\":{\"a\":[1,2,{\"b\":null}]}}}";

            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;

            UnknownGeoJsonProperties unknown = Assert.IsType<UnknownGeoJsonProperties>(feature.Properties);
            Assert.Equal("FUTURE_THING", unknown.FeatureType);
            Assert.Equal(1.5, unknown.Raw.GetProperty("n").GetDouble());
            Assert.Equal(GeoJsonFeatureType.Unknown, feature.GetFeatureType());
            Assert.Throws<JsonException>(() => feature.GetProperties());
            Assert.Equal(json, JsonSerializer.Serialize(feature));
        }

        [Fact]
        public void UnknownFeatureType_InADocument_DoesNotStopTheOtherFeatures()
        {
            string known = JsonSerializer.Serialize(new GeoJsonFeatureDto { Properties = new MetarObservationProperties() });
            string json = "{\"type\":\"FeatureCollection\",\"metadata\":" + JsonSerializer.Serialize(new MetadataProperties())
                + ",\"features\":[" + known + ",{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":\"FUTURE_THING\"}}]}";

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;

            Assert.IsType<MetarObservationProperties>(document.Features[0].Properties);
            Assert.IsType<UnknownGeoJsonProperties>(document.Features[1].Properties);
        }

        // ---- P2: constants ------------------------------------------------------------------------------------------

        [Theory]
        [InlineData("{\"type\":\"Banana\",\"geometry\":null,\"properties\":{\"featureType\":\"FUTURE\"}}")]
        [InlineData("{\"type\":null,\"geometry\":null,\"properties\":{\"featureType\":\"FUTURE\"}}")]
        public void Read_AFeatureWithAnotherType_IsAJsonException(string json)
        {
            JsonException error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonFeatureDto>(json));

            Assert.Contains("'type' must be 'Feature'", error.Message);
        }

        [Fact]
        public void Read_ADocumentWithAnotherType_IsAJsonException()
        {
            string json = "{\"type\":\"Banana\",\"metadata\":" + JsonSerializer.Serialize(new MetadataProperties()) + ",\"features\":[]}";

            JsonException error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json));

            Assert.Contains("FeatureCollection", error.Message);
        }

        [Fact]
        public void Read_AGeometryWhoseTypeDoesNotMatchItsCoordinates_IsAJsonException()
        {
            const string point = "{\"type\":\"Point\",\"coordinates\":[[[0,0],[1,0],[1,1],[0,0]]]}";
            const string polygon = "{\"type\":\"Polygon\",\"coordinates\":[1,2]}";
            const string line = "{\"type\":\"LineString\",\"coordinates\":[[[0,0]]]}";

            foreach (string geometry in new[] { point, polygon, line })
            {
                string json = "{\"type\":\"Feature\",\"geometry\":" + geometry + ",\"properties\":{\"featureType\":\"FUTURE\"}}";

                JsonException error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonFeatureDto>(json));

                Assert.Contains("geometry of type", error.Message);
            }
        }

        [Fact]
        public void Read_AGeometryDtoWithAnotherType_IsAJsonException()
        {
            const string json = "{\"type\":\"Polygon\",\"coordinates\":[0,0]}";

            JsonException error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonPointGeometryDto>(json));

            Assert.Contains("'type' must be 'Point'", error.Message);
        }

        [Fact]
        public void Read_APropertiesDtoWithAnotherFeatureType_IsAJsonException()
        {
            string json = JsonSerializer.Serialize(new SpeciObservationProperties());

            JsonException error = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MetarObservationProperties>(json));

            Assert.Contains("'featureType' must be 'METAR_OBSERVATION'", error.Message);
        }

        [Fact]
        public void TheDiscriminators_AreConstantsWithoutAPublicSetter()
        {
            // UnknownGeoJsonProperties.FeatureType is the raw string of a featureType that has no DTO: it is not a constant.
            foreach (Type type in ContractDtoTypes().Where(t => t != typeof(UnknownGeoJsonProperties)))
            {
                foreach (string name in new[] { "Type", "FeatureType" })
                {
                    PropertyInfo? property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
                    if (property == null)
                    {
                        continue;
                    }

                    Assert.True(property.CanRead, type.Name + "." + name);
                    Assert.True(property.SetMethod == null || !property.SetMethod.IsPublic, type.Name + "." + name + " has a public setter");
                    Assert.NotNull(property.GetCustomAttribute<GeoJsonConstAttribute>());
                }
            }

            Assert.Equal("Feature", new GeoJsonFeatureDto().Type);
            Assert.Equal("FeatureCollection", new GeoJsonFeatureCollectionDto().Type);
            Assert.Equal("Polygon", new GeoJsonPolygonGeometryDto().Type);
            Assert.Equal("METAR_OBSERVATION", new MetarObservationProperties().FeatureType);
        }

        // ---- P3: read-only lists ------------------------------------------------------------------------------------

        [Fact]
        public void TheContract_ExposesNoArrayType()
        {
            foreach (Type type in ContractDtoTypes())
            {
                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                {
                    Assert.False(HasArray(property.PropertyType), type.Name + "." + property.Name + " is typed " + property.PropertyType);
                }
            }
        }

        [Fact]
        public void TheLists_AreReadOnly_AndDoNotShareTheArrayOfTheCaller()
        {
            var ring = new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 0), new GeoJsonPosition(1, 1), new GeoJsonPosition(0, 0) };
            var rings = new[] { ring };
            var polygon = new GeoJsonPolygonGeometryDto { Coordinates = rings };
            var center = new[] { 1.0, 2.0 };
            var properties = new SigmetEvolvingVolumeProperties { Center = center };
            var features = new List<GeoJsonFeatureDto> { new GeoJsonFeatureDto() };
            var document = new GeoJsonFeatureCollectionDto { Features = features, BoundingBox = new[] { 0.0, 1, 2, 3 } };

            ring[0] = new GeoJsonPosition(9, 9);
            rings[0] = Array.Empty<GeoJsonPosition>();
            center[0] = 99;
            features.Clear();

            Assert.Equal(new GeoJsonPosition(0, 0), polygon.Coordinates[0][0]);
            Assert.Equal(4, polygon.Coordinates[0].Count);
            Assert.Equal(1.0, properties.Center![0]);
            Assert.Single(document.Features);
            Assert.True(((IList)document.Features).IsReadOnly);
            Assert.True(((IList)polygon.Coordinates).IsReadOnly);
            Assert.True(((IList)polygon.Coordinates[0]).IsReadOnly);
            Assert.True(((IList)document.BoundingBox!).IsReadOnly);
            Assert.True(((IList)properties.Center).IsReadOnly);
        }

        [Fact]
        public void TheListsOfADocumentThatWasRead_AreReadOnly()
        {
            string json = File.ReadAllText(GoldenGeoJsonFiles().First(f => f.EndsWith("sigmet-A6-2-TC.compact.geojson", StringComparison.Ordinal)));

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;

            Assert.True(((IList)document.Features).IsReadOnly);
            foreach (GeoJsonFeatureDto feature in document.Features)
            {
                if (feature.Geometry is GeoJsonPolygonGeometryDto polygon)
                {
                    Assert.True(((IList)polygon.Coordinates).IsReadOnly);
                    Assert.True(((IList)polygon.Coordinates[0]).IsReadOnly);
                }
            }
        }

        [Fact]
        public void ANullList_IsAJsonException_OnRead()
        {
            string json = "{\"type\":\"FeatureCollection\",\"metadata\":" + JsonSerializer.Serialize(new MetadataProperties()) + ",\"features\":null}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json));
        }

        // ---- P4: members the DTO does not declare ----------------------------------------------------------------------

        [Fact]
        public void UnknownMembersOfAKnownDto_AreKept_AndWrittenBack()
        {
            string json = JsonSerializer.Serialize(new MetarObservationProperties { AerodromeDesignator = "LEMD" });
            string extended = json.Substring(0, json.Length - 1) + ",\"futureMember\":{\"a\":[1,2.50]},\"other\":\"x\"}";

            MetarObservationProperties read = JsonSerializer.Deserialize<MetarObservationProperties>(extended)!;

            Assert.Equal(2, read.AdditionalProperties.Count);
            Assert.Equal(2.5, read.AdditionalProperties["futureMember"].GetProperty("a")[1].GetDouble());
            Assert.Equal("x", read.AdditionalProperties["other"].GetString());
            Assert.Equal(extended, JsonSerializer.Serialize(read));
            Assert.Equal(extended, JsonSerializer.Serialize(JsonSerializer.Deserialize<GeoJsonFeatureDto>("{\"type\":\"Feature\",\"geometry\":null,\"properties\":" + extended + "}")!.Properties));
        }

        [Fact]
        public void WithoutUnknownMembers_AdditionalPropertiesIsEmpty_AndNothingIsWritten()
        {
            var properties = new MetarObservationProperties();

            Assert.Empty(properties.AdditionalProperties);
            Assert.DoesNotContain("AdditionalProperties", JsonSerializer.Serialize(properties));
            Assert.DoesNotContain("additionalProperties", JsonSerializer.Serialize(properties));
            Assert.Empty(JsonSerializer.Deserialize<MetarObservationProperties>(JsonSerializer.Serialize(properties))!.AdditionalProperties);
        }

        [Fact]
        public void AdditionalProperties_SetInCode_AreWritten_AndTheViewIsReadOnly()
        {
            using JsonDocument value = JsonDocument.Parse("[1,2]");
            var source = new Dictionary<string, JsonElement> { ["extra"] = value.RootElement.Clone() };
            var properties = new MetarObservationProperties { AdditionalProperties = source };
            source.Clear();

            Assert.EndsWith(",\"extra\":[1,2]}", JsonSerializer.Serialize(properties));
            Assert.False(properties.AdditionalProperties is Dictionary<string, JsonElement>);
        }

        [Fact]
        public void UnknownMembersOfTheMetadata_AreKept()
        {
            string json = JsonSerializer.Serialize(new MetadataProperties());
            string extended = json.Substring(0, json.Length - 1) + ",\"futureMember\":true}";

            MetadataProperties read = JsonSerializer.Deserialize<MetadataProperties>(extended)!;

            Assert.True(read.AdditionalProperties["futureMember"].GetBoolean());
            Assert.Equal(extended, JsonSerializer.Serialize(read));
        }

        // ---- P6: null as NaN without options -----------------------------------------------------------------------

        [Fact]
        public void PlainDeserialize_ReadsNullAsNaN_ForScalarsAndLists_AndKeepsNullableNull()
        {
            string full = JsonSerializer.Serialize(new SigmetEvolvingVolumeProperties { ReportId = "R1", Radius = 4.0 });
            Assert.Contains("\"radius\":4", full);
            string json = full.Replace("\"radius\":4", "\"radius\":null").Replace("\"featureType\":\"SIGMET_EVOLVING_VOLUME\",", "\"featureType\":\"SIGMET_EVOLVING_VOLUME\",\"center\":[null,2.5],");
            Assert.Contains("\"radius\":null", json);

            SigmetEvolvingVolumeProperties read = JsonSerializer.Deserialize<SigmetEvolvingVolumeProperties>(json)!;

            Assert.Equal("R1", read.ReportId);
            Assert.Null(read.Radius);
            Assert.True(double.IsNaN(read.Center![0]));
            Assert.Equal(2.5, read.Center[1]);
            Assert.DoesNotContain("radius", read.AdditionalProperties.Keys);

            var cloud = JsonSerializer.Deserialize<AshConcentrationCloudProperties>(
                JsonSerializer.Serialize(new AshConcentrationCloudProperties { AshDensityEqualsOrExceedsMgPerM3 = double.NaN }))!;
            Assert.True(double.IsNaN(cloud.AshDensityEqualsOrExceedsMgPerM3));
        }

        [Fact]
        public void PlainDeserialize_ReadsANullBoundingBoxElementAsNaN()
        {
            string json = "{\"type\":\"FeatureCollection\",\"bbox\":[null,1,2,3],\"metadata\":" + JsonSerializer.Serialize(new MetadataProperties()) + ",\"features\":[]}";

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;

            Assert.True(double.IsNaN(document.BoundingBox![0]));
            Assert.Equal(3, document.BoundingBox[3]);
        }

        [Fact]
        public void PlainSerialize_WritesNonFiniteAsNull_LikeTheOptions()
        {
            var properties = new SigmetEvolvingVolumeProperties { Center = new[] { double.NaN, 1.5 }, Radius = double.PositiveInfinity };

            string plain = JsonSerializer.Serialize(properties);

            Assert.Equal(JsonSerializer.Serialize(properties, GeoJsonSerializerOptions.Create()), plain);
            Assert.Contains("\"center\":[null,1.5]", plain);
            Assert.Contains("\"radius\":null", plain);
        }

        // ---- helpers -----------------------------------------------------------------------------------------------

        private static IEnumerable<Type> ContractDtoTypes() =>
            typeof(GeoJsonFeatureDto).Assembly.GetExportedTypes()
                .Where(t => t.Namespace == "Iwxxm.Net.Reports" && t.IsClass && (typeof(IGeoJsonProperties).IsAssignableFrom(t) || t.Name.EndsWith("Dto", StringComparison.Ordinal)));

        private static bool HasArray(Type type) =>
            type.IsArray || (type.IsGenericType && type.GetGenericArguments().Any(HasArray));

        // ---- Judgment Day fixes: AdditionalProperties assignment, UnknownGeoJsonProperties constructor ----------------

        [Fact]
        public void AdditionalProperties_RejectsADeclaredName_AtAssignment()
        {
            JsonElement one = JsonDocument.Parse("1").RootElement.Clone();
            foreach (string name in new[] { "featureType", "reportId" })
            {
                var members = new Dictionary<string, JsonElement> { [name] = one };
                ArgumentException e = Assert.Throws<ArgumentException>(() => new MetarObservationProperties { AdditionalProperties = members });
                Assert.Contains("'" + name + "'", e.Message);
            }

            var ok = new MetarObservationProperties { AdditionalProperties = new Dictionary<string, JsonElement> { ["futureMember"] = one } };
            Assert.Single(ok.AdditionalProperties);
        }

        [Fact]
        public void AdditionalProperties_RejectsAnUndefinedValue_AtAssignment()
        {
            var members = new Dictionary<string, JsonElement> { ["futureMember"] = default };
            ArgumentException e = Assert.Throws<ArgumentException>(() => new MetarObservationProperties { AdditionalProperties = members });
            Assert.Contains("'futureMember'", e.Message);
        }

        [Fact]
        public void AdditionalProperties_Getter_ReturnsTheSameReadOnlyView()
        {
            var properties = new MetarObservationProperties
            {
                AdditionalProperties = new Dictionary<string, JsonElement> { ["futureMember"] = JsonDocument.Parse("true").RootElement.Clone() },
            };

            Assert.Same(properties.AdditionalProperties, properties.AdditionalProperties);
            Assert.False(properties.AdditionalProperties is IDictionary<string, JsonElement> d && !d.IsReadOnly);
        }

        [Fact]
        public void Reading_ADeclaredName_BindsTheDeclaredMember_NotAdditionalProperties()
        {
            string json = JsonSerializer.Serialize(new MetarObservationProperties { ReportId = "R9" });
            MetarObservationProperties read = JsonSerializer.Deserialize<MetarObservationProperties>(json)!;
            Assert.Equal("R9", read.ReportId);
            Assert.Empty(read.AdditionalProperties);
        }

        [Fact]
        public void UnknownGeoJsonProperties_Constructor_RejectsAKnownFeatureType_AndANonObjectRaw()
        {
            JsonElement obj = JsonDocument.Parse("{}").RootElement.Clone();
            JsonElement array = JsonDocument.Parse("[]").RootElement.Clone();

            Assert.Throws<ArgumentException>(() => new UnknownGeoJsonProperties("METAR_OBSERVATION", obj));
            Assert.Throws<ArgumentException>(() => new UnknownGeoJsonProperties("FUTURE_TYPE", array));
            Assert.Throws<ArgumentException>(() => new UnknownGeoJsonProperties(null, default));

            Assert.Equal("FUTURE_TYPE", new UnknownGeoJsonProperties("FUTURE_TYPE", obj).FeatureType);
            Assert.Null(new UnknownGeoJsonProperties(null, obj).FeatureType);
        }

        [Fact]
        public void UnknownGeoJsonProperties_NonObjectProperties_StillRoundTrip()
        {
            const string json = "{\"type\":\"Feature\",\"geometry\":null,\"properties\":[1,2]}";
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;
            Assert.IsType<UnknownGeoJsonProperties>(feature.Properties);
            Assert.Contains("\"properties\":[1,2]", JsonSerializer.Serialize(feature));
        }
    }
}
