using System.Globalization;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage.Model
{
    /// <summary>
    /// One vertical bound of a SIGWX chart as the <c>iwxxm_reports</c> columns carry it. It is read from the public
    /// <c>metadata</c> object of the core GeoJSON export, so the columns hold the same values as the GeoJSON members.
    /// </summary>
    internal sealed class GeoPackageElevation
    {
        public GeoPackageElevation(double? amount, string? unit, string? reference, string? specialValue, string? nilReason, string? flightLevel)
        {
            Amount = amount;
            Unit = unit;
            Reference = reference;
            SpecialValue = specialValue;
            NilReason = nilReason;
            FlightLevel = flightLevel;
        }

        public double? Amount { get; }

        public string? Unit { get; }

        public string? Reference { get; }

        public string? SpecialValue { get; }

        public string? NilReason { get; }

        /// <summary>The flight level as written by the core (<c>FL250</c>); <c>null</c> unless the reference is standard pressure.</summary>
        public string? FlightLevel { get; }

        /// <summary>The number of <see cref="FlightLevel"/> (250 for <c>FL250</c>), or <c>null</c> when there is no flight level.</summary>
        public double? FlightLevelNumber =>
            FlightLevel != null && FlightLevel.StartsWith("FL", System.StringComparison.Ordinal)
                && int.TryParse(FlightLevel.Substring(2), NumberStyles.None, CultureInfo.InvariantCulture, out int number)
                ? number
                : (double?)null;

        /// <summary>The lower bound of a metadata object, or <c>null</c> when it states no bound at all.</summary>
        public static GeoPackageElevation? Lower(MetadataProperties m) => Of(m.LowerElevation, m.LowerElevationUom, m.LowerElevationReference, m.LowerElevationSpecialValue, m.LowerElevationNilReason, m.LowerElevationFlightLevel);

        public static GeoPackageElevation? Upper(MetadataProperties m) => Of(m.UpperElevation, m.UpperElevationUom, m.UpperElevationReference, m.UpperElevationSpecialValue, m.UpperElevationNilReason, m.UpperElevationFlightLevel);

        public static GeoPackageElevation? Lower(SigwxReportMetadata m) => Of(m.LowerElevation, m.LowerElevationUom, m.LowerElevationReference, m.LowerElevationSpecialValue, m.LowerElevationNilReason, m.LowerElevationFlightLevel);

        public static GeoPackageElevation? Upper(SigwxReportMetadata m) => Of(m.UpperElevation, m.UpperElevationUom, m.UpperElevationReference, m.UpperElevationSpecialValue, m.UpperElevationNilReason, m.UpperElevationFlightLevel);

        private static GeoPackageElevation? Of(double? amount, string? unit, string? reference, string? specialValue, string? nilReason, string? flightLevel) =>
            amount == null && unit == null && reference == null && specialValue == null && nilReason == null && flightLevel == null
                ? null
                : new GeoPackageElevation(amount, unit, reference, specialValue, nilReason, flightLevel);
    }
}
