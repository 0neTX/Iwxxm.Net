using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The public bbox function over feature DTOs and <c>GeoJsonFeatureCollectionDto.WithFeatures</c>.</summary>
    public sealed class GeoJsonBoundingBoxesTests
    {
        private static GeoJsonFeatureDto Feature(GeoJsonGeometryDto? geometry) => new GeoJsonFeatureDto { Geometry = geometry };

        private static GeoJsonPointGeometryDto Point(double lon, double lat) => new GeoJsonPointGeometryDto { Coordinates = new GeoJsonPosition(lon, lat) };

        private static GeoJsonPolygonGeometryDto Polygon(params (double Lon, double Lat)[] ring) =>
            new GeoJsonPolygonGeometryDto
            {
                Coordinates = new IReadOnlyList<GeoJsonPosition>[] { ring.Select(p => new GeoJsonPosition(p.Lon, p.Lat)).ToArray() },
            };

        private static GeoJsonMultiPolygonGeometryDto MultiPolygon(params (double Lon, double Lat)[][] rings) =>
            new GeoJsonMultiPolygonGeometryDto
            {
                Coordinates = rings
                    .Select(ring => (IReadOnlyList<IReadOnlyList<GeoJsonPosition>>)new IReadOnlyList<GeoJsonPosition>[] { ring.Select(p => new GeoJsonPosition(p.Lon, p.Lat)).ToArray() })
                    .ToArray(),
            };

        private static void AssertBox(double west, double south, double east, double north, IReadOnlyList<double>? actual)
        {
            Assert.NotNull(actual);
            Assert.Equal(new[] { west, south, east, north }, actual!.ToArray());
        }

        [Fact]
        public void Of_EqualsTheWrittenBoundingBox_ForEverySample()
        {
            string samples = "Samples";
            int compared = 0;
            int withBox = 0;
            foreach (string file in Directory.GetFiles(samples, "*.xml", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
            {
                Result<IwxxmDocument> parsed = IwxxmParser.ParseFile(file);
                if (parsed.IsFailure)
                {
                    continue;
                }

                Result<GeoJsonFeatureCollectionDto> collection = IwxxmGeoJsonExporter.ToFeatureCollection(parsed.Value);
                if (collection.IsFailure)
                {
                    continue;
                }

                IReadOnlyList<double>? computed = GeoJsonBoundingBoxes.Of(collection.Value.Features);
                IReadOnlyList<double>? written = collection.Value.BoundingBox;
                Assert.True(
                    (computed == null && written == null) || (computed != null && written != null && computed.SequenceEqual(written)),
                    file + ": computed [" + (computed == null ? "null" : string.Join(", ", computed)) + "], written [" + (written == null ? "null" : string.Join(", ", written)) + "]");
                compared++;
                if (written != null)
                {
                    withBox++;
                }
            }

            Assert.True(compared > 0);
            Assert.True(withBox > 0);
        }

        [Fact]
        public void Of_Null_Throws()
        {
            Assert.Equal("features", Assert.Throws<ArgumentNullException>(() => GeoJsonBoundingBoxes.Of(null!)).ParamName);
        }

        [Fact]
        public void Of_NoCoordinates_IsNull()
        {
            Assert.Null(GeoJsonBoundingBoxes.Of(Array.Empty<GeoJsonFeatureDto>()));
            Assert.Null(GeoJsonBoundingBoxes.Of(new[] { Feature(null) }));
        }

        [Fact]
        public void Of_PlainFeatures_GiveTheMinimumAndMaximum()
        {
            var box = GeoJsonBoundingBoxes.Of(new[] { Feature(Point(10, 20)), Feature(Point(-5, 40)), Feature(null) });

            AssertBox(-5, 20, 10, 40, box);
        }

        [Fact]
        public void Of_AGeometrySplitAtTheAntimeridian_GivesAWrappingBox()
        {
            GeoJsonMultiPolygonGeometryDto split = MultiPolygon(
                new[] { (170.0, 10.0), (180.0, 10.0), (180.0, 20.0), (170.0, 20.0), (170.0, 10.0) },
                new[] { (-180.0, 10.0), (-170.0, 10.0), (-170.0, 20.0), (-180.0, 20.0), (-180.0, 10.0) });

            AssertBox(170, 10, -170, 20, GeoJsonBoundingBoxes.Of(new[] { Feature(split) }));
        }

        [Fact]
        public void Of_ASplitGeometryTooWide_GivesThePlainExtent()
        {
            // Pieces spread over more than 180 degrees: the smallest arc is wider than the limit.
            GeoJsonMultiPolygonGeometryDto split = MultiPolygon(
                new[] { (-100.0, 10.0), (180.0, 10.0), (180.0, 20.0), (-100.0, 10.0) },
                new[] { (-180.0, 10.0), (-170.0, 10.0), (-170.0, 20.0), (-180.0, 10.0) },
                new[] { (10.0, 10.0), (20.0, 10.0), (20.0, 20.0), (10.0, 10.0) });

            AssertBox(-180, 10, 180, 20, GeoJsonBoundingBoxes.Of(new[] { Feature(split) }));
        }

        [Fact]
        public void Of_AGlobalPolarCap_GivesTheFullLongitudeRange()
        {
            // One ring that reaches both -180 and +180 is a polar cap, not a split geometry.
            GeoJsonPolygonGeometryDto cap = Polygon((-180, 60), (-90, 65), (0, 70), (90, 65), (180, 60), (180, 90), (-180, 90), (-180, 60));

            AssertBox(-180, 60, 180, 90, GeoJsonBoundingBoxes.Of(new[] { Feature(cap) }));
        }

        [Fact]
        public void Of_SeparatePointsAtMinus180_0_And180_AreNotACrossingGeometry()
        {
            // Documented corner case: no single geometry touches both sides, so the plain extent is returned (as the exporter writes it).
            var box = GeoJsonBoundingBoxes.Of(new[] { Feature(Point(-180, 0)), Feature(Point(0, 5)), Feature(Point(180, 10)) });

            AssertBox(-180, 0, 180, 10, box);
        }

        [Fact]
        public void Of_AMultiPolygonOfUnrelatedSurfacesAtBothSides_IsTakenAsSplit()
        {
            // Documented corner case that differs from the exporter (which knew the surfaces were not split): the heuristic
            // sees positions at -180 and +180 in two rings of one geometry and returns the narrow wrapping box.
            GeoJsonMultiPolygonGeometryDto adjacent = MultiPolygon(
                new[] { (160.0, 0.0), (180.0, 0.0), (180.0, 10.0), (160.0, 0.0) },
                new[] { (-180.0, 0.0), (-160.0, 0.0), (-160.0, 10.0), (-180.0, 0.0) });

            AssertBox(160, 0, -160, 10, GeoJsonBoundingBoxes.Of(new[] { Feature(adjacent) }));
        }

        [Fact]
        public void WithFeatures_AFilteredSubset_GetsATightBoxAndKeepsTheMetadata()
        {
            var source = new GeoJsonFeatureCollectionDto
            {
                BoundingBox = new[] { -50.0, -10.0, 50.0, 60.0 },
                Metadata = new MetadataProperties { Id = "doc-1", ReportCount = 7 },
                Features = new[] { Feature(Point(-50, -10)), Feature(Point(10, 20)), Feature(Point(50, 60)) },
            };

            GeoJsonFeatureCollectionDto subset = source.WithFeatures(source.Features.Skip(1).Take(1));

            Assert.Single(subset.Features);
            AssertBox(10, 20, 10, 20, subset.BoundingBox);
            Assert.Same(source.Metadata, subset.Metadata);
            Assert.Equal(7, subset.Metadata.ReportCount);
            Assert.Equal(3, source.Features.Count);
            AssertBox(-50, -10, 50, 60, source.BoundingBox);
        }

        [Fact]
        public void WithFeatures_NoPositions_HasNoBoundingBox()
        {
            var source = new GeoJsonFeatureCollectionDto { Features = new[] { Feature(Point(1, 2)) } };

            Assert.Null(source.WithFeatures(Array.Empty<GeoJsonFeatureDto>()).BoundingBox);
            Assert.Null(source.WithFeatures(new[] { Feature(null) }).BoundingBox);
        }

        [Fact]
        public void WithFeatures_CopiesTheList_AndRejectsNullArguments()
        {
            var source = new GeoJsonFeatureCollectionDto();
            var list = new List<GeoJsonFeatureDto> { Feature(Point(1, 2)) };

            GeoJsonFeatureCollectionDto result = source.WithFeatures(list);
            list.Add(Feature(Point(9, 9)));

            Assert.Single(result.Features);
            Assert.Equal("features", Assert.Throws<ArgumentNullException>(() => source.WithFeatures(null!)).ParamName);
            Assert.ThrowsAny<Exception>(() => source.WithFeatures(new GeoJsonFeatureDto[] { null! }));
        }

        [Fact]
        public void WithFeatures_OfTheWholeExport_RepeatsTheWrittenBox()
        {
            IwxxmDocument document = IwxxmParser.ParseFile("Samples/wmo-examples/WAFS-Example.xml").Value;
            GeoJsonFeatureCollectionDto exported = IwxxmGeoJsonExporter.ToFeatureCollection(document).Value;

            GeoJsonFeatureCollectionDto same = exported.WithFeatures(exported.Features);

            Assert.Equal(exported.BoundingBox, same.BoundingBox);
            Assert.Equal(exported.Features.Count, same.Features.Count);
        }
    }
}
