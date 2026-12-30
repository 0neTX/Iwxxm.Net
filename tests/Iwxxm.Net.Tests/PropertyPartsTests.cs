using System;
using Iwxxm.Net.Infrastructure.GeoJson;
using Iwxxm.Net.Infrastructure.GeoJson.Features;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The typed parts (report header, measures, vertical limits, geometry-derived values) the builders copy into the DTOs.</summary>
    public sealed class PropertyPartsTests
    {
        private const string Vona = "Samples/wmo-examples/vona-A7-1.xml";

        private static VerticalLimit Limit(double amount, VerticalUnit unit, VerticalReference? reference)
        {
            var result = VerticalLimit.Create(amount, unit, reference);
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        [Fact]
        public void VerticalLimit_Absent_IsAllNull()
        {
            VerticalLimitParts parts = VerticalLimitParts.Of(null);
            Assert.Null(parts.Value);
            Assert.Null(parts.Uom);
            Assert.Null(parts.NilReason);
        }

        [Fact]
        public void VerticalLimit_NilWithoutReason_IsTheTextNil()
        {
            VerticalLimit nil = VerticalLimit.Nil(null);
            Assert.Equal("nil", VerticalLimitParts.Of(nil).NilReason);
        }

        [Fact]
        public void VerticalLimit_NilWithReason_IsTheReasonText()
        {
            VerticalLimit nil = VerticalLimit.Nil(new CodeListValue<NilReason>(NilReason.Inapplicable, "inapplicable"));
            Assert.NotEqual("nil", VerticalLimitParts.Of(nil).NilReason);
        }

        [Fact]
        public void VerticalLimit_SpecialValue_IsTheCode()
        {
            VerticalLimit ground = VerticalLimit.FromSpecialValue(VerticalSpecialValue.Ground, VerticalReference.Sfc);
            Assert.Equal("GND", VerticalLimitParts.Of(ground).SpecialValue);
            Assert.Equal("UNL", VerticalLimitParts.Of(VerticalLimit.FromSpecialValue(VerticalSpecialValue.Unlimited, null)).SpecialValue);
        }

        [Fact]
        public void VerticalLimit_StandardFlightLevel_HasTheDerivedFlightLevel()
        {
            VerticalLimit level = Limit(250, VerticalUnit.FlightLevel, VerticalReference.Std);
            VerticalLimitParts parts = VerticalLimitParts.Of(level);
            Assert.Equal("FL250", parts.FlightLevel);
            Assert.Equal("STD", parts.Reference);
            Assert.Equal(250.0, parts.Value);
        }

        [Fact]
        public void VerticalLimit_MeanSeaLevelAndUnreferenced_HaveNoFlightLevel()
        {
            VerticalLimit msl = Limit(4000, VerticalUnit.Feet, VerticalReference.Msl);
            Assert.Null(VerticalLimitParts.Of(msl).FlightLevel);
            Assert.Null(VerticalLimitParts.Of(Limit(300, VerticalUnit.Meters, null)).Reference);
        }

        [Fact]
        public void Speed_CarriesTheValueAndTheUnit_PresentAndAbsent()
        {
            MeasureParts absent = MeasureParts.Of((Speed?)null);
            Assert.Null(absent.Value);
            Assert.Null(absent.Uom);

            var speed = new Speed(15, SpeedUnit.Knots);
            MeasureParts parts = MeasureParts.Of((Speed?)speed);
            Assert.Equal(15.0, parts.Value);
            Assert.Equal(speed.UnitOfMeasure, parts.Uom);
        }

        [Fact]
        public void Length_CarriesTheValueAndTheUnit_PresentAndAbsent()
        {
            MeasureParts absent = MeasureParts.Of((Length?)null);
            Assert.Null(absent.Value);
            Assert.Null(absent.Uom);

            var length = new Length(120, LengthUnit.Feet);
            MeasureParts parts = MeasureParts.Of((Length?)length);
            Assert.Equal(120.0, parts.Value);
            Assert.Equal(length.UnitOfMeasure, parts.Uom);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("A_LTCN31CWAO")]
        public void ReportHeader_CarriesTheReportIdentification_AndABlankBulletinIdentifierIsNull(string? bulletinId)
        {
            IwxxmReport report = IwxxmParser.ParseFileAs<Vona>(Vona).Value;
            ReportHeader header = ReportHeader.Of(report, bulletinId);

            Assert.Equal(report.Id, header.ReportId);
            Assert.Equal(report.ReportType.ToString(), header.ReportType);
            Assert.Equal(report.IssueTimeUtc, header.IssueTimeUtc);
            Assert.Equal(string.IsNullOrWhiteSpace(bulletinId) ? null : bulletinId, header.BulletinIdentifier);
        }

        private static GeoPolygon Square()
        {
            var result = GeoPolygon.Create(new[] { new Wgs84Coordinate(0, 0), new Wgs84Coordinate(0, 1), new Wgs84Coordinate(1, 1), new Wgs84Coordinate(1, 0) });
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        private static GeoCircle Circle()
        {
            var result = GeoCircle.Create(new Wgs84Coordinate(10, 20), new Length(5, LengthUnit.NauticalMiles));
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        private sealed class Capture : IGeoJsonProperties
        {
        }

        private static GeometryParts PartsOf(Func<Func<GeometryParts, IGeoJsonProperties>, GeoJsonFeature> build)
        {
            GeometryParts captured = default;
            GeoJsonFeature feature = build(parts => { captured = parts; return new Capture(); });
            Assert.IsType<Capture>(feature.Properties);
            return captured;
        }

        [Fact]
        public void Geometry_Circle_HasTheCentreRadiusAndSegments()
        {
            GeoCircle circle = Circle();
            GeometryParts parts = PartsOf(t => GeoJsonFeature.ForSurface("c", circle, t));
            Assert.Equal(new[] { 20.0, 10.0 }, parts.Center);
            Assert.Equal(5.0, parts.Radius);
            Assert.Equal(circle.Radius.UnitOfMeasure, parts.RadiusUom);
            Assert.Equal(GeodesicCircle.SegmentCount, parts.CircleSegments);
            Assert.Null(parts.PatchCount);
        }

        [Fact]
        public void Geometry_PolygonPointAndLine_HaveNoCircleAndNoPatches()
        {
            GeoPolygon square = Square();
            GeometryParts[] all =
            {
                PartsOf(t => GeoJsonFeature.ForSurface("p", square, t)),
                PartsOf(t => GeoJsonFeature.ForPolygon("p", square, t)),
                PartsOf(t => GeoJsonFeature.ForPoint("p", new Wgs84Coordinate(3, 4), t)),
                PartsOf(t => GeoJsonFeature.ForLineString("l", new[] { new Wgs84Coordinate(0, 0), new Wgs84Coordinate(1, 1) }, t)),
            };

            foreach (GeometryParts parts in all)
            {
                Assert.Null(parts.Center);
                Assert.Null(parts.Radius);
                Assert.Null(parts.CircleSegments);
                Assert.Null(parts.PatchCount);
                Assert.Null(parts.DroppedInteriorRings);
            }
        }

        [Fact]
        public void Geometry_SeveralPatches_HaveThePatchCount()
        {
            GeoSurface[] surfaces = { Square(), Circle(), Square() };
            GeometryParts parts = PartsOf(t => GeoJsonFeature.ForSurfaces("m", surfaces, t));
            Assert.Equal(3, parts.PatchCount);
            Assert.Null(parts.Center);

            GeoSurface[] one = { Circle() };
            GeometryParts single = PartsOf(t => GeoJsonFeature.ForSurfaces("m", one, t));
            Assert.Null(single.PatchCount);
            Assert.NotNull(single.Center);
        }

        [Fact]
        public void Geometry_DroppedInteriorRings_IsNullWhenZero_AndTheCountOtherwise()
        {
            GeoJsonGeometry none = GeoJsonGeometryFactory.Point(new Wgs84Coordinate(0, 0));
            Assert.Null(GeometryParts.Of(none).DroppedInteriorRings);
            Assert.Null(GeometryParts.Of((GeoJsonGeometry?)null).DroppedInteriorRings);
            Assert.Equal(2, GeometryParts.Of(none.WithDroppedInteriorRings(2)).DroppedInteriorRings);
        }
    }
}
