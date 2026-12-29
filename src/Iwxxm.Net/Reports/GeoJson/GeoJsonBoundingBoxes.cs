using System;
using System.Collections.Generic;
using System.Linq;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Computes the RFC 7946 <c>bbox</c> (<c>[west, south, east, north]</c>) of GeoJSON feature DTOs, with the rules of the
    /// GeoJSON exporter, so a consumer that filters or builds its own features gets the same box the exporter writes (see
    /// <see cref="GeoJsonFeatureCollectionDto.WithFeatures"/>).
    /// <para>
    /// The latitude extent is the plain minimum / maximum of the positions. For the longitude extent, when a geometry crosses
    /// the antimeridian (RFC 7946 §5.2) the extent is the smallest arc that contains every position, so <c>west</c> may be
    /// greater than <c>east</c>; otherwise it is the plain minimum / maximum. A wrapping box is only returned when that arc
    /// is at most 180 degrees wide: features spread over the whole longitude range (a global chart, a polar cap) have no
    /// meaningful smaller box, and a <c>west &gt; east</c> box spanning almost 360 degrees would look empty to a client that
    /// expects <c>west &lt;= east</c>, so the plain extent (<c>-180</c> to <c>180</c>) is returned instead.
    /// </para>
    /// <para>
    /// The exporter knows from the source whether a geometry crossed the antimeridian and was split there. A DTO does not
    /// carry that information, so it is derived from the coordinates: a collection is treated as wrapping when some single
    /// geometry has positions at both longitude <c>-180</c> and <c>+180</c> and no single line or ring of it contains both.
    /// That is how a geometry split at the antimeridian looks (its pieces touch it from both sides). A geometry whose own
    /// ring reaches both sides is a polar cap or a global ring (the exporter writes those from <c>-180</c> to <c>180</c> and does not
    /// treat them as crossing). The result equals the exporter's <c>bbox</c> for every document the exporter writes in the supported samples.
    /// It can differ from the exporter in one corner case: a geometry that was not split but holds unrelated parts, one ending at
    /// <c>+180</c> and another starting at <c>-180</c> (a <c>MultiPolygon</c> of two adjacent surfaces of one feature), looks
    /// like a split one, so a wrapping box is returned where the exporter wrote the plain extent. Separate features, such as
    /// three <c>Point</c> features at <c>-180</c>, <c>0</c> and <c>180</c>, are never taken as a crossing geometry (the plain
    /// extent <c>-180</c> to <c>180</c> is returned, as the exporter writes it).
    /// </para>
    /// </summary>
    public static class GeoJsonBoundingBoxes
    {
        /// <summary>Widest longitude arc (degrees) that is still returned as a wrapping box (<c>west &gt; east</c>).</summary>
        private const double MaxWrappingWidth = 180.0;

        /// <summary>
        /// Computes the <c>bbox</c> of the geometries of <paramref name="features"/>, as <c>[west, south, east, north]</c> in degrees.
        /// </summary>
        /// <param name="features">The features; a feature without geometry contributes nothing.</param>
        /// <returns>The box, or <c>null</c> when no feature has a position.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="features"/> is <c>null</c>.</exception>
        public static IReadOnlyList<double>? Of(IEnumerable<GeoJsonFeatureDto> features)
        {
            if (features == null)
            {
                throw new ArgumentNullException(nameof(features));
            }

            var positions = new List<GeoJsonPosition>();
            bool crosses = false;
            foreach (GeoJsonFeatureDto feature in features)
            {
                if (feature == null)
                {
                    throw new ArgumentException("The features must not contain null.", nameof(features));
                }

                if (feature.Geometry != null)
                {
                    crosses |= CollectAndDetectCrossing(feature.Geometry, positions);
                }
            }

            return Compute(positions, crosses);
        }

        /// <summary>
        /// The shared core: the box of <paramref name="positions"/>, with the smallest-arc longitude extent when
        /// <paramref name="crossesAntimeridian"/> is <c>true</c>. The exporter passes the flag it knows from the source geometry;
        /// <see cref="Of"/> derives it from the coordinates.
        /// </summary>
        internal static double[]? Compute(IReadOnlyList<GeoJsonPosition> positions, bool crossesAntimeridian)
        {
            if (positions.Count == 0)
            {
                return null;
            }

            double minLon = double.MaxValue, minLat = double.MaxValue, maxLon = double.MinValue, maxLat = double.MinValue;
            foreach (GeoJsonPosition position in positions)
            {
                if (position.Lon < minLon) minLon = position.Lon;
                if (position.Lon > maxLon) maxLon = position.Lon;
                if (position.Lat < minLat) minLat = position.Lat;
                if (position.Lat > maxLat) maxLat = position.Lat;
            }

            if (crossesAntimeridian)
            {
                UseSmallestLongitudeArc(positions, ref minLon, ref maxLon);
            }

            return new[] { minLon, minLat, maxLon, maxLat };
        }

        /// <summary>
        /// Replaces the longitude extent by the complement of the largest empty longitude gap when that is a narrow wrapping box
        /// (see the class remarks). -180 and +180 are the same meridian, so split pieces touching the antimeridian from both sides
        /// join across it.
        /// </summary>
        private static void UseSmallestLongitudeArc(IReadOnlyList<GeoJsonPosition> positions, ref double minLon, ref double maxLon)
        {
            List<double> sorted = positions.Select(p => p.Lon == -180.0 ? 180.0 : p.Lon).Distinct().OrderBy(l => l).ToList();
            if (sorted.Count < 2)
            {
                return;
            }

            double largestGap = sorted[0] + 360.0 - sorted[sorted.Count - 1];
            double west = sorted[0];
            double east = sorted[sorted.Count - 1];
            for (int i = 1; i < sorted.Count; i++)
            {
                double gap = sorted[i] - sorted[i - 1];
                if (gap > largestGap)
                {
                    largestGap = gap;
                    west = sorted[i];
                    east = sorted[i - 1];
                }
            }

            // The arc outside the largest gap is 360 - gap wide; the seam gap (west <= east) is the plain extent.
            if (west > east && 360.0 - largestGap <= MaxWrappingWidth)
            {
                minLon = west;
                maxLon = east;
            }
        }

        /// <summary>Adds the positions of a geometry and returns whether it looks like one split at the antimeridian.</summary>
        private static bool CollectAndDetectCrossing(GeoJsonGeometryDto geometry, List<GeoJsonPosition> positions)
        {
            bool west = false, east = false, partReachesBoth = false;

            void AddPart(IReadOnlyList<GeoJsonPosition> part)
            {
                bool partWest = false, partEast = false;
                foreach (GeoJsonPosition position in part)
                {
                    positions.Add(position);
                    partWest |= position.Lon == -180.0;
                    partEast |= position.Lon == 180.0;
                }

                west |= partWest;
                east |= partEast;
                partReachesBoth |= partWest && partEast;
            }

            switch (geometry)
            {
                case GeoJsonPointGeometryDto point:
                    positions.Add(point.Coordinates);
                    return false;
                case GeoJsonLineStringGeometryDto line:
                    AddPart(line.Coordinates);
                    break;
                case GeoJsonMultiLineStringGeometryDto lines:
                    foreach (IReadOnlyList<GeoJsonPosition> part in lines.Coordinates)
                        AddPart(part);
                    break;
                case GeoJsonPolygonGeometryDto polygon:
                    foreach (IReadOnlyList<GeoJsonPosition> ring in polygon.Coordinates)
                        AddPart(ring);
                    break;
                case GeoJsonMultiPolygonGeometryDto polygons:
                    foreach (IReadOnlyList<IReadOnlyList<GeoJsonPosition>> rings in polygons.Coordinates)
                        foreach (IReadOnlyList<GeoJsonPosition> ring in rings)
                            AddPart(ring);
                    break;
            }

            return west && east && !partReachesBoth;
        }
    }
}
