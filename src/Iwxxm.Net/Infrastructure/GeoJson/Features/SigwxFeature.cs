using System;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>
    /// A feature of a WAFS significant weather (SIGWX) chart, typed. It carries the same information as the GeoJSON feature
    /// of the same <see cref="Id"/>: the common report properties and the validity period, plus the values of its
    /// <see cref="FeatureType"/>, in the domain's own types (vertical limits, speeds, coordinates, code-list values).
    /// </summary>
    internal abstract class SigwxFeature
    {
        /// <summary>Creates the common part of a SIGWX feature.</summary>
        /// <param name="id">The identifier of the feature (the GeoJSON <c>id</c>).</param>
        /// <param name="reportId">The identifier of the chart the feature belongs to.</param>
        /// <param name="issueTimeUtc">The issue time of the chart.</param>
        /// <param name="validFromUtc">The start of the validity period of the chart.</param>
        /// <param name="validUntilUtc">The end of the validity period of the chart.</param>
        /// <param name="bulletinIdentifier">The bulletin the chart was published in, or <c>null</c> when none was given.</param>
        protected SigwxFeature(
            string id,
            string reportId,
            DateTimeOffset issueTimeUtc,
            DateTimeOffset validFromUtc,
            DateTimeOffset validUntilUtc,
            string? bulletinIdentifier)
        {
            Id = id;
            ReportId = reportId;
            IssueTimeUtc = issueTimeUtc;
            ValidFromUtc = validFromUtc;
            ValidUntilUtc = validUntilUtc;
            BulletinIdentifier = bulletinIdentifier;
        }

        /// <summary>The identifier of the feature (the GeoJSON <c>id</c>).</summary>
        public string Id { get; }

        /// <summary>The <c>featureType</c> of the feature, as the GeoJSON output names it (for example <c>JETSTREAM</c>).</summary>
        public abstract string FeatureType { get; }

        /// <summary>The identifier of the chart the feature belongs to.</summary>
        public string ReportId { get; }

        /// <summary>The issue time of the chart.</summary>
        public DateTimeOffset IssueTimeUtc { get; }

        /// <summary>The start of the validity period of the chart.</summary>
        public DateTimeOffset ValidFromUtc { get; }

        /// <summary>The end of the validity period of the chart.</summary>
        public DateTimeOffset ValidUntilUtc { get; }

        /// <summary>The bulletin the chart was published in, or <c>null</c> when none was given.</summary>
        public string? BulletinIdentifier { get; }
    }
}
