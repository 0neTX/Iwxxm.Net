using System;
using System.Collections.Generic;
using Iwxxm.Net.Infrastructure.Mapping.CodeLists;
using Iwxxm.Net.Reports;
using static Iwxxm.Net.Infrastructure.GeoJson.GeoJsonProperties;

namespace Iwxxm.Net.Infrastructure.GeoJson.Features
{
    /// <summary>
    /// Writes the GeoJSON <c>properties</c> of a typed SIGWX feature. The keys, their order and their values are those of
    /// <see cref="SigwxFeatureBuilder"/> (the equivalence test compares both); this is the typed-model side of the same contract.
    /// </summary>
    internal static class SigwxFeatureProperties
    {
        private const string ReportType = "SignificantWeather";

        public static List<(string Key, object? Value)> Of(SigwxFeature feature)
        {
            if (feature == null) throw new ArgumentNullException(nameof(feature));

            var props = Common(feature);
            switch (feature)
            {
                case JetStreamFeature js:
                    AddVerticalLimit(props, "coreLevel", js.CoreLevel);
                    AddSpeed(props, "maxWindSpeed", js.MaxWindSpeed);
                    break;

                case JetStreamCorePointFeature cp:
                    props.Add(("parentJetStreamId", cp.ParentJetStreamId));
                    AddVerticalLimit(props, "level", cp.Level);
                    AddSpeed(props, "windSpeed", cp.WindSpeed);
                    AddVerticalLimit(props, "lowerIsotachLevel", cp.LowerIsotachLevel);
                    AddVerticalLimit(props, "upperIsotachLevel", cp.UpperIsotachLevel);
                    break;

                case CloudFeature cloud:
                    props.Add(("cloudAmountUri", WmoCodeRegistry.CloudDistributions.ToReference(cloud.Distribution)));
                    props.Add(("distributionCode", SigwxFeatureBuilder.CodeName(cloud.Distribution)));
                    props.Add(("distributionNumericCode", WmoCodeRegistry.CloudDistributions.NumericCode(cloud.Distribution)));
                    props.Add(("cloudTypeUri", WmoCodeRegistry.CloudTypes.ToReference(cloud.CloudType)));
                    props.Add(("typeCode", SigwxFeatureBuilder.CodeName(cloud.CloudType)));
                    props.Add(("typeNumericCode", WmoCodeRegistry.CloudTypes.NumericCode(cloud.CloudType)));
                    AddVerticalLimit(props, "base", cloud.Base);
                    AddVerticalLimit(props, "top", cloud.Top);
                    break;

                case TurbulenceFeature turb:
                    props.Add(("degreeUri", WmoCodeRegistry.TurbulenceDegrees.ToReference(turb.Degree)));
                    props.Add(("degree", SigwxFeatureBuilder.CodeName(turb.Degree)));
                    props.Add(("degreeNumericCode", WmoCodeRegistry.TurbulenceDegrees.NumericCode(turb.Degree)));
                    AddVerticalLimit(props, "base", turb.Base);
                    AddVerticalLimit(props, "top", turb.Top);
                    break;

                case AirframeIcingFeature icing:
                    props.Add(("degreeUri", WmoCodeRegistry.IcingDegrees.ToReference(icing.Degree)));
                    props.Add(("degree", SigwxFeatureBuilder.CodeName(icing.Degree)));
                    props.Add(("degreeNumericCode", WmoCodeRegistry.IcingDegrees.NumericCode(icing.Degree)));
                    AddVerticalLimit(props, "base", icing.Base);
                    AddVerticalLimit(props, "top", icing.Top);
                    break;

                case TropopauseContourFeature contour:
                    props.Add(("levelModification", contour.LevelModification));
                    AddVerticalLimit(props, "level", contour.Level);
                    break;

                case TropopauseSpotHeightFeature spot:
                    props.Add(("levelModification", spot.LevelModification));
                    AddVerticalLimit(props, "level", spot.Level);
                    break;

                case VolcanoFeature volcano:
                    props.Add(("name", volcano.Name));
                    props.Add(("iavceiNumber", volcano.IavceiNumber));
                    break;

                case TropicalCycloneFeature tc:
                    props.Add(("name", tc.Name));
                    break;

                case SandstormFeature:
                    break;

                case RadiationIncidentFeature rad:
                    props.Add(("siteName", rad.SiteName));
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(feature), feature.GetType(), "Unknown SIGWX feature type.");
            }

            return props;
        }

        /// <summary>The base properties and the validity period, in the order of <see cref="GeoJsonProperties.CreateBase(IwxxmReport, string, string?, DateTimeOffset?, DateTimeOffset?)"/>.</summary>
        private static List<(string Key, object? Value)> Common(SigwxFeature feature)
        {
            var props = new List<(string Key, object? Value)>(12)
            {
                ("featureType", feature.FeatureType),
                ("reportId", feature.ReportId),
                ("reportType", ReportType),
                ("issueTimeUtc", FormatInstant(feature.IssueTimeUtc))
            };

            if (!string.IsNullOrWhiteSpace(feature.BulletinIdentifier))
            {
                props.Add(("bulletinIdentifier", feature.BulletinIdentifier));
            }

            props.Add(("validFromUtc", FormatInstant(feature.ValidFromUtc)));
            props.Add(("validUntilUtc", FormatInstant(feature.ValidUntilUtc)));
            return props;
        }
    }
}
