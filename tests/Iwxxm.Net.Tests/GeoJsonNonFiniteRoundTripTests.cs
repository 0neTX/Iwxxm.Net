using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>A non-finite double is written as null; the same options read that null back as NaN.</summary>
    public sealed class GeoJsonNonFiniteRoundTripTests
    {
        [Fact]
        public void NonFiniteScalar_RoundTripsAsNaN()
        {
            var options = GeoJsonSerializerOptions.Create();
            var original = new AshConcentrationCloudProperties { AshDensityEqualsOrExceedsMgPerM3 = double.PositiveInfinity };

            string json = JsonSerializer.Serialize(original, options);
            Assert.Contains("\"ashDensityEqualsOrExceedsMgPerM3\":null", json);

            var back = JsonSerializer.Deserialize<AshConcentrationCloudProperties>(json, options)!;
            Assert.True(double.IsNaN(back.AshDensityEqualsOrExceedsMgPerM3));
        }

        [Fact]
        public void NonFiniteArrayElements_RoundTripAsNaN()
        {
            var options = GeoJsonSerializerOptions.Create();
            var original = new SigmetEvolvingVolumeProperties { Center = new[] { double.NaN, double.NegativeInfinity, 1.5 } };

            string json = JsonSerializer.Serialize(original, options);
            Assert.Contains("\"center\":[null,null,1.5]", json);

            var back = JsonSerializer.Deserialize<SigmetEvolvingVolumeProperties>(json, options)!;
            Assert.Equal(3, back.Center!.Length);
            Assert.True(double.IsNaN(back.Center[0]));
            Assert.True(double.IsNaN(back.Center[1]));
            Assert.Equal(1.5, back.Center[2]);
        }

        [Fact]
        public void NonFiniteBoundingBox_RoundTripsAsNaN()
        {
            var options = GeoJsonSerializerOptions.Create();
            var original = new GeoJsonFeatureCollectionDto { BoundingBox = new[] { double.NaN, 1, 2, 3 } };

            string json = JsonSerializer.Serialize(original, options);
            var back = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json, options)!;
            Assert.True(double.IsNaN(back.BoundingBox![0]));
            Assert.Equal(3, back.BoundingBox[3]);
        }

        [Fact]
        public void NonFiniteNullableDouble_ReadsBackAsNull()
        {
            var options = GeoJsonSerializerOptions.Create();
            var original = new SigmetEvolvingVolumeProperties { Radius = double.NaN };

            string json = JsonSerializer.Serialize(original, options);
            Assert.Contains("\"radius\":null", json);

            var back = JsonSerializer.Deserialize<SigmetEvolvingVolumeProperties>(json, options)!;
            Assert.Null(back.Radius);
        }
    }
}
