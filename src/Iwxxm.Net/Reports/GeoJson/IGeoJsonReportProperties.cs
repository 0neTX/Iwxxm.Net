using System;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The report header that every typed feature of a report carries in its <c>properties</c>: the identity of the report the
    /// feature belongs to, its type, the issue time and the bulletin that carried it. It lets a consumer read the header of any
    /// typed feature without a <c>switch</c> over the properties DTOs of the feature types.
    /// <see cref="MetadataProperties"/>, <see cref="SigwxReportMetadata"/> and <see cref="UnknownGeoJsonProperties"/> do not implement it.
    /// </summary>
    public interface IGeoJsonReportProperties
    {
        /// <summary>The identifier of the report (its <c>gml:id</c> or, when it has none, a generated one), as written to <c>reportId</c>.</summary>
        string ReportId { get; }

        /// <summary>The report type (for example <c>METAR</c> or <c>SIGMET</c>), as written to <c>reportType</c>.</summary>
        string ReportType { get; }

        /// <summary>The issue time of the report, in UTC, as written to <c>issueTimeUtc</c>.</summary>
        DateTimeOffset IssueTimeUtc { get; }

        /// <summary>The identifier of the bulletin that carried the report, or <c>null</c> when it is not known.</summary>
        string? BulletinIdentifier { get; }
    }
}
