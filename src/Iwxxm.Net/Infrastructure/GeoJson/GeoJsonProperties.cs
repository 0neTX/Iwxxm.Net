using System;
using System.Globalization;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson
{
    /// <summary>
    /// Text forms shared by the GeoJSON builders and the CSV rows: instants, time indicators, intensity changes and nil reasons.
    /// </summary>
    internal static class GeoJsonProperties
    {
        /// <summary>Formats an instant as ISO 8601 round-trip text (<c>O</c>, invariant culture).</summary>
        public static string FormatInstant(DateTimeOffset instant) => instant.ToString("O", CultureInfo.InvariantCulture);

        /// <summary>Formats an optional instant as ISO 8601 round-trip text, or <c>null</c>.</summary>
        public static string? FormatInstant(DateTimeOffset? instant) => instant?.ToString("O", CultureInfo.InvariantCulture);

        /// <summary>Formats a time indicator as its IWXXM code (<c>OBSERVATION</c> / <c>FORECAST</c>), or <c>null</c>.</summary>
        public static string? FormatTimeIndicator(TimeIndicator? indicator) => indicator switch
        {
            TimeIndicator.Observation => "OBSERVATION",
            TimeIndicator.Forecast => "FORECAST",
            _ => null
        };

        /// <summary>Formats an intensity change as its schema token (<c>NO_CHANGE</c>, <c>WEAKEN</c>, <c>INTENSIFY</c>); <c>null</c> when not reported.</summary>
        public static string? FormatIntensityChange(IntensityChange? change) => change switch
        {
            IntensityChange.NoChange => "NO_CHANGE",
            IntensityChange.Weaken => "WEAKEN",
            IntensityChange.Intensify => "INTENSIFY",
            _ => null
        };

        /// <summary>
        /// The <c>@nilReason</c> as it was reported, for the GeoJSON output: the full reference of an official code of
        /// <c>http://codes.wmo.int/common/nil</c>, otherwise the reference as written, kept in <see cref="CodeListValue{TCode}.Notation"/>
        /// (an unlisted register code, a foreign URI or a bare token is never rewritten); <c>null</c> when no reason was reported.
        /// </summary>
        public static string? NilReasonText(CodeListValue<NilReason>? reason) =>
            reason == null ? null : reason.IsKnown ? CodeListTables.NilReasons.ToReference(reason) : reason.Notation;
    }
}
