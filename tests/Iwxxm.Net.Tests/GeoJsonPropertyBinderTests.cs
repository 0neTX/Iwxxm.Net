using System;
using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The binder that maps the builders' property entries to a properties DTO (the DTO is the contract).</summary>
    public sealed class GeoJsonPropertyBinderTests
    {
        private static List<(string Key, object? Value)> CompleteMetarEntries() => new List<(string Key, object? Value)>
        {
            ("featureType", "METAR_OBSERVATION"),
            ("reportId", "uuid.1"),
            ("reportType", "Metar"),
            ("issueTimeUtc", "2012-08-22T16:30:00.0000000+00:00"),
            ("aerodromeDesignator", "YUDO"),
            ("observationTimeUtc", "2012-08-22T16:30:00.0000000+00:00"),
            ("isAutomatedStation", false),
            ("isNilObservation", false),
            ("cloudAndVisibilityOk", false),
        };

        [Fact]
        public void Bind_WithEveryRequiredKey_SetsThem()
        {
            var metar = GeoJsonPropertyBinder.Bind<MetarObservationProperties>(CompleteMetarEntries());

            Assert.Equal("YUDO", metar.AerodromeDesignator);
            Assert.Equal("uuid.1", metar.ReportId);
        }

        [Fact]
        public void Bind_WithoutARequiredKey_IsAnError()
        {
            // Without the key the DTO would keep its default (""), and the GeoJSON would carry a false value without any error.
            List<(string Key, object? Value)> entries = CompleteMetarEntries();
            entries.RemoveAll(e => e.Key == "aerodromeDesignator");

            InvalidOperationException error = Assert.Throws<InvalidOperationException>(
                () => GeoJsonPropertyBinder.Bind<MetarObservationProperties>(entries));

            Assert.Contains("aerodromeDesignator", error.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void Bind_WithARequiredKeyWhoseValueIsNull_IsAnError()
        {
            List<(string Key, object? Value)> entries = CompleteMetarEntries();
            entries.RemoveAll(e => e.Key == "reportId");
            entries.Add(("reportId", null));

            Assert.Throws<InvalidOperationException>(() => GeoJsonPropertyBinder.Bind<MetarObservationProperties>(entries));
        }

        [Fact]
        public void Bind_ToATypeThatIsNotAPropertiesDto_IsAnError()
        {
            Assert.Throws<ArgumentException>(() => GeoJsonPropertyBinder.Bind(typeof(System.Text.StringBuilder), CompleteMetarEntries()));
        }

        [Fact]
        public void Bind_AnInstantWithoutAnOffset_IsAnError()
        {
            // Without an offset the text would be read in the local time zone of the machine.
            List<(string Key, object? Value)> entries = CompleteMetarEntries();
            entries.RemoveAll(e => e.Key == "issueTimeUtc");
            entries.Add(("issueTimeUtc", "2012-08-22T16:30:00"));

            InvalidOperationException error = Assert.Throws<InvalidOperationException>(
                () => GeoJsonPropertyBinder.Bind<MetarObservationProperties>(entries));

            Assert.Contains("issueTimeUtc", error.Message, StringComparison.Ordinal);
        }
    }
}
