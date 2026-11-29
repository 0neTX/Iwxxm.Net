using System;
using System.Collections.Generic;
using System.Threading;
using Iwxxm.Net.Export.GeoPackage.Model;
using Microsoft.Data.Sqlite;

namespace Iwxxm.Net.Export.GeoPackage
{
    /// <summary>
    /// Creates the typed views (see <see cref="GeoPackageViewRegistry"/>) of the features that the data tables hold, and registers each
    /// one as a feature layer in <c>gpkg_contents</c> and <c>gpkg_geometry_columns</c>.
    /// </summary>
    /// <remarks>
    /// <para>A view is created only when the document has features of its feature types, after the data tables, and the base tables
    /// are not touched. A view is registered like the table it selects from (<c>features</c>, WGS 84, the geometry type of the table, 2D),
    /// with the same <c>last_change</c>, but its extent is the plain minimum and maximum of the geometries of the view's own rows, not a copy
    /// of the extent of the table. The GeoPackage standard lets a feature layer be a view (Requirements 14, 18, 24 and 150 of 1.3.1 and
    /// 1.4: the first column is an <c>INTEGER</c> with unique values, here the <c>fid</c> of the base table); the row in
    /// <c>gpkg_geometry_columns</c> goes beyond what Requirement 22 says (a "data table") and is read by GDAL and QGIS.</para>
    /// <para>The views use the JSON functions of SQLite (<c>json_extract</c>): a reader whose SQLite lacks them cannot read the views and may
    /// refuse the whole file (not tested). The text in the SQL is only constants of the registry; the document never reaches it.</para>
    /// </remarks>
    internal static class GeoPackageViews
    {
        /// <summary>Writes the views for <paramref name="model"/> inside <paramref name="transaction"/>. The base tables must exist and be registered.</summary>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled; checked before every feature that is counted.</exception>
        public static void Write(SqliteTransaction transaction, GeoPackageDocumentModel model, GeoPackageWriteOptions options, CancellationToken cancellationToken)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            string lastChange = GeoPackageDateTime.Format(options.LastChange);

            // The features of every (geometry table, feature type) pair, in document order.
            var byKey = new Dictionary<string, List<GeoPackageFeature>>(StringComparer.Ordinal);
            foreach (GeoPackageFeature feature in model.Features)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (feature.Geometry == null || feature.FeatureType == null)
                    continue;

                string key = KeyOf(GeoPackageDataTables.TableFor(feature.Geometry.Kind), feature.FeatureType);
                if (!byKey.TryGetValue(key, out List<GeoPackageFeature>? list))
                    byKey[key] = list = new List<GeoPackageFeature>();
                list.Add(feature);
            }

            foreach (GeoPackageViewDefinition view in GeoPackageViewRegistry.Views)
            {
                var extent = new GeoPackageDataTables.ExtentBuilder();
                int rows = 0;
                foreach (string featureType in view.FeatureTypes)
                {
                    if (!byKey.TryGetValue(KeyOf(view.BaseTable, featureType), out List<GeoPackageFeature>? features))
                        continue;

                    foreach (GeoPackageFeature feature in features)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        extent.Include(feature.Geometry!.Envelope());
                        rows++;
                    }
                }

                // Like a geometry table with no rows, a view with no rows is not created.
                if (rows == 0)
                    continue;

                GeoPackageSqlite.Execute(transaction, view.CreateSql);
                GeoPackageSchema.AddContents(transaction, view.Name, GeoPackageSchema.FeaturesDataType, view.Description, lastChange, extent.Result, GeoPackageSchema.Wgs84SrsId);
                GeoPackageSchema.AddGeometryColumn(transaction, view.Name, GeoPackageDataTables.GeometryColumn, view.GeometryType);
            }
        }

        private static string KeyOf(string table, string featureType) => table + "/" + featureType;
    }
}
