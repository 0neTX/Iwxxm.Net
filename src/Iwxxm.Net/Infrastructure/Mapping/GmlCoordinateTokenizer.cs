using System;
using System.Collections.Generic;
using System.Globalization;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.Mapping
{
    /// <summary>
    /// Single-pass scanner for OGC GML 3.2.1 <c>gml:posList</c> and <c>gml:pos</c> whitespace-separated coordinate
    /// sequences (<c>lat1 lon1 lat2 lon2 ...</c>).
    /// </summary>
    /// <remarks>
    /// <para>Allocation profile (it is not allocation-free): no <c>string.Split</c> array is created and plain decimal
    /// tokens (<c>[+-]?\d+(\.\d+)?</c>) are parsed in place without a substring. The result list is allocated, and a token
    /// that needs the fallback parser (exponent notation, more than 15 integer digits) costs one substring on
    /// <c>netstandard2.0</c>; on <c>netstandard2.1</c> the fallback parses a span in place.</para>
    /// <para>Precision (AUD-L1): the fast path is correctly rounded. A plain decimal token with at most 15 significant digits
    /// is turned into an exact integer significand (below 2^53) divided by an exact power of ten (at most 10^15), and an
    /// IEEE-754 division of two exact operands is correctly rounded, so the result equals
    /// <see cref="double.Parse(string, IFormatProvider)"/>; any other token (more digits, exponent notation) goes to the
    /// invariant-culture <c>double.TryParse</c> fallback. Separators are XML whitespace only (space, tab, CR, LF).</para>
    /// </remarks>
    internal static class GmlCoordinateTokenizer
    {
        /// <summary>Exact powers of ten (every value up to 10^22 is exactly representable as a double).</summary>
        private static readonly double[] PowersOfTen =
        {
            1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9,
            1e10, 1e11, 1e12, 1e13, 1e14, 1e15
        };

        /// <summary>Largest number of significant digits whose integer value is always exactly representable (below 2^53).</summary>
        private const int MaxFastPathDigits = 15;

        /// <summary>
        /// Parses a whitespace-delimited GML coordinate list into a list of <see cref="Wgs84Coordinate"/> instances
        /// without allocating an intermediate <c>string[]</c> array.
        /// </summary>
        public static Result<IReadOnlyList<Wgs84Coordinate>> ParsePosList(
            string? posListText,
            int srsDimension,
            string? contextLocation) =>
            ParsePosList(posListText, srsDimension, false, contextLocation);

        /// <summary>
        /// Parses a coordinate list using the axis order and dimension of <paramref name="crs"/>: a <c>"Long Lat"</c>
        /// sequence is swapped into Domain (latitude, longitude) coordinates; the third coordinate of a 3-D position is ignored.
        /// </summary>
        public static Result<IReadOnlyList<Wgs84Coordinate>> ParsePosList(string? posListText, GmlCrs crs, string? contextLocation) =>
            ParsePosList(posListText, crs.Dimension, crs.IsLongitudeFirst, contextLocation);

        private static Result<IReadOnlyList<Wgs84Coordinate>> ParsePosList(
            string? posListText,
            int srsDimension,
            bool longitudeFirst,
            string? contextLocation)
        {
            if (string.IsNullOrWhiteSpace(posListText))
            {
                return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                    "GML-EMPTY-POSLIST",
                    "The GML posList or pos element contains no coordinate values.",
                    ErrorCategory.DomainMapping,
                    contextLocation);
            }

            if (srsDimension != 2 && srsDimension != 3)
            {
                return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                    "GML-UNSUPPORTED-SRSDIM",
                    $"Unsupported srsDimension '{srsDimension}'. Expected 2 (lat/lon) or 3 (lat/lon/alt).",
                    ErrorCategory.DomainMapping,
                    contextLocation);
            }

            string text = posListText!;
            int estimatedPairs = Math.Max(4, text.Length / 14);
            var coordinates = new List<Wgs84Coordinate>(estimatedPairs);

            int index = 0;
            int length = text.Length;
            int tokenIndex = 0;

            while (SkipWhitespace(text, ref index, length))
            {
                if (!TryReadNextDouble(text, ref index, length, out double lat))
                {
                    return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                        "GML-INVALID-COORD-NUMBER",
                        $"Invalid numeric latitude token at index {tokenIndex} in GML coordinate sequence.",
                        ErrorCategory.DomainMapping,
                        contextLocation);
                }
                tokenIndex++;

                if (!SkipWhitespace(text, ref index, length))
                {
                    return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                        "GML-UNBALANCED-POSLIST",
                        $"The GML coordinate sequence has {tokenIndex} numbers, which is not a multiple of srsDimension ({srsDimension}).",
                        ErrorCategory.DomainMapping,
                        contextLocation);
                }

                if (!TryReadNextDouble(text, ref index, length, out double lon))
                {
                    return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                        "GML-INVALID-COORD-NUMBER",
                        $"Invalid numeric longitude token at index {tokenIndex} in GML coordinate sequence.",
                        ErrorCategory.DomainMapping,
                        contextLocation);
                }
                tokenIndex++;

                if (srsDimension == 3)
                {
                    if (!SkipWhitespace(text, ref index, length))
                    {
                        return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                            "GML-UNBALANCED-POSLIST",
                            $"The GML coordinate sequence has {tokenIndex} numbers, which is not a multiple of srsDimension ({srsDimension}).",
                            ErrorCategory.DomainMapping,
                            contextLocation);
                    }

                    if (!TryReadNextDouble(text, ref index, length, out _))
                    {
                        return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                            "GML-INVALID-COORD-NUMBER",
                            $"Invalid numeric elevation token at index {tokenIndex} in GML coordinate sequence.",
                            ErrorCategory.DomainMapping,
                            contextLocation);
                    }
                    tokenIndex++;
                }

                Result<Wgs84Coordinate> coordResult = longitudeFirst
                    ? Wgs84Coordinate.Create(lon, lat, contextLocation)
                    : Wgs84Coordinate.Create(lat, lon, contextLocation);
                if (coordResult.IsFailure)
                {
                    return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(coordResult.Errors);
                }

                coordinates.Add(coordResult.Value);
            }

            if (coordinates.Count == 0)
            {
                return Result<IReadOnlyList<Wgs84Coordinate>>.Failure(
                    "GML-EMPTY-POSLIST",
                    "The GML posList or pos element contains no coordinate values.",
                    ErrorCategory.DomainMapping,
                    contextLocation);
            }

            return Result<IReadOnlyList<Wgs84Coordinate>>.Success(coordinates);
        }

        /// <summary>
        /// Parses a single <c>gml:pos</c> string (<c>lat lon</c>) into a <see cref="Wgs84Coordinate"/> without array allocation.
        /// Exactly two numbers are expected: an extra token is an error (AUD-L1).
        /// </summary>
        public static Result<Wgs84Coordinate> ParseSinglePoint(string? posText, string? contextLocation) =>
            ParseSinglePoint(posText, false, 2, contextLocation);

        /// <summary>
        /// Parses a single <c>gml:pos</c> with the axis order and dimension of <paramref name="crs"/> (<c>"Long Lat"</c> is
        /// swapped); the third coordinate (height) of a 3-D position is read and ignored; any other extra token is an error.
        /// </summary>
        public static Result<Wgs84Coordinate> ParseSinglePoint(string? posText, GmlCrs crs, string? contextLocation) =>
            ParseSinglePoint(posText, crs.IsLongitudeFirst, crs.Dimension, contextLocation);

        private static Result<Wgs84Coordinate> ParseSinglePoint(string? posText, bool longitudeFirst, int dimension, string? contextLocation)
        {
            if (string.IsNullOrWhiteSpace(posText))
            {
                return Result<Wgs84Coordinate>.Failure(
                    "GML-EMPTY-POS",
                    "The GML pos element is empty.",
                    ErrorCategory.DomainMapping,
                    contextLocation);
            }

            string text = posText!;
            int index = 0;
            int length = text.Length;

            if (!SkipWhitespace(text, ref index, length) ||
                !TryReadNextDouble(text, ref index, length, out double lat) ||
                !SkipWhitespace(text, ref index, length) ||
                !TryReadNextDouble(text, ref index, length, out double lon) ||
                (dimension == 3 && (!SkipWhitespace(text, ref index, length) || !TryReadNextDouble(text, ref index, length, out _))) ||
                SkipWhitespace(text, ref index, length))
            {
                return Result<Wgs84Coordinate>.Failure(
                    "GML-INVALID-POINT",
                    $"Invalid GML Point coordinate string '{posText}'. Expected exactly {dimension} numbers ('lat lon'{(dimension == 3 ? " plus height" : string.Empty)}).",
                    ErrorCategory.DomainMapping,
                    contextLocation);
            }

            return longitudeFirst
                ? Wgs84Coordinate.Create(lon, lat, contextLocation)
                : Wgs84Coordinate.Create(lat, lon, contextLocation);
        }

        private static bool SkipWhitespace(string text, ref int index, int length)
        {
            while (index < length && IsXmlWhitespace(text[index]))
            {
                index++;
            }
            return index < length;
        }

        /// <summary>XML whitespace (<c>S</c> production): space, tab, carriage return, line feed.</summary>
        internal static bool IsXmlWhitespace(char c) => c == ' ' || c == '\t' || c == '\r' || c == '\n';

        /// <summary>
        /// Reads the next whitespace-delimited IEEE-754 double from <paramref name="text"/> starting at <paramref name="index"/>.
        /// Uses correctly rounded in-place arithmetic for plain decimal numbers (<c>[+-]?\d+(\.\d+)?</c>, at most 15
        /// significant digits) and falls back to invariant <c>double.TryParse</c> for any other token (exponent notation,
        /// more digits), which allocates a substring on <c>netstandard2.0</c> only.
        /// </summary>
        internal static bool TryReadNextDouble(string text, ref int index, int length, out double value)
        {
            value = 0.0;
            if (!SkipWhitespace(text, ref index, length))
            {
                return false;
            }

            int tokenStart = index;
            bool isNegative = false;
            char c = text[index];
            if (c == '-')
            {
                isNegative = true;
                index++;
            }
            else if (c == '+')
            {
                index++;
            }

            long integerPart = 0;
            int intDigits = 0;
            while (index < length)
            {
                c = text[index];
                if (c >= '0' && c <= '9')
                {
                    integerPart = (integerPart * 10L) + (c - '0');
                    intDigits++;
                    index++;
                }
                else
                {
                    break;
                }
            }

            long fractionPart = 0;
            int fractionDigits = 0;
            if (index < length && text[index] == '.')
            {
                index++;
                while (index < length)
                {
                    c = text[index];
                    if (c >= '0' && c <= '9')
                    {
                        if (fractionDigits <= MaxFastPathDigits)
                        {
                            fractionPart = (fractionPart * 10L) + (c - '0');
                        }

                        fractionDigits++;
                        index++;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            // If scientific notation or oversized integer part is encountered, advance to token end and use invariant TryParse
            if ((index < length && !IsXmlWhitespace(text[index])) ||
                intDigits + fractionDigits > MaxFastPathDigits ||
                (intDigits == 0 && fractionDigits == 0))
            {
                while (index < length && !IsXmlWhitespace(text[index]))
                {
                    index++;
                }
                // Non-finite tokens (NaN, Infinity, overflowing exponents) are rejected: they are not coordinates.
#if NETSTANDARD2_1_OR_GREATER
                return double.TryParse(
                    text.AsSpan(tokenStart, index - tokenStart),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value) && !double.IsNaN(value) && !double.IsInfinity(value);
#else
                string fallbackToken = text.Substring(tokenStart, index - tokenStart);
                return double.TryParse(fallbackToken, NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
                       !double.IsNaN(value) && !double.IsInfinity(value);
#endif
            }

            // Exact significand (< 10^15 < 2^53) divided by an exact power of ten: one correctly rounded operation.
            long significand = (integerPart * (long)PowersOfTen[fractionDigits]) + fractionPart;
            double result = fractionDigits == 0 ? significand : significand / PowersOfTen[fractionDigits];

            value = isNegative ? -result : result;
            return true;
        }
    }
}
