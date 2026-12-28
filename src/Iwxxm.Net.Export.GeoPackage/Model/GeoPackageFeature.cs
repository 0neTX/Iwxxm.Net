using System;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Export.GeoPackage.Model
{
    /// <summary>
    /// A GeoJSON feature of the exported document together with the values of the fixed columns of a feature table.
    /// </summary>
    /// <remarks>
    /// <para>The fixed-column values are read from the typed properties of the feature: <c>featureType</c> from the
    /// properties DTO (<see cref="GeoJsonFeatureDto.GetFeatureType"/>), the report identity from
    /// <see cref="IGeoJsonReportProperties"/> and the validity period from <see cref="IGeoJsonValidityProperties"/>, so
    /// the table and the <c>properties</c> JSON can never disagree. A value the properties DTO does not carry (a feature
    /// without that interface, an unknown feature type, a validity bound the report does not state) is <c>null</c>. The
    /// feature id is the feature id as the GeoJSON writer sees it: an empty or white-space id is <c>null</c>.</para>
    /// </remarks>
    internal sealed class GeoPackageFeature
    {
        public GeoPackageFeature(GeoJsonFeatureDto feature, GeoPackageGeometry? geometry)
        {
            Feature = feature ?? throw new ArgumentNullException(nameof(feature));
            Geometry = geometry;
            FeatureId = string.IsNullOrWhiteSpace(feature.Id) ? null : feature.Id;

            GeoJsonFeatureType featureType = feature.GetFeatureType();
            FeatureType = featureType == GeoJsonFeatureType.Unknown ? null : GeoJsonFeatureTypes.ToName(featureType);

            if (feature.Properties is IGeoJsonReportProperties report)
            {
                ReportId = report.ReportId;
                ReportType = report.ReportType;
                BulletinIdentifier = report.BulletinIdentifier;
                IssueTime = report.IssueTimeUtc;
            }

            if (feature.Properties is IGeoJsonValidityProperties validity)
            {
                ValidFrom = validity.ValidFromUtc;
                ValidUntil = validity.ValidUntilUtc;
            }
        }

        /// <summary>The typed GeoJSON feature the values were read from. Only its properties are used; the geometry to write is <see cref="Geometry"/>.</summary>
        internal GeoJsonFeatureDto Feature { get; }

        /// <summary>The same feature with another geometry (a test builds a feature the encoder rejects this way).</summary>
        internal GeoPackageFeature WithGeometry(GeoPackageGeometry? geometry) => new GeoPackageFeature(Feature, geometry);

        /// <summary>
        /// The one geometry to write, as the GeoPackage stores it (see <see cref="GeoPackageGeometry"/>), or <c>null</c>
        /// for a feature without geometry (it is written to the attributes table). It is derived from the geometry of
        /// the GeoJSON feature, which is not otherwise exposed.
        /// </summary>
        public GeoPackageGeometry? Geometry { get; }

        /// <summary>The feature id, or <c>null</c> when the GeoJSON feature carries none.</summary>
        public string? FeatureId { get; }

        /// <summary>The <c>featureType</c> property (for example <c>METAR_OBSERVATION</c>), or <c>null</c> when absent.</summary>
        public string? FeatureType { get; }

        /// <summary>The <c>reportId</c> property, or <c>null</c> when absent.</summary>
        public string? ReportId { get; }

        /// <summary>The <c>reportType</c> property (the name of the report type), or <c>null</c> when absent.</summary>
        public string? ReportType { get; }

        /// <summary>The <c>bulletinIdentifier</c> property, or <c>null</c> for a feature of a standalone report.</summary>
        public string? BulletinIdentifier { get; }

        /// <summary>The <c>issueTimeUtc</c> property, or <c>null</c> when the feature has no report properties.</summary>
        public DateTimeOffset? IssueTime { get; }

        /// <summary>The <c>validFromUtc</c> property, or <c>null</c> when the feature does not carry one (a report that does not state the bound).</summary>
        public DateTimeOffset? ValidFrom { get; }

        /// <summary>The <c>validUntilUtc</c> property, or <c>null</c> when the feature does not carry one.</summary>
        public DateTimeOffset? ValidUntil { get; }

        /// <summary>The typed properties of the feature.</summary>
        public IGeoJsonProperties Properties => Feature.Properties;
    }
}
