using System;
using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.GeoJson.Features;
using Iwxxm.Net.Infrastructure.GeoJson.Writing;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson
{
    /// <summary>
    /// An RFC 7946 <c>Feature</c> ready to be written: identifier, one geometry (<c>Point</c>, <c>LineString</c>,
    /// <c>MultiLineString</c>, <c>Polygon</c>, <c>MultiPolygon</c> or <c>null</c>) and its typed <c>properties</c>
    /// (the DTO decides the members, their order and which are omitted).
    /// </summary>
    internal sealed class GeoJsonFeature
    {
        private GeoJsonFeature(string id, GeoJsonGeometry? geometry, IGeoJsonProperties properties)
        {
            Id = id;
            Geometry = geometry;
            Properties = properties;
        }

        public string Id { get; }

        /// <summary>The typed properties of the feature (its DTO of the contract).</summary>
        public IGeoJsonProperties Properties { get; }

        public GeoJsonGeometry? Geometry { get; }

        // The geometry is built first, then the DTO is built from its derived parts.

        public static GeoJsonFeature ForPoint(string id, Wgs84Coordinate point, Func<GeometryParts, IGeoJsonProperties> properties) =>
            Typed(id, GeoJsonGeometryFactory.Point(point), properties);

        public static GeoJsonFeature ForLineString(string id, IReadOnlyList<Wgs84Coordinate> coordinates, Func<GeometryParts, IGeoJsonProperties> properties) =>
            Typed(id, GeoJsonGeometryFactory.LineString(coordinates), properties);

        public static GeoJsonFeature ForPolygon(string id, GeoPolygon polygon, Func<GeometryParts, IGeoJsonProperties> properties) =>
            Typed(id, GeoJsonGeometryFactory.Polygon(polygon), properties);

        public static GeoJsonFeature ForSurface(string id, GeoSurface surface, Func<GeometryParts, IGeoJsonProperties> properties)
        {
            GeoJsonGeometry geometry = GeoJsonGeometryFactory.Surface(surface);
            return new GeoJsonFeature(id, geometry, properties(GeometryParts.Of(surface, geometry)));
        }

        public static GeoJsonFeature ForSurfaces(string id, IReadOnlyList<GeoSurface> surfaces, Func<GeometryParts, IGeoJsonProperties> properties)
        {
            if (surfaces.Count == 1)
                return ForSurface(id, surfaces[0], properties);

            GeoJsonGeometry geometry = MergePatches(surfaces);
            return new GeoJsonFeature(id, geometry, properties(GeometryParts.OfPatches(surfaces.Count, geometry)));
        }

        public static GeoJsonFeature WithoutGeometry(string id, IGeoJsonProperties properties) =>
            new GeoJsonFeature(id, null, properties);

        private static GeoJsonFeature Typed(string id, GeoJsonGeometry geometry, Func<GeometryParts, IGeoJsonProperties> properties) =>
            new GeoJsonFeature(id, geometry, properties(GeometryParts.Of(geometry)));

        private static GeoJsonGeometry MergePatches(IReadOnlyList<GeoSurface> surfaces)
        {
            var polygons = new List<IReadOnlyList<IReadOnlyList<GeoJsonPosition>>>();
            bool crosses = false;
            int dropped = 0;
            foreach (GeoSurface surface in surfaces)
            {
                GeoJsonGeometry geometry = GeoJsonGeometryFactory.Surface(surface);
                polygons.AddRange(geometry.Polygons!);
                crosses |= geometry.CrossesAntimeridian;
                dropped += geometry.DroppedInteriorRings;
            }

            return GeoJsonGeometry.ForPolygons(polygons, crosses).WithDroppedInteriorRings(dropped);
        }
    }
}
