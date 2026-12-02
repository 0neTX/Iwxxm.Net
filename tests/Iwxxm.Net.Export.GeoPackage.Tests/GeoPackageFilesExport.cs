using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Iwxxm.Net.Export.GeoPackage.Model;
using Xunit;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The input of <c>tools/validate-geopackage-file.sh</c>. It does nothing (and passes) unless the environment variable
    /// <c>IWXXM_GPKG_FILES_DIR</c> names a directory: then it writes one GeoPackage file per sample there, with the default content
    /// (the schema extension and the typed views), plus two GeoPackage 1.3 files (<c>*.v13.gpkg</c>, one with views) and files named after what they leave
    /// out: <c>*.plain.gpkg</c> (three samples, <see cref="GeoPackageContent.None"/>: no schema extension and no views),
    /// <c>*.schema.gpkg</c> (<see cref="GeoPackageContent.SchemaExtension"/> only: no views) and <c>*.views.gpkg</c>
    /// (<see cref="GeoPackageContent.TypedViews"/> only: no schema extension). It also writes <c>expected.tsv</c>, one line
    /// per table with the columns <c>file</c>, <c>table</c>, <c>row count</c> and the extent <c>minx maxx miny maxy</c> (<c>-</c> for a table without extent),
    /// and <c>views.tsv</c>, one line per view with the columns <c>file</c>, <c>view</c>, <c>base table</c>, <c>geometry type</c>,
    /// <c>feature types</c> (comma separated), <c>row count</c>, <c>extent</c> and the typed columns as <c>name:kind:key</c> (semicolon
    /// separated; the key is the properties key a column reads, <c>-</c> for none; a normalised column (<c>kt</c>, <c>fl</c>, <c>m</c>) has the key of the value and
    /// the key of its unit, joined with <c>|</c>). No GDAL is involved here.
    /// </summary>
    public sealed class GeoPackageFilesExport
    {
        internal const string DirectoryVariable = "IWXXM_GPKG_FILES_DIR";

        private static readonly DateTimeOffset LastChange = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        [Fact]
        public void WriteFiles_WhenAskedByTheValidationScript()
        {
            string? directory = Environment.GetEnvironmentVariable(DirectoryVariable);
            if (string.IsNullOrEmpty(directory))
                return;

            Directory.CreateDirectory(directory);
            var lines = new StringBuilder();
            var views = new StringBuilder();

            foreach (string path in SampleFiles.AllPaths())
                WriteSample(directory, lines, views, path, Path.GetFileNameWithoutExtension(path) + ".gpkg", GeoPackageVersion.Version14);

            WriteSample(directory, lines, views, SampleFiles.PathOf("metar-NIL-collect.xml"), "metar-NIL-collect.v13.gpkg", GeoPackageVersion.Version13);
            WriteSample(directory, lines, views, SampleFiles.PathOf("sigmet-A6-2-TC.xml"), "sigmet-A6-2-TC.v13.gpkg", GeoPackageVersion.Version13);

            // Without the schema extension and without views (validate-geopackage-file.py reads the .plain.gpkg suffix): a bulletin,
            // a SIGMET with polygons and the small SIGWX sample with lines and polygons.
            WriteSample(directory, lines, views, SampleFiles.PathOf("metar-NIL-collect.xml"), "metar-NIL-collect.plain.gpkg", GeoPackageVersion.Version14, GeoPackageContent.None);
            WriteSample(directory, lines, views, SampleFiles.PathOf("sigmet-A6-2-TC.xml"), "sigmet-A6-2-TC.plain.gpkg", GeoPackageVersion.Version14, GeoPackageContent.None);
            WriteSample(directory, lines, views, SampleFiles.ExtraPathOf("sigwx-swh-2025-2.xml"), "sigwx-swh-2025-2.plain.gpkg", GeoPackageVersion.Version14, GeoPackageContent.None);

            // With the schema extension but without views (.schema.gpkg), and with the views but without the extension (.views.gpkg).
            WriteSample(directory, lines, views, SampleFiles.ExtraPathOf("sigwx-swh-2025-2.xml"), "sigwx-swh-2025-2.schema.gpkg", GeoPackageVersion.Version14, GeoPackageContent.SchemaExtension);
            WriteSample(directory, lines, views, SampleFiles.PathOf("sigmet-A6-2-TC.xml"), "sigmet-A6-2-TC.views.gpkg", GeoPackageVersion.Version14, GeoPackageContent.TypedViews);

            File.WriteAllText(Path.Combine(directory, "expected.tsv"), lines.ToString(), new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(directory, "views.tsv"), views.ToString(), new UTF8Encoding(false));
        }

        private static void WriteSample(string directory, StringBuilder lines, StringBuilder views, string samplePath, string fileName, GeoPackageVersion version, GeoPackageContent content = GeoPackageContentExtensions.Default)
        {
            var result = IwxxmParser.ParseFile(samplePath);
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(result.Value);
            GeoPackageWriter.Write(Path.Combine(directory, fileName), model, new GeoPackageWriteOptions(LastChange, version, content));

            foreach (var group in model.Features.Where(f => f.Geometry != null).GroupBy(f => GeoPackageDataTables.TableFor(f.Geometry!.Kind)).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                GeoPackageEnvelope[] envelopes = group.Select(f => f.Geometry!.Envelope()!.Value).ToArray();
                string extent = string.Join(" ", new[] { envelopes.Min(e => e.MinX), envelopes.Max(e => e.MaxX), envelopes.Min(e => e.MinY), envelopes.Max(e => e.MaxY) }
                    .Select(v => v.ToString("R", CultureInfo.InvariantCulture)));
                Add(lines, fileName, group.Key, group.Count(), extent);
            }

            Add(lines, fileName, GeoPackageDataTables.AttributesTable, model.Features.Count(f => f.Geometry == null), "-");
            Add(lines, fileName, GeoPackageDataTables.ReportsTable, model.Reports.Count, "-");
            // The rows the writer puts in the metadata table, whatever their keys are.
            Add(lines, fileName, GeoPackageDataTables.MetadataTable, GeoPackageDataTables.MetadataEntries(model, new GeoPackageWriteOptions(LastChange, version)).Count, "-");

            if ((content & GeoPackageContent.TypedViews) != 0)
                AddViews(views, fileName, model);
        }

        // The views a document must have, from the model and the registry (the file is not read): rows, extent and typed columns.
        private static void AddViews(StringBuilder views, string fileName, GeoPackageDocumentModel model)
        {
            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                GeoPackageFeature[] rows = model.Features
                    .Where(f => f.Geometry != null && GeoPackageDataTables.TableFor(f.Geometry.Kind) == view.BaseTable && view.FeatureTypes.Contains(f.FeatureType!))
                    .ToArray();
                if (rows.Length == 0)
                    continue;

                GeoPackageEnvelope[] envelopes = rows.Select(f => f.Geometry!.Envelope()!.Value).ToArray();
                string extent = string.Join(" ", new[] { envelopes.Min(e => e.MinX), envelopes.Max(e => e.MaxX), envelopes.Min(e => e.MinY), envelopes.Max(e => e.MaxY) }
                    .Select(v => v.ToString("R", CultureInfo.InvariantCulture)));
                string columns = string.Join(";", view.Columns.Select(c => c.Name + ":" + KindOf(c) + ":" + (c.Keys.Count == 0 ? "-" : string.Join("|", c.Keys))));

                views.Append(fileName).Append('\t').Append(view.Name).Append('\t').Append(view.BaseTable).Append('\t').Append(view.GeometryType).Append('\t')
                    .Append(string.Join(",", view.FeatureTypes)).Append('\t').Append(rows.Length.ToString(CultureInfo.InvariantCulture)).Append('\t')
                    .Append(extent).Append('\t').Append(columns).Append('\n');
            }
        }

        // How the validation reads a column: a value compared with the properties JSON (text, real, integer, flag, json, instant),
        // a number of an array of it (lon, lat: the centre of a circle), or a normalised value it computes again from the reported value
        // and unit (kt, fl, m).
        private static string KindOf(GeoPackageViewColumn column)
        {
            if (column.Keys.Count == 2)
                return column.Name.Substring(column.Name.LastIndexOf('_') + 1);
            if (column.Normalisation == null)
                return column.SqlType.ToLowerInvariant();
            if (column.Normalisation.StartsWith("element", StringComparison.Ordinal))
                return column.Name == "center_lon" ? "lon" : "lat";

            return column.Normalisation.StartsWith("boolean", StringComparison.Ordinal) ? "flag"
                : column.Normalisation.StartsWith("JSON", StringComparison.Ordinal) ? "json"
                : "instant";
        }

        private static void Add(StringBuilder lines, string file, string table, int count, string extent) =>
            lines.Append(file).Append('\t').Append(table).Append('\t').Append(count.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(extent).Append('\n');
    }
}
