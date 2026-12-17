using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>
    /// The GeoJSON primitives over <see cref="Utf8JsonWriter"/> (candidate replacement of <see cref="Rfc8259JsonWriter"/>).
    /// Same contract as the original: a null string property is omitted, a non-finite property number is written as
    /// <c>null</c>, a non-finite position is an error. The layout is the one of <c>Utf8JsonWriter</c>, which is what
    /// the comparison test measures.
    /// </summary>
    internal sealed class Utf8GeoJsonWriter : IGeoJsonWriter
    {
        private readonly StringBuilder _output;
        private readonly MemoryStream _buffer;
        private readonly Utf8JsonWriter _writer;

        public Utf8GeoJsonWriter(StringBuilder output, bool indented)
        {
            _output = output;
            _buffer = new MemoryStream();
            _writer = new Utf8JsonWriter(_buffer, new JsonWriterOptions
            {
                Indented = indented,
                // Property names are ASCII identifiers; string values are escaped by QuoteJson and written raw.
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }

        public void BeginObject() => _writer.WriteStartObject();

        public void EndObject() => _writer.WriteEndObject();

        public void BeginArray() => _writer.WriteStartArray();

        public void EndArray() => _writer.WriteEndArray();

        public void BeginInlineArray() => _writer.WriteStartArray();

        public void WriteInlineNumber(double value) => _writer.WriteNumberValue(FiniteOrThrow(value));

        public void EndInlineArray() => _writer.WriteEndArray();

        public void WritePropertyName(string name) => _writer.WritePropertyName(name);

        public void WriteProperty(string name, string? value)
        {
            if (value == null) return;
            _writer.WritePropertyName(name);
            _writer.WriteRawValue(QuoteJson(value), skipInputValidation: true);
        }

        public void WriteProperty(string name, int value) => _writer.WriteNumber(name, value);

        public void WriteProperty(string name, double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                _writer.WriteNull(name);
                return;
            }

            _writer.WriteNumber(name, value);
        }

        public void WriteProperty(string name, bool value) => _writer.WriteBoolean(name, value);

        public void WriteNullValue() => _writer.WriteNullValue();

        public void WriteDynamicProperty(string name, object value)
        {
            switch (value)
            {
                case string s:
                    WriteProperty(name, s);
                    break;
                case int i:
                    WriteProperty(name, i);
                    break;
                case double d:
                    WriteProperty(name, d);
                    break;
                case bool b:
                    WriteProperty(name, b);
                    break;
                case IReadOnlyList<double> numbers:
                    _writer.WritePropertyName(name);
                    _writer.WriteStartArray();
                    foreach (double n in numbers)
                    {
                        if (double.IsNaN(n) || double.IsInfinity(n)) _writer.WriteNullValue();
                        else _writer.WriteNumberValue(n);
                    }
                    _writer.WriteEndArray();
                    break;
                case IReadOnlyList<string?> strings:
                    _writer.WritePropertyName(name);
                    _writer.WriteStartArray();
                    foreach (string? s in strings)
                    {
                        if (s == null) _writer.WriteNullValue();
                        else if (NeedsNoEscaping(s)) _writer.WriteStringValue(s);
                        else _writer.WriteRawValue(QuoteJson(s), skipInputValidation: true);
                    }
                    _writer.WriteEndArray();
                    break;
                default:
                    WriteProperty(name, value.ToString());
                    break;
            }
        }

        public void WritePosition(GeoJsonPosition position)
        {
            _writer.WriteStartArray();
            _writer.WriteNumberValue(FiniteOrThrow(position.Lon));
            _writer.WriteNumberValue(FiniteOrThrow(position.Lat));
            _writer.WriteEndArray();
        }

        public void WritePositionSequence(IReadOnlyList<GeoJsonPosition> positions)
        {
            _writer.WriteStartArray();
            foreach (GeoJsonPosition p in positions)
            {
                WritePosition(p);
            }
            _writer.WriteEndArray();
        }

        public void WritePositionSequenceElement(IReadOnlyList<GeoJsonPosition> positions) => WritePositionSequence(positions);

        public void BeginArrayElement() => _writer.WriteStartArray();

        public void Complete()
        {
            _writer.Flush();
            _output.Append(Encoding.UTF8.GetString(_buffer.GetBuffer(), 0, (int)_buffer.Length));
        }

        /// <summary>
        /// Returns the JSON string literal of <paramref name="value"/> with the escaping of the original writer: the
        /// quotation mark and the reverse solidus get a backslash, the control characters and U+2028/U+2029 get a
        /// <c>\u</c> escape with four lowercase hex digits, and every other character is written as is.
        /// </summary>
        internal static string QuoteJson(string value)
        {
            var sb = new StringBuilder(value.Length + 2);
            sb.Append('"');
            foreach (char c in value)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20 || c == (char)0x2028 || c == (char)0x2029)
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            sb.Append(c);
                        }
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        /// <summary>
        /// True when <c>Utf8JsonWriter</c> writes the string exactly as <see cref="QuoteJson"/> does, so the writer's own
        /// layout (line breaks inside arrays) can be kept. Raw values do not get that layout.
        /// </summary>
        private static bool NeedsNoEscaping(string value)
        {
            foreach (char c in value)
            {
                if (c < 0x20 || c == '"' || c == '\\' || char.IsSurrogate(c) || c == (char)0x2028 || c == (char)0x2029)
                {
                    return false;
                }
            }

            return true;
        }

        private static double FiniteOrThrow(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new InvalidOperationException("RFC 8259 cannot represent the non-finite number " + value.ToString(CultureInfo.InvariantCulture) + " in a GeoJSON position.");
            return value;
        }
    }
}
