using System.IO;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The indented GeoJSON uses LF on every platform, not the line ending of the machine.</summary>
    public sealed class GeoJsonNewLineTests
    {
        [Fact]
        public void SerializerOptions_UseLineFeedForIndentedOutput()
        {
            Assert.Equal("\n", GeoJsonSerializerOptions.Create(indented: true).NewLine);
            Assert.Equal("\n", GeoJsonSerializerOptions.Create(indented: false).NewLine);
        }

        [Fact]
        public void PrettyExport_ContainsNoCarriageReturn()
        {
            var result = IwxxmParser.ParseFile("Samples/wmo-examples/metar-A3-1.xml");
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));

            var geoJson = IwxxmGeoJsonExporter.ToGeoJson(result.Value, GeoJsonExportOptions.Pretty);
            Assert.True(geoJson.IsSuccess, string.Join(" | ", geoJson.Errors));

            Assert.DoesNotContain('\r', geoJson.Value);
            Assert.Contains("\n  \"type\": \"FeatureCollection\"", geoJson.Value);
        }
    }
}
