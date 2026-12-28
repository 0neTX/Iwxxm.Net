using System;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The validity period that some typed features carry in their <c>properties</c>. It lets a consumer read the period of any
    /// such feature without a <c>switch</c> over the properties DTOs of the feature types. Only the DTOs that declare
    /// <c>validFromUtc</c> and <c>validUntilUtc</c> implement it; either bound is <c>null</c> when the report does not give it.
    /// </summary>
    public interface IGeoJsonValidityProperties
    {
        /// <summary>The start of the validity period, in UTC, as written to <c>validFromUtc</c>, or <c>null</c> when absent.</summary>
        DateTimeOffset? ValidFromUtc { get; }

        /// <summary>The end of the validity period, in UTC, as written to <c>validUntilUtc</c>, or <c>null</c> when absent.</summary>
        DateTimeOffset? ValidUntilUtc { get; }
    }
}
