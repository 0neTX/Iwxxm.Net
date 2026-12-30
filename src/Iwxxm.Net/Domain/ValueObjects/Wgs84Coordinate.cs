using System;
using System.Globalization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Native geospatial Value Object representing a WGS84 (EPSG:4326) geographic coordinate.
    /// Built without external GIS library dependencies.
    /// </summary>
    /// <remarks>
    /// Latitude and longitude are quantized <b>once</b>, at construction, to <see cref="Precision"/> (7 decimal
    /// degrees, about 1.1 cm at the equator; rounding is half away from zero, computed with runtime-independent IEEE 754 arithmetic, and negative zero is normalized).
    /// Equality then compares the stored values exactly, so <see cref="Equals(Wgs84Coordinate)"/> is reflexive,
    /// symmetric and transitive and always agrees with <see cref="GetHashCode"/>.
    /// </remarks>
    public readonly struct Wgs84Coordinate : IEquatable<Wgs84Coordinate>
    {
        /// <summary>Number of decimal places kept for latitude and longitude.</summary>
        public const int DecimalPlaces = 7;

        /// <summary>Quantization step, in decimal degrees, applied at construction (<c>1e-7</c>).</summary>
        public const double Precision = 1e-7;

        /// <summary>
        /// Latitude in decimal degrees [-90.0, +90.0].
        /// </summary>
        public double Lat { get; }

        /// <summary>
        /// Longitude in decimal degrees [-180.0, +180.0].
        /// </summary>
        public double Lon { get; }

        /// <summary>Creates a geographic position. Both values are quantized to <see cref="DecimalPlaces"/> decimal places.</summary>
        /// <param name="lat">The latitude in decimal degrees, from -90 to +90.</param>
        /// <param name="lon">The longitude in decimal degrees, from -180 to +180.</param>
        /// <exception cref="ArgumentOutOfRangeException">A value is not finite or is outside its range.</exception>
        public Wgs84Coordinate(double lat, double lon)
        {
            if (double.IsNaN(lat) || double.IsInfinity(lat) || lat < -90.0 || lat > 90.0)
                throw new ArgumentOutOfRangeException(nameof(lat), lat, "Latitude must be between -90.0 and +90.0 degrees.");

            if (double.IsNaN(lon) || double.IsInfinity(lon) || lon < -180.0 || lon > 180.0)
                throw new ArgumentOutOfRangeException(nameof(lon), lon, "Longitude must be between -180.0 and +180.0 degrees.");

            Lat = Quantize(lat);
            Lon = Quantize(lon);
        }

        /// <summary>Creates a geographic position without throwing: an out-of-range or non-finite value yields a failed result.</summary>
        /// <param name="lat">The latitude in decimal degrees, from -90 to +90.</param>
        /// <param name="lon">The longitude in decimal degrees, from -180 to +180.</param>
        /// <param name="location">The location (for example a <c>gml:id</c>) attached to the error when the creation fails; <c>null</c> when unknown.</param>
        /// <returns>The position, or a failure with code <c>GEO-INVALID-LAT</c> or <c>GEO-INVALID-LON</c>.</returns>
        public static Result<Wgs84Coordinate> Create(double lat, double lon, string? location = null)
        {
            if (double.IsNaN(lat) || double.IsInfinity(lat) || lat < -90.0 || lat > 90.0)
            {
                return Result<Wgs84Coordinate>.Failure(
                    "GEO-INVALID-LAT",
                    $"Latitude '{lat.ToString(CultureInfo.InvariantCulture)}' is outside the valid geodetic range [-90, 90].",
                    ErrorCategory.DomainMapping,
                    location);
            }

            if (double.IsNaN(lon) || double.IsInfinity(lon) || lon < -180.0 || lon > 180.0)
            {
                return Result<Wgs84Coordinate>.Failure(
                    "GEO-INVALID-LON",
                    $"Longitude '{lon.ToString(CultureInfo.InvariantCulture)}' is outside the valid geodetic range [-180, 180].",
                    ErrorCategory.DomainMapping,
                    location);
            }

            return Result<Wgs84Coordinate>.Success(new Wgs84Coordinate(lat, lon));
        }

        /// <inheritdoc />
        public bool Equals(Wgs84Coordinate other) => Lat.Equals(other.Lat) && Lon.Equals(other.Lon);

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is Wgs84Coordinate other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                return (Lat.GetHashCode() * 397) ^ Lon.GetHashCode();
            }
        }

        /// <summary>
        /// Rounds to <see cref="DecimalPlaces"/> decimals, half away from zero, using only IEEE 754 multiplication,
        /// addition, <see cref="Math.Floor(double)"/> and division. These operations are exactly specified, so the result
        /// is identical on .NET Framework and .NET Core/.NET (<c>Math.Round(double, int, MidpointRounding)</c> is not: its
        /// algorithm differs between runtimes at exact midpoints). The input is range-checked by the caller (|x| &lt;= 180),
        /// so the scaled value stays below 2^31 and adding 0.5 is exact.
        /// </summary>
        internal static double Quantize(double degrees)
        {
            const double Scale = 1e7; // 10^DecimalPlaces
            double scaled = Math.Floor((Math.Abs(degrees) * Scale) + 0.5);
            if (scaled == 0.0)
                return 0.0; // also normalizes negative zero so that Equals and GetHashCode agree

            double magnitude = scaled / Scale;
            return degrees < 0.0 ? -magnitude : magnitude;
        }

        /// <summary>Returns <c>true</c> when the two <see cref="Wgs84Coordinate"/> operands are equal by value.</summary>
        public static bool operator ==(Wgs84Coordinate left, Wgs84Coordinate right) => left.Equals(right);
        /// <summary>Returns <c>true</c> when the two <see cref="Wgs84Coordinate"/> operands differ by value.</summary>
        public static bool operator !=(Wgs84Coordinate left, Wgs84Coordinate right) => !left.Equals(right);

        /// <inheritdoc />
        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "({0:F4}, {1:F4})", Lat, Lon);
    }
}
