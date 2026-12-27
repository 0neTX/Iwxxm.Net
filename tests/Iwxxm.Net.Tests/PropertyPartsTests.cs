using System;
using System.Collections.Generic;
using System.Linq;
using Iwxxm.Net.Infrastructure.GeoJson;
using Iwxxm.Net.Infrastructure.GeoJson.Features;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>Each typed part reproduces exactly what the matching bag helper of <c>GeoJsonProperties</c> put in the bag.</summary>
    public sealed class PropertyPartsTests
    {
        private const string Vona = "Samples/wmo-examples/vona-A7-1.xml";

        private static Dictionary<string, object?> Bag(Action<List<(string Key, object? Value)>> fill)
        {
            var list = new List<(string Key, object? Value)>();
            fill(list);
            return list.ToDictionary(e => e.Key, e => e.Value);
        }

        private static VerticalLimit Limit(double amount, VerticalUnit unit, VerticalReference? reference)
        {
            var result = VerticalLimit.Create(amount, unit, reference);
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        private static void AssertLimit(VerticalLimit? limit)
        {
            Dictionary<string, object?> bag = Bag(p => GeoJsonProperties.AddVerticalLimit(p, "x", limit));
            VerticalLimitParts parts = VerticalLimitParts.Of(limit);

            object? Old(string key) => bag.TryGetValue(key, out object? v) ? v : null;
            Assert.Equal(Old("x"), parts.Value);
            Assert.Equal(Old("xUom"), parts.Uom);
            Assert.Equal(Old("xReference"), parts.Reference);
            Assert.Equal(Old("xSpecialValue"), parts.SpecialValue);
            Assert.Equal(Old("xNilReason"), parts.NilReason);
            Assert.Equal(Old("xFlightLevel"), parts.FlightLevel);
        }

        [Fact]
        public void VerticalLimit_Absent_IsAllNull()
        {
            AssertLimit(null);
            VerticalLimitParts parts = VerticalLimitParts.Of(null);
            Assert.Null(parts.Value);
            Assert.Null(parts.Uom);
            Assert.Null(parts.NilReason);
        }

        [Fact]
        public void VerticalLimit_NilWithoutReason_IsTheTextNil()
        {
            VerticalLimit nil = VerticalLimit.Nil(null);
            AssertLimit(nil);
            Assert.Equal("nil", VerticalLimitParts.Of(nil).NilReason);
        }

        [Fact]
        public void VerticalLimit_NilWithReason_IsTheReasonText()
        {
            VerticalLimit nil = VerticalLimit.Nil(new CodeListValue<NilReason>(NilReason.Inapplicable, "inapplicable"));
            AssertLimit(nil);
            Assert.NotEqual("nil", VerticalLimitParts.Of(nil).NilReason);
        }

        [Fact]
        public void VerticalLimit_SpecialValue_IsTheCode()
        {
            VerticalLimit ground = VerticalLimit.FromSpecialValue(VerticalSpecialValue.Ground, VerticalReference.Sfc);
            AssertLimit(ground);
            Assert.Equal("GND", VerticalLimitParts.Of(ground).SpecialValue);
            AssertLimit(VerticalLimit.FromSpecialValue(VerticalSpecialValue.Unlimited, null));
        }

        [Fact]
        public void VerticalLimit_StandardFlightLevel_HasTheDerivedFlightLevel()
        {
            VerticalLimit level = Limit(250, VerticalUnit.FlightLevel, VerticalReference.Std);
            AssertLimit(level);
            VerticalLimitParts parts = VerticalLimitParts.Of(level);
            Assert.Equal("FL250", parts.FlightLevel);
            Assert.Equal("STD", parts.Reference);
            Assert.Equal(250.0, parts.Value);
        }

        [Fact]
        public void VerticalLimit_MeanSeaLevelAndUnreferenced_HaveNoFlightLevel()
        {
            VerticalLimit msl = Limit(4000, VerticalUnit.Feet, VerticalReference.Msl);
            AssertLimit(msl);
            Assert.Null(VerticalLimitParts.Of(msl).FlightLevel);
            AssertLimit(Limit(300, VerticalUnit.Meters, null));
        }

        [Fact]
        public void Speed_MatchesTheBag_PresentAndAbsent()
        {
            foreach (Speed? speed in new Speed?[] { null, new Speed(15, SpeedUnit.Knots), new Speed(7.5, SpeedUnit.MetersPerSecond) })
            {
                Dictionary<string, object?> bag = Bag(p => GeoJsonProperties.AddSpeed(p, "s", speed));
                MeasureParts parts = MeasureParts.Of(speed);
                Assert.Equal(bag["s"], parts.Value);
                Assert.Equal(bag["sUom"], parts.Uom);
            }
        }

        [Fact]
        public void Length_MatchesTheBag_PresentAndAbsent()
        {
            foreach (Length? length in new Length?[] { null, new Length(120, LengthUnit.Feet), new Length(2.5, LengthUnit.Kilometers) })
            {
                Dictionary<string, object?> bag = Bag(p => GeoJsonProperties.AddLength(p, "l", length));
                MeasureParts parts = MeasureParts.Of(length);
                Assert.Equal(bag["l"], parts.Value);
                Assert.Equal(bag["lUom"], parts.Uom);
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("A_LTCN31CWAO")]
        public void ReportHeader_MatchesCreateBase(string? bulletinId)
        {
            IwxxmReport report = IwxxmParser.ParseFileAs<Vona>(Vona).Value;
            Dictionary<string, object?> bag = GeoJsonProperties.CreateBase(report, "VONA_VOLCANO", bulletinId).ToDictionary(e => e.Key, e => e.Value);
            ReportHeader header = ReportHeader.Of(report, bulletinId);

            Assert.Equal(bag["reportId"], header.ReportId);
            Assert.Equal(bag["reportType"], header.ReportType);
            Assert.Equal(bag["issueTimeUtc"], GeoJsonProperties.FormatInstant(header.IssueTimeUtc));
            Assert.Equal(bag.TryGetValue("bulletinIdentifier", out object? b) ? b : null, header.BulletinIdentifier);
        }

        private static GeoPolygon Square()
        {
            var result = GeoPolygon.Create(new[] { new GeoCoordinate(0, 0), new GeoCoordinate(0, 1), new GeoCoordinate(1, 1), new GeoCoordinate(1, 0) });
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        private static GeoCircle Circle()
        {
            var result = GeoCircle.Create(new GeoCoordinate(10, 20), new Length(5, LengthUnit.NauticalMiles));
            Assert.True(result.IsSuccess);
            return result.Value;
        }

        private sealed class Capture : IGeoJsonProperties
        {
        }

        private static (GeoJsonFeature Old, GeometryParts Parts) Both(Func<List<(string, object?)>, GeoJsonFeature> old, Func<Func<GeometryParts, IGeoJsonProperties>, GeoJsonFeature> typed)
        {
            GeoJsonFeature oldFeature = old(new List<(string, object?)>());
            GeometryParts captured = default;
            GeoJsonFeature typedFeature = typed(parts => { captured = parts; return new Capture(); });
            Assert.IsType<Capture>(typedFeature.TypedProperties);
            Assert.Empty(typedFeature.Properties);
            return (oldFeature, captured);
        }

        private static void AssertGeometry(GeoJsonFeature old, GeometryParts parts)
        {
            Dictionary<string, object?> bag = old.Properties.ToDictionary(e => e.Key, e => e.Value);
            object? Old(string key) => bag.TryGetValue(key, out object? v) ? v : null;

            Assert.Equal(Old("droppedInteriorRings"), parts.DroppedInteriorRings);
            Assert.Equal((double[]?)Old("center"), parts.Center);
            Assert.Equal(Old("radius"), parts.Radius);
            Assert.Equal(Old("radiusUom"), parts.RadiusUom);
            Assert.Equal(Old("circleSegments"), parts.CircleSegments);
            Assert.Equal(Old("patchCount"), parts.PatchCount);
        }

        [Fact]
        public void Geometry_Circle_MatchesTheBag()
        {
            GeoCircle circle = Circle();
            var (old, parts) = Both(p => GeoJsonFeature.ForSurface("c", circle, p), t => GeoJsonFeature.ForSurface("c", circle, t));
            AssertGeometry(old, parts);
            Assert.Equal(new[] { 20.0, 10.0 }, parts.Center);
            Assert.Equal(GeodesicCircle.SegmentCount, parts.CircleSegments);
        }

        [Fact]
        public void Geometry_Polygon_MatchesTheBag()
        {
            GeoPolygon square = Square();
            var (old, parts) = Both(p => GeoJsonFeature.ForSurface("p", square, p), t => GeoJsonFeature.ForSurface("p", square, t));
            AssertGeometry(old, parts);
            Assert.Null(parts.Center);
            Assert.Null(parts.DroppedInteriorRings);

            var (oldPolygon, polygonParts) = Both(p => GeoJsonFeature.ForPolygon("p", square, p), t => GeoJsonFeature.ForPolygon("p", square, t));
            AssertGeometry(oldPolygon, polygonParts);
        }

        [Fact]
        public void Geometry_PointAndLine_MatchTheBag()
        {
            var point = new GeoCoordinate(3, 4);
            var (oldPoint, pointParts) = Both(p => GeoJsonFeature.ForPoint("p", point, p), t => GeoJsonFeature.ForPoint("p", point, t));
            AssertGeometry(oldPoint, pointParts);

            GeoCoordinate[] line = { new GeoCoordinate(0, 0), new GeoCoordinate(1, 1) };
            var (oldLine, lineParts) = Both(p => GeoJsonFeature.ForLineString("l", line, p), t => GeoJsonFeature.ForLineString("l", line, t));
            AssertGeometry(oldLine, lineParts);
        }

        [Fact]
        public void Geometry_SeveralPatches_HaveThePatchCount()
        {
            GeoSurface[] surfaces = { Square(), Circle(), Square() };
            var (old, parts) = Both(p => GeoJsonFeature.ForSurfaces("m", surfaces, p), t => GeoJsonFeature.ForSurfaces("m", surfaces, t));
            AssertGeometry(old, parts);
            Assert.Equal(3, parts.PatchCount);
            Assert.Null(parts.Center);

            GeoSurface[] one = { Circle() };
            var (oldOne, oneParts) = Both(p => GeoJsonFeature.ForSurfaces("m", one, p), t => GeoJsonFeature.ForSurfaces("m", one, t));
            AssertGeometry(oldOne, oneParts);
            Assert.Null(oneParts.PatchCount);
        }

        [Fact]
        public void Geometry_DroppedInteriorRings_IsNullWhenZero_AndTheCountOtherwise()
        {
            GeoJsonGeometry none = GeoJsonGeometryFactory.Point(new GeoCoordinate(0, 0));
            Assert.Null(GeometryParts.Of(none).DroppedInteriorRings);
            Assert.Null(GeometryParts.Of((GeoJsonGeometry?)null).DroppedInteriorRings);
            Assert.Equal(2, GeometryParts.Of(none.WithDroppedInteriorRings(2)).DroppedInteriorRings);
        }

        [Fact]
        public void TypedFactory_SerializesLikeTheBagPath()
        {
            Vona vona = IwxxmParser.ParseFileAs<Vona>(Vona).Value;
            var volcano = vona.Volcanoes[0];

            var bag = GeoJsonProperties.CreateBase(vona, GeoJsonFeatureTypeNames.VonaVolcano, "BULL-1");
            bag.Add(("name", volcano.Name));
            bag.Add(("iavceiNumber", volcano.IavceiNumber));
            GeoJsonProperties.AddVerticalLimit(bag, "ashCloudElevation", vona.AshCloudElevation);
            GeoJsonFeature viaBag = GeoJsonFeature.ForPoint(volcano.Id, volcano.Position, bag);

            GeoJsonFeature viaTyped = GeoJsonFeature.ForPoint(volcano.Id, volcano.Position, geometry =>
            {
                ReportHeader header = ReportHeader.Of(vona, "BULL-1");
                VerticalLimitParts ash = VerticalLimitParts.Of(vona.AshCloudElevation);
                return new VonaVolcanoProperties
                {
                    ReportId = header.ReportId,
                    ReportType = header.ReportType,
                    IssueTimeUtc = header.IssueTimeUtc,
                    BulletinIdentifier = header.BulletinIdentifier,
                    DroppedInteriorRings = geometry.DroppedInteriorRings,
                    Name = volcano.Name,
                    IavceiNumber = volcano.IavceiNumber,
                    AshCloudElevation = ash.Value,
                    AshCloudElevationUom = ash.Uom,
                    AshCloudElevationReference = ash.Reference,
                    AshCloudElevationSpecialValue = ash.SpecialValue,
                    AshCloudElevationNilReason = ash.NilReason,
                    AshCloudElevationFlightLevel = ash.FlightLevel,
                };
            });

            string expected = GeoJsonSerializer.Serialize(GeoJsonFeatureCollectionWriter.FeatureOf(viaBag), false);
            string actual = GeoJsonSerializer.Serialize(GeoJsonFeatureCollectionWriter.FeatureOf(viaTyped), false);
            Assert.Equal(expected, actual);
            Assert.Contains("iavceiNumber", actual);
        }
    }
}
