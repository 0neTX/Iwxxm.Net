using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// Checks the GeoJSON that the library generates against the structural rules of RFC 7946 (the conformance rule of
    /// CONTRIBUTING.md). The golden files are the generated output, so every one of them is validated.
    /// </summary>
    public sealed class GeoJsonRfc7946Tests
    {
        private static readonly string[] GeometryTypes = { "Point", "MultiPoint", "LineString", "MultiLineString", "Polygon", "MultiPolygon" };

        [Fact]
        public void Golden_EveryGeneratedGeoJsonDocument_ConformsToRfc7946()
        {
            string[] files = Directory.GetFiles(Path.Combine(RepositoryRoot(), "tests", "Iwxxm.Net.Tests", "Golden"), "*.geojson", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToArray();
            Assert.NotEmpty(files);

            var violations = new List<string>();
            foreach (string file in files)
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
                violations.AddRange(Rfc7946.Violations(document.RootElement).Select(v => Path.GetFileName(file) + ": " + v));
            }

            Assert.True(violations.Count == 0, "RFC 7946 violations in the generated GeoJSON:\n" + string.Join("\n", violations));
        }

        [Fact]
        public void Validator_ReportsAClockwiseExteriorRing()
        {
            // Control: a valid square whose exterior ring runs clockwise must be reported (RFC 7946 §3.1.6, right-hand rule).
            string clockwise = "{\"type\":\"Polygon\",\"coordinates\":[[[0,0],[0,1],[1,1],[1,0],[0,0]]]}";

            Assert.Contains(Rfc7946.Violations(Parse(clockwise)), v => v.Contains("counter-clockwise", StringComparison.Ordinal));
        }

        [Fact]
        public void Validator_ReportsAnOpenRingAndABadPosition()
        {
            string open = "{\"type\":\"Polygon\",\"coordinates\":[[[0,0],[1,0],[1,1],[0,1]]]}";
            string oneNumber = "{\"type\":\"Point\",\"coordinates\":[1]}";

            Assert.Contains(Rfc7946.Violations(Parse(open)), v => v.Contains("first and last", StringComparison.Ordinal));
            Assert.Contains(Rfc7946.Violations(Parse(oneNumber)), v => v.Contains("two or three numbers", StringComparison.Ordinal));
        }

        [Fact]
        public void Validator_AcceptsAValidFeatureCollection()
        {
            // The exterior is counter-clockwise and the hole is clockwise, as the right-hand rule requires.
            string valid = "{\"type\":\"FeatureCollection\",\"features\":[{\"type\":\"Feature\",\"geometry\":"
                + "{\"type\":\"Polygon\",\"coordinates\":[[[0,0],[1,0],[1,1],[0,1],[0,0]],[[0.2,0.2],[0.2,0.8],[0.8,0.8],[0.8,0.2],[0.2,0.2]]]}"
                + ",\"properties\":{\"featureType\":\"VOLCANO\"}}]}";

            Assert.Empty(Rfc7946.Violations(Parse(valid)));
        }

        private static JsonElement Parse(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }

        private static string RepositoryRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found above " + AppContext.BaseDirectory + ".");
        }

        /// <summary>The RFC 7946 structural rules, as violation messages. An empty list means the document conforms.</summary>
        private static class Rfc7946
        {
            public static List<string> Violations(JsonElement root)
            {
                var found = new List<string>();
                switch (TypeOf(root))
                {
                    case "FeatureCollection":
                        if (!root.TryGetProperty("features", out JsonElement features) || features.ValueKind != JsonValueKind.Array)
                        {
                            found.Add("a FeatureCollection needs a 'features' array");
                            break;
                        }

                        foreach (JsonElement feature in features.EnumerateArray())
                        {
                            CheckFeature(feature, found);
                        }

                        CheckBbox(root, found, "FeatureCollection");
                        break;
                    case "Feature":
                        CheckFeature(root, found);
                        break;
                    default:
                        // RFC 7946 §3: a GeoJSON object may also be a bare geometry.
                        if (Array.IndexOf(GeometryTypes, TypeOf(root)) >= 0)
                        {
                            CheckGeometry(root, found);
                        }
                        else
                        {
                            found.Add("the root must be a FeatureCollection, a Feature or a geometry");
                        }

                        break;
                }

                return found;
            }

            private static void CheckFeature(JsonElement feature, List<string> found)
            {
                if (TypeOf(feature) != "Feature")
                {
                    found.Add("a feature must have \"type\": \"Feature\"");
                }

                if (!feature.TryGetProperty("properties", out JsonElement properties) || (properties.ValueKind != JsonValueKind.Object && properties.ValueKind != JsonValueKind.Null))
                {
                    found.Add("a feature must have a 'properties' object (or null)");
                }

                if (!feature.TryGetProperty("geometry", out JsonElement geometry))
                {
                    found.Add("a feature must have a 'geometry' member (null is allowed)");
                    return;
                }

                if (geometry.ValueKind != JsonValueKind.Null)
                {
                    CheckGeometry(geometry, found);
                }
            }

            private static void CheckGeometry(JsonElement geometry, List<string> found)
            {
                string type = TypeOf(geometry);
                if (Array.IndexOf(GeometryTypes, type) < 0)
                {
                    found.Add("unknown geometry type '" + type + "'");
                    return;
                }

                if (!geometry.TryGetProperty("coordinates", out JsonElement coordinates) || coordinates.ValueKind != JsonValueKind.Array)
                {
                    found.Add(type + " needs a 'coordinates' array");
                    return;
                }

                switch (type)
                {
                    case "Point":
                        CheckPosition(coordinates, found);
                        break;
                    case "MultiPoint":
                    case "LineString":
                        CheckPositions(coordinates, 2, type, found);
                        break;
                    case "MultiLineString":
                        foreach (JsonElement line in coordinates.EnumerateArray())
                        {
                            CheckPositions(line, 2, type, found);
                        }

                        break;
                    case "Polygon":
                        CheckPolygon(coordinates, found);
                        break;
                    case "MultiPolygon":
                        foreach (JsonElement polygon in coordinates.EnumerateArray())
                        {
                            CheckPolygon(polygon, found);
                        }

                        break;
                }

                CheckBbox(geometry, found, type);
            }

            private static void CheckPolygon(JsonElement rings, List<string> found)
            {
                int index = 0;
                foreach (JsonElement ring in rings.EnumerateArray())
                {
                    CheckPositions(ring, 4, "a linear ring", found);
                    if (ring.GetArrayLength() >= 4)
                    {
                        CheckClosed(ring, found);
                        // The right-hand rule: the exterior is counter-clockwise, every hole is clockwise.
                        double area = SignedArea(ring);
                        if (area == 0)
                        {
                            found.Add("a linear ring encloses no area");
                        }
                        else if (index == 0 && area < 0)
                        {
                            found.Add("the exterior ring must be counter-clockwise (right-hand rule)");
                        }
                        else if (index > 0 && area > 0)
                        {
                            found.Add("a hole must be clockwise (right-hand rule)");
                        }
                    }

                    index++;
                }
            }

            private static void CheckPositions(JsonElement positions, int minimum, string owner, List<string> found)
            {
                if (positions.ValueKind != JsonValueKind.Array || positions.GetArrayLength() < minimum)
                {
                    found.Add(owner + " needs at least " + minimum + " positions");
                    return;
                }

                foreach (JsonElement position in positions.EnumerateArray())
                {
                    CheckPosition(position, found);
                }
            }

            private static void CheckPosition(JsonElement position, List<string> found)
            {
                if (position.ValueKind != JsonValueKind.Array || position.GetArrayLength() < 2 || position.GetArrayLength() > 3)
                {
                    found.Add("a position is an array of two or three numbers");
                    return;
                }

                foreach (JsonElement number in position.EnumerateArray())
                {
                    if (number.ValueKind != JsonValueKind.Number)
                    {
                        found.Add("a position holds numbers only");
                        return;
                    }
                }
            }

            private static void CheckClosed(JsonElement ring, List<string> found)
            {
                JsonElement first = ring[0];
                JsonElement last = ring[ring.GetArrayLength() - 1];
                if (first[0].GetDouble() != last[0].GetDouble() || first[1].GetDouble() != last[1].GetDouble())
                {
                    found.Add("the first and last positions of a linear ring must be the same");
                }
            }

            private static void CheckBbox(JsonElement member, List<string> found, string owner)
            {
                if (!member.TryGetProperty("bbox", out JsonElement bbox))
                {
                    return;
                }

                int length = bbox.ValueKind == JsonValueKind.Array ? bbox.GetArrayLength() : -1;
                if (length != 4 && length != 6)
                {
                    found.Add(owner + " bbox must be an array of four or six numbers");
                }
            }

            /// <summary>Shoelace formula on the longitude and latitude as written (the rings do not cross the antimeridian).</summary>
            private static double SignedArea(JsonElement ring)
            {
                double sum = 0;
                int count = ring.GetArrayLength();
                for (int i = 0; i < count - 1; i++)
                {
                    double x1 = ring[i][0].GetDouble();
                    double y1 = ring[i][1].GetDouble();
                    double x2 = ring[i + 1][0].GetDouble();
                    double y2 = ring[i + 1][1].GetDouble();
                    sum += (x1 * y2) - (x2 * y1);
                }

                return sum / 2;
            }

            private static string TypeOf(JsonElement element)
            {
                return element.TryGetProperty("type", out JsonElement type) && type.ValueKind == JsonValueKind.String
                    ? type.GetString() ?? string.Empty
                    : string.Empty;
            }
        }
    }
}
