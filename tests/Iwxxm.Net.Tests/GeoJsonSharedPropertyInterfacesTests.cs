using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// <see cref="IGeoJsonReportProperties"/> and <see cref="IGeoJsonValidityProperties"/> are implemented by exactly the properties DTOs that
    /// declare their members, with the same types, so a consumer can read the header and the validity period without a switch over the DTOs.
    /// </summary>
    public sealed class GeoJsonSharedPropertyInterfacesTests
    {
        private static readonly (string Name, Type Type)[] ReportMembers =
        {
            ("ReportId", typeof(string)), ("ReportType", typeof(string)), ("IssueTimeUtc", typeof(DateTimeOffset)), ("BulletinIdentifier", typeof(string)),
        };

        private static readonly (string Name, Type Type)[] ValidityMembers =
        {
            ("ValidFromUtc", typeof(DateTimeOffset?)), ("ValidUntilUtc", typeof(DateTimeOffset?)),
        };

        private static bool Declares(Type dto, (string Name, Type Type) member)
        {
            PropertyInfo? property = dto.GetProperty(member.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            return property != null && property.PropertyType == member.Type;
        }

        public static IEnumerable<object[]> Dtos() => GeoJsonPropertyTypes.All.Values.Select(type => new object[] { type });

        [Fact]
        public void TheInterfacesDeclareExactlyTheExpectedMembers()
        {
            Assert.Equal(ReportMembers.Select(m => m.Name).OrderBy(n => n), typeof(IGeoJsonReportProperties).GetProperties().Select(p => p.Name).OrderBy(n => n));
            Assert.Equal(ValidityMembers.Select(m => m.Name).OrderBy(n => n), typeof(IGeoJsonValidityProperties).GetProperties().Select(p => p.Name).OrderBy(n => n));
        }

        [Theory]
        [MemberData(nameof(Dtos))]
        public void EveryDtoImplementsTheInterfaceOfTheMembersItDeclaresAndNoOther(Type dto)
        {
            Assert.Equal(ReportMembers.All(m => Declares(dto, m)), typeof(IGeoJsonReportProperties).IsAssignableFrom(dto));
            Assert.Equal(ValidityMembers.All(m => Declares(dto, m)), typeof(IGeoJsonValidityProperties).IsAssignableFrom(dto));
        }

        [Fact]
        public void EveryFeatureDtoIsAReportAndTheMetadataAndUnknownDtosAreNot()
        {
            Assert.All(GeoJsonPropertyTypes.All.Values, dto => Assert.True(typeof(IGeoJsonReportProperties).IsAssignableFrom(dto), dto.Name));
            foreach (Type other in new[] { typeof(MetadataProperties), typeof(SigwxReportMetadata), typeof(UnknownGeoJsonProperties) })
            {
                Assert.False(typeof(IGeoJsonReportProperties).IsAssignableFrom(other), other.Name);
                Assert.False(typeof(IGeoJsonValidityProperties).IsAssignableFrom(other), other.Name);
            }
        }

        [Fact]
        public void TheInterfacesReadTheSameValuesAsTheDeclaredMembers()
        {
            var issued = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
            var dto = new SigmetEvolvingVolumeProperties { ReportId = "r1", ReportType = "SIGMET", IssueTimeUtc = issued, BulletinIdentifier = "b", ValidFromUtc = issued, ValidUntilUtc = issued.AddHours(4) };
            var report = (IGeoJsonReportProperties)dto;
            var validity = (IGeoJsonValidityProperties)dto;
            Assert.Equal(("r1", "SIGMET", issued, "b"), (report.ReportId, report.ReportType, report.IssueTimeUtc, report.BulletinIdentifier));
            Assert.Equal((issued, issued.AddHours(4)), (validity.ValidFromUtc, validity.ValidUntilUtc));
        }
    }
}
