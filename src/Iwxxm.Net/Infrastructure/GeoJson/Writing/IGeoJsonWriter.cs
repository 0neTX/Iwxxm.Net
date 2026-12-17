using System;
using System.Collections.Generic;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Writing
{
    /// <summary>
    /// The primitives the GeoJSON collection writer uses to emit a document. <see cref="Rfc8259JsonWriter"/> is the writer
    /// in production; <c>Utf8GeoJsonWriter</c> implements the same contract over <c>System.Text.Json.Utf8JsonWriter</c>, so
    /// that the two can be compared on the same documents before one replaces the other.
    /// </summary>
    internal interface IGeoJsonWriter
    {
        void BeginObject();

        void EndObject();

        void BeginArray();

        void EndArray();

        void BeginInlineArray();

        void WriteInlineNumber(double value);

        void EndInlineArray();

        void WritePropertyName(string name);

        void WriteProperty(string name, string? value);

        void WriteProperty(string name, int value);

        void WriteProperty(string name, double value);

        void WriteProperty(string name, bool value);

        void WriteNullValue();

        void WriteDynamicProperty(string name, object value);

        void WritePosition(GeoJsonPosition position);

        void WritePositionSequence(IReadOnlyList<GeoJsonPosition> positions);

        void WritePositionSequenceElement(IReadOnlyList<GeoJsonPosition> positions);

        void BeginArrayElement();

        /// <summary>Ends the document: flushes whatever the writer buffers into the output. Called once, after the last primitive.</summary>
        void Complete();
    }
}
