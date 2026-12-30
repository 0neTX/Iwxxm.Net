using Iwxxm.Net.Reports;
using System.Collections.Generic;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>Small planar helpers shared by the antimeridian splitter and the strip clipper.</summary>
    internal static class GeometryMath
    {
        /// <summary>Twice the signed area of a ring (shoelace); positive when the ring runs counterclockwise.</summary>
        internal static double SignedArea(IReadOnlyList<StripClipper.Node> nodes)
        {
            double area = 0.0;
            for (int i = 0, j = nodes.Count - 1; i < nodes.Count; j = i++)
                area += (nodes[j].X * nodes[i].Y) - (nodes[i].X * nodes[j].Y);

            return area;
        }

        /// <summary>Appends a position unless it equals the last one already in the list.</summary>
        internal static void AppendDistinct(List<GeoJsonPosition> positions, GeoJsonPosition position)
        {
            if (positions.Count == 0 || !positions[positions.Count - 1].Equals(position))
                positions.Add(position);
        }

        /// <summary>Latitude at <paramref name="lon"/> on the segment from A to B (vertical segments give the latitude of A).</summary>
        internal static double Interpolate(double lonA, double latA, double lonB, double latB, double lon) =>
            lonB == lonA ? latA : latA + ((latB - latA) * (lon - lonA) / (lonB - lonA));
    }
}
