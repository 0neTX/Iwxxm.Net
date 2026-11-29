using System;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>The optional parts of a GeoPackage that are written next to the data tables.</summary>
    /// <remarks>
    /// The data tables (<c>iwxxm_points</c>, <c>iwxxm_lines</c>, <c>iwxxm_polygons</c>, <c>iwxxm_attributes</c>,
    /// <c>iwxxm_reports</c> and <c>iwxxm_metadata</c>) and the tables every GeoPackage has are always written, and are the same
    /// whatever is selected; this enumeration only selects what is added to them. The numeric values are part of the public contract and never
    /// change. More flags (each a power of two) may be added in a later version, so code must not assume that these are the
    /// only members: test a flag with a bit mask, and do not compare a value with <see cref="SchemaExtension"/> for equality.
    /// A value with a bit that this version does not define is refused by <see cref="GeoPackageExportOptions"/>.
    /// </remarks>
    [Flags]
    public enum GeoPackageContent
    {
        /// <summary>Only the data tables: no optional part is written.</summary>
        None = 0,

        /// <summary>
        /// The <c>gpkg_schema</c> extension: the tables <c>gpkg_extensions</c>, <c>gpkg_data_columns</c> and
        /// <c>gpkg_data_column_constraints</c>, with a short name, a title and a description for every column of the data
        /// tables, and the MIME type <c>application/json</c> for the <c>properties</c> columns.
        /// </summary>
        SchemaExtension = 1,

        /// <summary>
        /// The typed views: one SQL view per group of feature types that the document has (for example
        /// <c>iwxxm_v_jetstream_symbols</c> or <c>iwxxm_v_sigmet_volumes</c>), registered as a feature layer, with a typed column for
        /// every property of the GeoJSON export (numbers as <c>REAL</c> or <c>INTEGER</c>, text, the unit as reported and, where the
        /// conversion is exact, a normalised value such as <c>wind_kt</c> or <c>level_fl</c>) and the complete <c>properties</c> JSON.
        /// The views read the JSON with SQLite's JSON functions: a reader whose SQLite lacks them cannot read the views and may refuse
        /// the whole file (not tested). The data tables are the same with and without this flag.
        /// </summary>
        TypedViews = 2,
    }

    /// <summary>The members of <see cref="GeoPackageContent"/> that this version knows.</summary>
    internal static class GeoPackageContentExtensions
    {
        /// <summary>Every flag this version defines, together.</summary>
        internal const GeoPackageContent All = GeoPackageContent.SchemaExtension | GeoPackageContent.TypedViews;

        /// <summary>The content written when none is given: the schema extension and the typed views.</summary>
        internal const GeoPackageContent Default = GeoPackageContent.SchemaExtension | GeoPackageContent.TypedViews;

        /// <summary><c>true</c> when <paramref name="content"/> sets no bit that is not a defined flag.</summary>
        internal static bool IsDefined(this GeoPackageContent content) => (content & ~All) == 0;
    }
}
