using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson
{
    /// <summary>
    /// The bounding box of the exporter's features. The algorithm and its rules are those of <see cref="GeoJsonBoundingBoxes"/>
    /// (one implementation); the exporter passes the antimeridian flag it knows from the source geometry instead of deriving it
    /// from the coordinates.
    /// </summary>
    internal static class GeoJsonBoundingBox
    {
        /// <summary>The <c>[west, south, east, north]</c> box, or <c>null</c> when no feature has a position.</summary>
        public static double[]? Of(IReadOnlyList<GeoJsonFeature> features)
        {
            var positions = new List<GeoJsonPosition>();
            bool crossesAntimeridian = false;
            for (int i = 0; i < features.Count; i++)
            {
                GeoJsonGeometry? geometry = features[i].Geometry;
                if (geometry == null)
                    continue;

                crossesAntimeridian |= geometry.CrossesAntimeridian;
                positions.AddRange(geometry.Positions());
            }

            return GeoJsonBoundingBoxes.Compute(positions, crossesAntimeridian);
        }
    }
}
