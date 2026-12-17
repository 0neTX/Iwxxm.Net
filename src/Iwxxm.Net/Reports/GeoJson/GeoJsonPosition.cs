using System;
using System.Text.Json.Serialization;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>An RFC 7946 position <c>[longitude, latitude]</c>, in degrees.</summary>
    /// <remarks>
    /// Serialized as a two-element JSON array. A non-finite value cannot be written in a position: serialization fails.
    /// </remarks>
    [JsonConverter(typeof(GeoJsonPositionConverter))]
    public readonly struct GeoJsonPosition : IEquatable<GeoJsonPosition>
    {
        /// <summary>Initializes a position.</summary>
        /// <param name="lon">Longitude in degrees, east positive.</param>
        /// <param name="lat">Latitude in degrees, north positive.</param>
        public GeoJsonPosition(double lon, double lat)
        {
            Lon = lon;
            Lat = lat;
        }

        /// <summary>Longitude in degrees, east positive (first element).</summary>
        public double Lon { get; }

        /// <summary>Latitude in degrees, north positive (second element).</summary>
        public double Lat { get; }

        /// <summary>The position of a domain coordinate.</summary>
        internal static GeoJsonPosition From(GeoCoordinate coordinate) => new GeoJsonPosition(coordinate.Lon, coordinate.Lat);

        /// <summary>Rounds a computed position to the <see cref="GeoCoordinate.Precision"/> grid used by the Domain.</summary>
        internal static GeoJsonPosition Computed(double lon, double lat) =>
            new GeoJsonPosition(GeoCoordinate.Quantize(lon), GeoCoordinate.Quantize(lat));

        /// <inheritdoc />
        public bool Equals(GeoJsonPosition other) => Lon.Equals(other.Lon) && Lat.Equals(other.Lat);

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is GeoJsonPosition other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => unchecked((Lon.GetHashCode() * 397) ^ Lat.GetHashCode());
    }
}
