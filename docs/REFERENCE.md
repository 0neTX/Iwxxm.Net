# Iwxxm.Net reference

The companion to the [guide](GUIDE.md): the guide teaches, this page looks things up. It holds one example per product family, the GeoPackage table layout, the composition root and its ports, the full error-code table, the value-object catalogue and the namespace map.

Every C# snippet is compiled against the packaged library. As in the guide, paths such as `samples/metar-A3-1.xml` refer to the official example messages copied next to your project (see [Before you start](GUIDE.md#1-before-you-start)).

**Contents**

1. [One example per product family](#one-example-per-product-family)
2. [GeoJSON export in detail](#geojson-export-in-detail)
3. [GeoPackage tables and columns](#geopackage-tables-and-columns)
4. [Composition root and dependency injection](#composition-root-and-dependency-injection)
5. [Official WMO Schematron](#official-wmo-schematron)
6. [Error codes](#error-codes)
7. [Domain value objects and spatial primitives](#domain-value-objects-and-spatial-primitives)
8. [Namespaces and layers](#namespaces-and-layers)

---

## One example per product family

### METAR and SPECI

`AerodromeObservation` is the common base of `Metar` and `Speci`.

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

// ParseFileAs<Metar> or ParseFileAs<Speci> for a specific kind; AerodromeObservation accepts both.
Result<AerodromeObservation> metarResult =
    IwxxmParser.ParseFileAs<AerodromeObservation>("samples/metar-A3-1.xml");

if (metarResult.IsFailure)
{
    return;
}

AerodromeObservation metar = metarResult.Value;

Console.WriteLine($"Report ID       : {metar.Id}");
Console.WriteLine($"Type            : {metar.ReportType}");
Console.WriteLine($"Aerodrome       : {metar.AerodromeDesignator} ({metar.AerodromeName})");
Console.WriteLine($"ARP coordinate  : {metar.AerodromePosition}");
Console.WriteLine($"Observation UTC : {metar.ObservationTimeUtc:O}"); // null when given only by an unresolved xlink:href
Console.WriteLine($"Status / usage  : {metar.ReportStatus} / {metar.PermissibleUsage}");
Console.WriteLine($"Automated (AUTO): {metar.IsAutomatedStation}");
Console.WriteLine($"CAVOK           : {metar.CloudAndVisibilityOk}");
Console.WriteLine($"Temperature     : {metar.AirTemperatureCelsius} C (dew point {metar.DewpointTemperatureCelsius} C)");
Console.WriteLine($"Altimeter (QNH) : {metar.QnhHpa} hPa");
Console.WriteLine($"Visibility      : {metar.PrevailingVisibilityMeters} m");

if (metar.SurfaceWind != null)
{
    // Speeds keep the reported unit (m/s or [kn_i]); convert explicitly when a fixed unit is needed.
    Console.WriteLine($"Surface wind    : {metar.SurfaceWind.MeanDirectionDegrees} deg at {metar.SurfaceWind.MeanSpeed} " +
                      $"({metar.SurfaceWind.MeanSpeed?.ToKnots():F0} kt, gust: {metar.SurfaceWind.GustSpeed?.ToString() ?? "none"}, " +
                      $"variable: {metar.SurfaceWind.IsVariableDirection})");
}

foreach (RunwayVisualRange rvr in metar.RunwayVisualRanges)
{
    Console.WriteLine($"RVR runway {rvr.RunwayDesignator}: {rvr.MeanRvrMeters} m (tendency: {rvr.PastTendency})");
}

foreach (AerodromeWeather weather in metar.PresentWeather)
{
    Console.WriteLine($"Present weather : {weather.Notation} (official code: {weather.IsKnown})");
}

foreach (AerodromeCloudLayer layer in metar.CloudLayers)
{
    // Amount and CloudType are code-list values; Base keeps the reported unit, e.g. "1000 [ft_i]".
    Console.WriteLine($"Cloud layer     : amount {layer.Amount?.Code}, base {layer.Base} ({layer.Base?.ToMeters():F0} m), type {layer.CloudType?.Code}");
}

foreach (AerodromeForecastGroup trend in metar.TrendForecasts)
{
    Console.WriteLine($"TREND ({trend.ChangeIndicator}): visibility {trend.PrevailingVisibilityMeters} m");
}
```
```output
Report ID       : uuid.510df5de-fefb-4406-bafd-faab35333ec0
Type            : Metar
Aerodrome       : YUDO (DONLON/INTERNATIONAL)
...
Altimeter (QNH) : 1018 hPa
Visibility      : 600 m
...
```

### TAF

Base forecast, `BECOMING`, `TEMPORARY_FLUCTUATIONS`, `FROM`, and the cancel and NIL shapes. A fully worked TAF, including the temperature groups, is in the [guide](GUIDE.md#a-taf-base-forecast-change-groups-tx-and-tn).

```csharp
using System;
using System.Linq;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Result<Taf> tafResult = IwxxmParser.ParseFileAs<Taf>("samples/taf-A5-1.xml");

if (tafResult.IsFailure)
{
    return;
}

Taf taf = tafResult.Value;

Console.WriteLine($"TAF for {taf.AerodromeDesignator} ({taf.ValidFromUtc:O} -> {taf.ValidUntilUtc:O})");
Console.WriteLine($"Status: {taf.ReportStatus}, IsCancelReport: {taf.IsCancelReport}, IsNil: {taf.IsNilForecast}");

if (taf.BaseForecast != null)
{
    Console.WriteLine($"Base visibility : {taf.BaseForecast.PrevailingVisibilityMeters} m");
    Console.WriteLine($"Base wind       : {taf.BaseForecast.SurfaceWind?.MeanDirectionDegrees} deg / {taf.BaseForecast.SurfaceWind?.MeanSpeed}");
}

foreach (AerodromeForecastGroup change in taf.ChangeForecasts)
{
    Console.WriteLine($"Change [{change.ChangeIndicator}] ({change.ValidFromUtc:HH:mm}Z - {change.ValidUntilUtc:HH:mm}Z): " +
                      $"vis={change.PrevailingVisibilityMeters} m, weather={string.Join(", ", change.Weather.Select(w => w.Notation))}");
}
```
```output
TAF for YUDO (2012-08-16T00:00:00.0000000+00:00 -> 2012-08-16T18:00:00.0000000+00:00)
Status: Normal, IsCancelReport: False, IsNil: False
...
```

### SIGMET, volcanic ash and tropical cyclone SIGMET, AIRMET

`Sigmet` unifies `SIGMET`, `VolcanicAshSIGMET` and `TropicalCycloneSIGMET`; `ReportType` keeps the variant. A walk-through with circles and cancellations is in the [guide](GUIDE.md#13-worked-example-sigmet).

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Sigmet sigmet = IwxxmParser.ParseFileAs<Sigmet>("samples/sigmet-VA-EGGX.xml").Value;

Console.WriteLine($"SIGMET variant  : {sigmet.ReportType}");
Console.WriteLine($"ATS unit / MWO  : {sigmet.AtsUnitDesignator} ({sigmet.AtsUnitName}) / MWO {sigmet.MwoDesignator}");
Console.WriteLine($"FIR             : {sigmet.FirDesignator} ({sigmet.FirName})");
Console.WriteLine($"Sequence number : {sigmet.SequenceNumber}");
Console.WriteLine($"Validity        : {sigmet.ValidFromUtc:O} to {sigmet.ValidUntilUtc:O}");
if (sigmet.PermissibleUsage == PermissibleUsage.NonOperational)
{
    Console.WriteLine($"NON-OPERATIONAL ({sigmet.PermissibleUsageReason}): {sigmet.PermissibleUsageSupplementary}");
}
Console.WriteLine($"Phenomenon      : {sigmet.Phenomenon?.Code} ({sigmet.Phenomenon?.Notation})");

if (sigmet.EruptingVolcano != null)
{
    Console.WriteLine($"Erupting volcano: {sigmet.EruptingVolcano.Name} at {sigmet.EruptingVolcano.Position}");
}

foreach (EnRoutePhenomenonVolume volume in sigmet.EvolvingConditions)
{
    Console.WriteLine($"Evolving volume {volume.Id}:");
    // VerticalLimit keeps value, unit and reference: "FL250 STD", "15000 M MSL", "GND SFC", "NIL(unknown)".
    Console.WriteLine($"  vertical extent : {volume.LowerLimit?.ToString() ?? "(not reported)"} to {volume.UpperLimit}");
    Console.WriteLine($"  upper as FL     : {volume.UpperLimit?.AsFlightLevel()?.ToString() ?? "n/a (not an STD flight level)"}");
    Console.WriteLine($"  intensity change: {volume.IntensityChange}");
    Console.WriteLine($"  motion          : {volume.DirectionOfMotionDegrees} deg at {volume.SpeedOfMotion}");
    Console.WriteLine($"  time context    : {volume.TimeIndicator} at {volume.PhenomenonTimeUtc:O}");
    // The area is a closed union: GeoPolygon or GeoCircle ("WI 250NM OF TC CENTRE").
    string area = volume.Area?.Match(
        polygon => $"polygon, {polygon.ExteriorRing.Count} vertices",
        circle => $"circle, {circle.Radius.Amount} {circle.Radius.UnitOfMeasure} around {circle.Centre}") ?? "(none)";
    Console.WriteLine($"  area            : {area}");
}

foreach (EnRoutePhenomenonVolume forecast in sigmet.ForecastPositions)
{
    int vertices = forecast.Area is GeoPolygon polygon ? polygon.ExteriorRing.Count : 0;
    Console.WriteLine($"Forecast volume {forecast.Id}: {vertices} vertices at {forecast.PhenomenonTimeUtc:O}");
}
```
```output
SIGMET variant  : VolcanicAshSigmet
ATS unit / MWO  : EGGX (SHANWICK OCEANIC AREA CONTROL CENTRE) / MWO EGRR
...
Phenomenon      : VolcanicAsh (VA)
...
```

An AIRMET cancellation is distinguishable and never describes an active hazard; the AIRMET-specific conditions (cloud base and top, surface visibility, surface wind) sit next to the shared volume and are `null` when the message does not carry them:

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Airmet airmet = IwxxmParser.ParseFileAs<Airmet>("samples/airmet-A6-1a-TS.xml").Value;

Console.WriteLine($"AIRMET #{airmet.SequenceNumber} for {airmet.FirDesignator}, {airmet.Phenomenon?.Code} ({airmet.Phenomenon?.Notation})");
Console.WriteLine($"  valid {airmet.ValidFromUtc:O} to {airmet.ValidUntilUtc:O}");

if (airmet.IsCancelReport)
{
    Console.WriteLine($"  cancels AIRMET {airmet.CancelledReportSequenceNumber} ({airmet.CancelledReportValidFromUtc:O} - {airmet.CancelledReportValidUntilUtc:O})");
}

foreach (AirmetEvolvingCondition condition in airmet.EvolvingConditions)
{
    EnRoutePhenomenonVolume volume = condition.Volume;
    Console.WriteLine($"  {volume.TimeIndicator}: {volume.LowerLimit?.ToString() ?? "no lower limit"} to {volume.UpperLimit}");
    Console.WriteLine($"    cloud base/top : {condition.CloudBase?.ToString() ?? "-"} / {condition.CloudTop?.ToString() ?? "-"}");
    Console.WriteLine($"    surface vis    : {condition.SurfaceVisibility?.ToString() ?? "-"}");
    Console.WriteLine($"    surface wind   : {condition.SurfaceWindDirectionDegrees?.ToString() ?? "-"} deg / {condition.SurfaceWindSpeed?.ToString() ?? "-"}");
}
```
```output
...
```

### WAFS significant weather (SIGWX)

`IwxxmParser.ParseFileAs<Sigwx>` is the entry point: the general parser reads the official `iwxxm:WAFSSignificantWeatherForecast`, the compact `iwxxm:SIGWXReport` and bulletins that carry them (`ParseBulletin`). `IwxxmSigwxParser.ParseFile` gives the same model through an optional narrow facade: it returns `Result<Sigwx>` without the `ParseAs` cast and refuses any other root element before mapping (`XSD-UNEXPECTED-ROOT-ELEMENT`), bulletins included. The guide has worked examples for [jet streams](GUIDE.md#10-worked-example-jet-streams-sigwx) and [clouds](GUIDE.md#11-worked-example-clouds-sigwx). The nine phenomenon families:

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Result<Sigwx> result = IwxxmParser.ParseFileAs<Sigwx>("samples/WAFS-Example.xml");

if (result.IsFailure)
{
    return;
}

Sigwx sigwx = result.Value;

Console.WriteLine($"WAFC issuing centre : {sigwx.IssuingCentre}");
Console.WriteLine($"Validity period     : {sigwx.ValidFromUtc:O} -> {sigwx.ValidUntilUtc:O}");
Console.WriteLine($"Vertical envelope   : {sigwx.LowerLimit} -> {sigwx.UpperLimit}");

// 1. Jet streams (axis trajectory plus wind symbol core points)
foreach (JetStream js in sigwx.JetStreams)
{
    Console.WriteLine($"JetStream: max {js.MaxWindSpeed} ({js.MaxWindSpeed.ToKnots():F1} kt) at {js.CoreLevel} ({js.AxisTrajectory.Count} axis points, {js.CorePoints.Count} core symbols)");
}

// 2. Clouds (WMO BUFR 0-20-008 distribution and 0-20-012 cloud type)
foreach (Cloud cloud in sigwx.Clouds)
{
    Console.WriteLine($"Cloud: {cloud.Distribution?.Code} {cloud.CloudType?.Code} ({cloud.Base?.ToString() ?? "no base"} to {cloud.Top})");
}

// 3. Turbulence (BUFR 0-11-030)
foreach (Turbulence turb in sigwx.Turbulences)
{
    Console.WriteLine($"Turbulence: {turb.Degree?.Code} ({turb.Base} to {turb.Top})"); // "10363.2 M MSL to 12192 M MSL", never converted to FL340-FL400
}

// 4. Airframe icing (BUFR 0-20-041)
foreach (AirframeIcing icing in sigwx.AirframeIcings)
{
    Console.WriteLine($"Icing: {icing.Degree?.Code} ({icing.Base} to {icing.Top})");
}

// 5. Tropopause: a contour is one polygon with ONE level; spot heights are isolated points with their own level
foreach (Tropopause tropo in sigwx.Tropopauses)
{
    Console.WriteLine(tropo.ContourPolygon != null
        ? $"Tropopause contour at {tropo.ContourLevel}"
        : $"Tropopause: {tropo.SpotHeights.Count} spot heights");
}

// 6. Point phenomena: volcanoes, tropical cyclones, sandstorms, radiation incidents
foreach (Volcano v in sigwx.Volcanoes)
{
    Console.WriteLine($"Volcano {v.Name} at {v.Position}");
}
foreach (TropicalCyclone tc in sigwx.TropicalCyclones)
{
    Console.WriteLine($"Tropical cyclone {tc.Name} at {tc.Position}");
}
Console.WriteLine($"Sandstorms: {sigwx.Sandstorms.Count}, radiation incidents: {sigwx.RadiationIncidents.Count}");
```
```output
WAFC issuing centre : London
...
JetStream: max 61.8 m/s (120.1 kt) at 15240 M MSL (11 axis points, 5 core symbols)
...
```

### QVACI: ash contours with holes

IWXXM 2025-2 introduced `QuantitativeVolcanicAshConcentrationInformation`; concentration contours can contain hollow interior rings (`gml:interior`):

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Qvaci qvaci = IwxxmParser.ParseFileAs<Qvaci>("samples/qvaci-Example.xml").Value;
Console.WriteLine($"Originating centre: {qvaci.OriginatingCentreName} (model initialisation: {qvaci.DispersionModelInitialisationTimeUtc:O})");

foreach (VolcanicAshConcentrationCloud cloud in qvaci.AshConcentrationClouds)
{
    Console.WriteLine($"Ash contour {cloud.Id}:");
    Console.WriteLine($"  density >=       : {cloud.AshDensityEqualsOrExceedsMgPerM3} mg/m3");
    Console.WriteLine($"  vertical layer   : {cloud.LowerLimit} to {cloud.UpperLimit}");
    Console.WriteLine($"  exterior vertices: {cloud.Area.ExteriorRing.Count}");
    Console.WriteLine($"  interior holes   : {cloud.Area.InteriorRings.Count}");
}
```
```output
...
```

### VAA, TCA and Space Weather advisories

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Vaa vaa = IwxxmParser.ParseFileAs<Vaa>("samples/va-advisory-A7-2.xml").Value;
Console.WriteLine($"VAAC {vaa.IssuingVaacName} #{vaa.AdvisoryNumber}: {vaa.ObservedAshClouds.Count} observed clouds at {vaa.Observation?.PhenomenonTimeUtc:O}");
foreach (VolcanicAshConditions forecast in vaa.Forecasts) // one entry per +6/+12/+18 HR offset
{
    Console.WriteLine($"  FCST {forecast.PhenomenonTimeUtc:O}: {forecast.Status} ({forecast.AshClouds.Count} clouds)");
}

Tca tca = IwxxmParser.ParseFileAs<Tca>("samples/tc-advisory-A2-2.xml").Value;
Console.WriteLine($"TCAC {tca.IssuingTcacDesignator} cyclone {tca.CycloneName}: observed pressure {tca.Observation?.CentralPressureHpa} hPa, " +
                  $"{tca.Forecasts.Count} forecast track points, {tca.CumulonimbusCloudLocations.Count} CB extents");

SpaceWx swx = IwxxmParser.ParseFileAs<SpaceWx>("samples/spacewx-A7-3.xml").Value;
Console.WriteLine($"SWXC {swx.IssuingSwxcName} #{swx.AdvisoryNumber}: effects [{string.Join(", ", swx.Effects)}]");
foreach (SpaceWeatherAnalysis analysis in swx.Analyses) // the observation and each forecast offset
{
    Console.WriteLine(analysis.IsNothingOfOperationalSignificance
        ? $"  {analysis.TimeIndicator} {analysis.PhenomenonTimeUtc:O}: NO SWX EXP"
        : $"  {analysis.TimeIndicator} {analysis.PhenomenonTimeUtc:O}: {analysis.IntensityAndRegions.Count} intensity/region groups");
    foreach (SpaceWeatherIntensityAndRegion group in analysis.IntensityAndRegions)
        foreach (SpaceWeatherRegion region in group.Regions) // each region pairs its own indicators with its own extent
            Console.WriteLine($"    {group.Intensity}: [{string.Join(", ", region.LocationIndicators)}] {region.Areas.Count} area(s) {region.LowerLimit}");
}
```
```output
VAAC TOKYO #2024/4: 2 observed clouds at 2024-09-23T01:00:00.0000000+00:00
...
```

### Bulletins

Partial-result behaviour, `ReportResults` and `ItemErrors` are explained with a runnable example in the [guide](GUIDE.md#bulletins-many-reports-one-envelope). A bulletin succeeds as long as one report maps; each skipped report is also a warning in `Result.Warnings`. The same applies per feature to WAFS charts (`Sigwx.FeatureErrors`). Schema and rule validation remain document-level.

### Large-scale sample: synthetic WAFS SIGWX

`tests/Iwxxm.Net.Tests/Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml` holds a synthetic, anonymized 14.1 MB `collect:MeteorologicalBulletin` (`NON-OPERATIONAL`, `TEST`) with 15 `iwxxm:WAFSSignificantWeatherForecast` reports and 4252 features. It is below the default 50 MiB size limit, so the default parser processes it (and emits one aggregated `ACL-MEASURE-UOM-NON-UCUM-ALIAS` warning for the legacy `kn_i` unit on wind symbols):

```csharp
using Iwxxm.Net;
using Iwxxm.Net.Reports;

string path = "samples/example-iwxxm-2025-2-sigwx-non-operational.xml";

Result<MeteorologicalBulletin> result = IwxxmParser.ParseBulletinFile(path);
Console.WriteLine($"success: {result.IsSuccess}, warnings: {result.Warnings.Count}");
```

```output
success: True, warnings: 1
```

What the file shows (official XSD, built-in Schematron subset, `Iwxxm.Net.Validation.Saxon`):

- **The XSD and the official Schematron (165 rules) both pass** and the bulletin maps all 15 reports with no item errors: 574 jet streams (1850 core points), 733 clouds, 585 turbulence areas, 1903 airframe icing areas, 301 tropopause contours, 135 volcanoes and 21 tropical cyclones. `RADIATION` is listed in `phenomenaList` but the bulletin contains no radiation feature.
- **Each chart is an instant** (`gml:TimePeriod` with `beginPosition == endPosition`, equal to `phenomenonTime`). The schema allows it and so does the SIGWX domain (`ValidFromUtc == ValidUntilUtc`); only an end before the start is `DOMAIN-SIGWX-VALID-PERIOD`. Forecast groups of aerodrome reports accept an instant too; the validity period of a SIGMET, AIRMET or TAF must still end after it starts.
- **The wind speed unit is `kn_i`, not the UCUM `[kn_i]`.** Neither the XSD nor the official Schematron checks it. The unit readers accept `kn_i` as a recognised legacy alias of `[kn_i]` (knots) and always report it: the whole bulletin gets one `ACL-MEASURE-UOM-NON-UCUM-ALIAS` warning in `Result.Warnings` that names the field (`windSpeed`), the alias, the UCUM code and the count (1850). All 574 jet streams map.
- **GeoJSON**: 6,102 features (4252 phenomena and 1850 jet stream core points, 231 of which carry isotach levels), valid JSON; positions are `[longitude, latitude]`, rings are closed and counter-clockwise, and the antimeridian crossings of the source are split at 180 without losing a vertex (the three south polar tropopause contours whose ring has a lobe across 180 keep all their vertices). Each tropopause contour is one polygon that carries its level; the `bbox` of this global collection is `[-180, south, 180, north]`.
- **Cost** (container with 2 cores, one process, indicative; not a benchmark): parsing and mapping about 0.5 s, the XSD about 0.4 s and the built-in Schematron about 0.3 s on top, the GeoJSON export about 0.3 s; about 1.5 s for the first complete run and 0.7 to 1.0 s once warm, about 155 MiB above the process baseline at peak. The official Schematron through `Iwxxm.Net.Validation.Saxon` needs about 4.5 s for the first run and 1.7 s warm (about 1.7 GB allocated). The deepest element nesting is 16 levels, far below the default `MaxElementDepth` of 128 (AUD-N1). A synthetic 49.7 MiB bulletin built from the same content (the largest document the default accepts) takes about 3.8 s and peaks at about 545 MiB of working set; see [SECURITY.md](../SECURITY.md#memory-cost-of-the-default-size-limit).

---

## GeoJSON export in detail

`IwxxmParser.ParseFileToGeoJson` and `IwxxmGeoJsonExporter.ToGeoJson` convert any `IwxxmDocument` into an RFC 7946 `FeatureCollection`. Both return a `Result<string>`: an exporter failure is a `GEOJSON-EXPORT-ERROR` value (located at the document id), like every other failure; only a `null` document passed to `IwxxmGeoJsonExporter` throws (`ArgumentNullException`). The `*ToGeoJson` members of the parser reuse the exporter facade, so there is one definition of an export failure.

The instance facade `IwxxmParser.Default` (or the one `IwxxmParserBuilder` returns) takes a `Stream`, a `string`, a `TextReader` (already-decoded text: the declared encoding is ignored, and the reader is not disposed) or a file path in `Process`, `ProcessAs<T>`, `ProcessBulletin`, `ProcessToGeoJson` and `ProcessToCsv` (`ProcessFile*` for the path). The static `Parse*` helpers have no `TextReader` overload.

The same facade has asynchronous entry points for a `Stream` or a file: `ProcessAsync`, `ProcessBulletinAsync`, `ProcessAsAsync<T>`, `ProcessToGeoJsonAsync`, `ProcessToCsvAsync`, and `ProcessFileAsync`, `ProcessFileAsAsync<T>`, `ProcessBulletinFileAsync`, `ProcessFileToGeoJsonAsync`, `ProcessFileToCsvAsync`. Each takes a `CancellationToken` (last, optional) and returns `Task<Result<...>>`. Only the reading is asynchronous: the input is read in chunks with `ReadAsync` under the same size limits as the synchronous API, then the synchronous pipeline runs on the buffered bytes. The token is checked before every chunk and once before parsing; parsing and mapping cannot be cancelled once they start. A cancelled token raises `OperationCanceledException` (it is never a failed `Result`, and there is never a partial value). Argument errors (`null` stream, blank path) are thrown at the call, and I/O and parse failures come back in the `Result`, as in the synchronous API. The static `Parse*` helpers have no asynchronous form.

The export has these rules:

- GML `[latitude, longitude]` is swapped to RFC 7946 section 3.1.1 `[longitude, latitude]`.
- Polygon interior holes (`GeoPolygon.InteriorRings`) are written as additional linear rings.
- The global `bbox` is `[west, south, east, north]`. When a geometry crosses the antimeridian the longitude extent is the smallest arc that contains every position, so `west` is greater than `east` (section 5.2), but only when that arc is at most 180 degrees wide. Features spread over the whole longitude range (a global chart, a polar cap, features on both sides of the antimeridian with no narrower wrapping arc) have no meaningful smaller box and a wrapping box that spans almost 360 degrees looks empty to a client that expects `west <= east`, so the plain extent is written (`-180` and `180` when the content reaches both sides). The latitudes are always the plain minimum and maximum of the positions: a pole (`-90` or `90`) appears only when a position reaches it.
- Exterior rings are counter-clockwise and holes clockwise (right-hand rule); geometries that cross +-180 degrees are split into `MultiLineString` or `MultiPolygon` (section 3.1.9); rings around a pole become polar caps (the ring is repeated every 360 degrees, clipped to [-180, 180] and closed along the antimeridian and the pole, so a ring with a lobe that leaves the strip and returns keeps every vertex and may give several polygons; a ring that crosses the antimeridian more than twice is clipped the same way, giving separate pieces instead of pieces joined by a zero-width bridge): interior rings entirely inside a cap are kept as its holes, and an interior ring that cannot be represented (it crosses the antimeridian or is not inside the cap) is left out and counted in the feature property `droppedInteriorRings` (omitted when 0), never dropped silently. For a polygon that does not enclose a pole and crosses the antimeridian, an interior ring that reaches +-180 (it crosses it, or has an edge on it) is cut out of the pieces of the exterior: each piece gets a notch instead of a hole that shares an edge with its shell, so the area is the exterior minus the interior ring and every ring stays valid for GEOS and PostGIS; an interior ring entirely inside one piece stays a hole of that piece (the piece is chosen from several of its vertices that are not on +-180, not from its first vertex); one that fits no piece, or that is not inside the exterior (entirely outside it, with a vertex outside it, or crossing its edge) is left out and counted once in `droppedInteriorRings`, even if it crosses several strips. The containment test looks at the vertices of the interior ring, not at its edges: a ring whose vertices are all inside a concave exterior but whose edges leave it is accepted and can still produce a world-sized ring, and the cost of the test is per interior ring (bounded by 4,000,000 edge tests each), not per document, so an untrusted document with a very large number of interior rings crossing a strip border can be slow (both need invalid or hostile GML). A line vertex exactly on +-180 is the cut position itself: it is not repeated, and a line that only starts or ends on the antimeridian stays a single `LineString` (on the side it lies on), never a `MultiLineString` with a one-position part. A surface with several `gml:PolygonPatch` is a `MultiPolygon` with the property `patchCount` (space weather regions); the other report types hold one surface and report `ACL-GML-MULTI-PATCH-UNSUPPORTED` for several patches. The domain model keeps the source order.
- Circles (`GeoCircle`) are written as a 64-segment polygon (geodesic points on the IUGG mean sphere) plus the properties `center` (`[lon, lat]`), `radius`, `radiusUom` and `circleSegments`, from which a consumer can rebuild the exact circle.
- **SIGWX vertical bounds**: a SIGWX chart states the vertical extent of its `boundingVolume/ElevatedEnvelope` (or, in the compact format, `lowerLimit` / `upperLimit`) in the root `metadata`, as the usual vertical-limit keys: `lowerElevation` and `upperElevation` (the value as reported) with `lowerElevationUom` / `upperElevationUom` (`FL`, `M`, ...), `lowerElevationReference` / `upperElevationReference` (`STD`, `MSL`, ... only when the document reports one; it is never assumed), the special-value and nil-reason keys when they apply and `lowerElevationFlightLevel` / `upperElevationFlightLevel` when the limit is a standard-pressure flight level. They are written even when the chart has no feature (a NO DATA chart), so a consumer can tell an SWH chart (FL250-600) from an SWM chart (FL100-450). In a bulletin the metadata has no elevation keys of its own; `metadata.sigwxReports` is an array with one entry per SIGWX chart (`id`, `validFromUtc`, `validUntilUtc`, `originatingCentre`, `phenomenonBaseTimeUtc` and the same elevation keys), and is absent when the bulletin has no SIGWX chart. The same metadata (the root one for a single chart, each `sigwxReports` entry in a bulletin) also carries `originatingCentre`, the centre that issued the chart as `Sigwx.IssuingCentre` reports it (`London` or `Washington`, the `WorldAreaForecastCentre` of a WAFS chart; the free `issuingCentre` text, for example `EGRR`, of a compact report), and `phenomenonBaseTimeUtc`, the `iwxxm:phenomenonBaseTime` as an instant with offset like `issueTimeUtc`; the base time is omitted when the chart does not state it (always for a compact report). Other products have none of these keys. The GeoPackage export keeps the same bounds in the `lower_elevation*` and `upper_elevation*` columns of [`iwxxm_reports`](#iwxxm_reports).
- **Validity period**: every feature of a SIGWX, SIGMET, AIRMET or TAF report carries `validFromUtc` and `validUntilUtc`, the validity period of its report, in the same ISO 8601 round-trip text as `issueTimeUtc`. For SIGWX, SIGMET and AIRMET the two keys come right after the base properties (`featureType`, `reportId`, `reportType`, `issueTimeUtc` and, in a bulletin, `bulletinIdentifier`); the TAF keeps them after `aerodromeName`. A key is written only when the report states that bound: a SIGWX chart always has both (an instant has the same value twice, as in the Met Office product, whose 15 charts T+06 to T+48 are told apart by it), a SIGMET, AIRMET or TAF may have none, one or both. This is the period of the report itself: the period of a cancelled report (`CancelledReportValidFromUtc`) is not written. VAA, TCA, VONA, QVACI and space weather advisories have no validity period in the model (they carry phenomenon, next advisory or model initialisation times, which are not validity periods), so their features have neither key. The [CSV export](GUIDE.md#8a-csv-export) already has the `ValidFromUtc` and `ValidUntilUtc` columns for the same reports.
- The IAVCEI volcano number (`Volcano.IavceiNumber`) is written as the property `iavceiNumber` on volcano features (VONA, QVACI, WAFS and compact SIGWX) when the source gives a number; the property is omitted when the value is null: always for SIGMET volcanoes (their `metce:Volcano` never carries it) and for any other volcano whose number is absent or nil. Earlier previews wrote it as `wmoNumber`.
- VONA and QVACI `VOLCANO` features also carry the volcano `activityStatus` (the enum name, e.g. `DecreasedActivity`) and `sourceElevation` with its `sourceElevationUom` / `sourceElevationReference` companions, when the source reports them; `Volcano.ActivityStatus` and `Volcano.SourceElevation` are filled for WAFS SIGWX, VONA and QVACI volcanoes (never for SIGMET and VAA, whose `metce:Volcano` has only a name and a position).
- QVACI features: the `ASH_CONCENTRATION_CLOUD` feature carries `ashDensityEqualsOrExceedsMgPerM3` (the official `ashDensityEqualsOrExceeds`, a lower bound: the density within the cloud equals or exceeds it, higher values are possible) and the `VOLCANO` feature carries `originatingCentreName` (`aixm:name` of the originating centre, or its designator when it has no name). These were `ashDensityMgPerM3` and `originatingCentre` in earlier previews.
- **Jet stream core points** (`JETSTREAM_CORE_POINT` features, one per wind symbol) carry `parentJetStreamId`, the level of the maximum wind (`level`, `levelUom`, `levelReference`), the wind (`windSpeed`, `windSpeedUom`) and, right after `windSpeedUom`, the levels of the 80 kt isotach below and above it: `lowerIsotachLevel` and `upperIsotachLevel`, each with the companions of every vertical limit (`...Uom`, `...Reference`; `...SpecialValue`, `...NilReason` and `...FlightLevel` when they apply), written as reported with no unit conversion. A key is written only when the symbol reports that limit (`JetStreamCorePoint.LowerIsotachLimit` and `UpperIsotachLimit`), so a symbol without isotach levels has none of the keys. In the official WAFS example 2 of the 5 symbols have them; in the large-scale sample above 231 of the 1850. The GeoPackage `properties` column is the same JSON text, so it carries the same keys with no change to the table layout. The CSV export does not include the isotach levels: its `LowerLimit` and `UpperLimit` columns of a core point row both hold the level of the symbol, and the isotach levels would need new columns.
- `NaN` and `Infinity` are never written; a non-finite property is written as `null`.
- A `Tca` gets a synthesized `TC_TRACK` `LineString` joining the observed and forecast cyclone positions.
- Measures are emitted **as reported**: a value plus a sibling `...Uom` property with the UCUM unit (`"windSpeed": 25, "windSpeedUom": "[kn_i]"`, `"maxWindSpeed"` / `"maxWindSpeedUom"`, `"speedOfMotion"` / `"speedOfMotionUom"`, `"sourceElevation"` / `"sourceElevationUom"`). WMO BUFR codes are written both as the enum name and as the official number (`distributionCode` and `distributionNumericCode`, `typeCode` and `typeNumericCode`, `degree` and `degreeNumericCode`).

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

// Option A: one step, XML to validated domain object to GeoJSON.
Result<string> direct = IwxxmParser.ParseFileToGeoJson("samples/qvaci-Example.xml", new GeoJsonExportOptions(indented: true, includeBoundingBox: true));
Console.WriteLine(direct.IsSuccess ? $"qvaci: {direct.Value.Length} characters" : direct.Errors[0].ToString());

// Option B: export a document you already parsed.
Result<IwxxmDocument> parsed = IwxxmParser.ParseFile("samples/WAFS-Example.xml");
if (parsed.IsSuccess)
{
    Result<string> pretty = IwxxmGeoJsonExporter.ToGeoJson(parsed.Value, GeoJsonExportOptions.Pretty);
    if (pretty.IsFailure)
    {
        Console.WriteLine(pretty.Errors[0]);
        return;
    }

    string[] lines = pretty.Value.Split('\n');
    for (int i = 0; i < 31; i++)
    {
        string line = lines[i].TrimEnd('\r');
        Console.WriteLine(line.Length > 80 ? line.Substring(0, 80) + " ..." : line);
    }
}
```
```output
qvaci: 7080 characters
{
  "type": "FeatureCollection",
  "bbox": [-158.734129, -48.19933, 15, 55.3],
  "metadata": {
    "id": "uuid.ce3b61b9-d360-4da1-83b9-67e668406869",
    "reportType": "SignificantWeather",
    "issueTimeUtc": "2001-01-30T21:00:00+00:00",
    "reportStatus": "NORMAL",
    "permissibleUsage": "OPERATIONAL",
    "lowerElevation": 100,
    "lowerElevationUom": "FL",
    "lowerElevationReference": "STD",
    "lowerElevationFlightLevel": "FL100",
    "upperElevation": 600,
    "upperElevationUom": "FL",
    "upperElevationReference": "STD",
    "upperElevationFlightLevel": "FL600"
  },
  "features": [
    {
      "type": "Feature",
      "id": "uuid.8c3d3467-e398-4627-ab23-f9e57c2215b5",
      "geometry": {
        "type": "LineString",
        "coordinates": [[-104.7, 35.4], [-101.6, 36.1], [-99.6, 36.6], [-97.7, 3 ...
      },
      "properties": {
        "featureType": "JETSTREAM",
        "reportId": "uuid.ce3b61b9-d360-4da1-83b9-67e668406869",
        "reportType": "SignificantWeather",
        "issueTimeUtc": "2001-01-30T21:00:00+00:00",
```

---

### JSON Schemas of the GeoJSON properties

The package embeds one JSON Schema (draft 2020-12) per GeoJSON `featureType` (`METAR_OBSERVATION.schema.json`, `CLOUD.schema.json`, ...) and one for the `metadata` object of a document, in `Resources/GeoJsonSchema/` of the assembly. Each schema lists the keys of its feature with their JSON type, the `required` keys (the ones the writer emits for every feature of the type), `format: date-time` for the instants, and `additionalProperties: false`, so an undeclared key is a violation. The `featureType` is pinned with `const`. The schemas are generated from the public DTOs (see below), and a test fails if they drift from them. Keys that appear only for some producers (for example `VOLCANO`, which QVACI, VAA and the SIGWX chart share) are optional in the schema of that type. The schemas are reachable through `GeoJsonSchemas.Names` (the featureType names and `metadata`) and `GeoJsonSchemas.GetSchema(name)` (the schema text). The package does not validate documents itself: validate with a JSON Schema validator of your choice, then read the document as described below.

### Properties DTOs

The `properties` of every GeoJSON feature are public DTOs in `Iwxxm.Net.Reports`: one class per `featureType` (`MetarObservationProperties`, `SigmetEvolvingVolumeProperties`, `JetstreamCorePointProperties`, ...) and `MetadataProperties` for the document `metadata`. The DTO declares the keys, their JSON names, their types and their order, and the schemas above are generated from it. Optional keys are `null` and not written. The DTOs are data only; they are serialized by the same serializer as the GeoJSON exporter, so the key order of the output is the declaration order of the DTO.

- Date-time values use the standard `System.Text.Json` form of `DateTimeOffset` (`2026-12-17T07:30:00+00:00`; a fraction only when it is not zero). Read them as instants.
- A non-finite number in a property is written as `null`. Read back (with or without `GeoJsonSerializerOptions`: the rule is attached to the members), that `null` comes as `NaN` for a `double` member and inside the `IReadOnlyList<double>` members, and stays `null` for a `double?` member, so the sign of an infinity is not kept. A non-finite coordinate in a position is an error (`InvalidOperationException`).
- Geometries have DTOs too: `GeoJsonPointGeometryDto`, `GeoJsonLineStringGeometryDto`, `GeoJsonMultiLineStringGeometryDto`, `GeoJsonPolygonGeometryDto` and `GeoJsonMultiPolygonGeometryDto`. Positions are `GeoJsonPosition` (longitude, latitude).

**Reading a document.** `JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(text)` reads a whole exported document: `Metadata` (`MetadataProperties`, including `SigwxReports`, which round-trips), the optional `BoundingBox` and `Features`. `Deserialize<GeoJsonFeatureDto>` reads one feature. A feature has:

- `Geometry`: the DTO of the concrete geometry (switch on its type: `GeoJsonPointGeometryDto`, ...; `null` for a feature without geometry). A geometry type the library does not produce (`MultiPoint`, `GeometryCollection`) is a `JsonException`.
- `Properties`: an `IGeoJsonProperties`, the DTO of the feature's `featureType`, chosen while the feature is read by looking at the `featureType` member of the `properties` object itself (so the order of the members does not matter, in the feature or inside `properties`). `switch (feature.Properties)` handles every featureType; `feature.GetProperties()` returns the same object (and keeps its `JsonException` for an `UnknownGeoJsonProperties`) and `feature.GetProperties<MetarObservationProperties>()` returns the DTO you ask for, with a `JsonException` that names the expected and the actual `featureType` when they differ (a `SPECI_OBSERVATION` feature is never read as `MetarObservationProperties` even though both share their keys); `T` must be the DTO of a featureType, otherwise it is an `InvalidOperationException`. A `featureType` that this version does not know (`GeoJsonSchemas.Names` lists the known ones), or properties without a `featureType` string, are read as `UnknownGeoJsonProperties`: `FeatureType` is the raw string (`null` when there is none) and `Raw` is the `JsonElement` of the properties; it is written back unchanged and nothing throws, so the `default` branch of a `switch` is reachable. Members that do not match the DTO of a known `featureType` are a `JsonException` of the read. A feature built by hand without properties holds an empty `UnknownGeoJsonProperties`, written as `{}`. A value typed as `IGeoJsonProperties` is read and written through the same converter, so `JsonSerializer.Serialize(feature.Properties)` writes the members of the DTO.
- Shared header and validity: every typed feature DTO implements `IGeoJsonReportProperties` (`ReportId`, `ReportType`, `IssueTimeUtc`, `BulletinIdentifier`), and the DTOs that declare a validity period also implement `IGeoJsonValidityProperties` (`ValidFromUtc`, `ValidUntilUtc`), so `feature.Properties is IGeoJsonReportProperties report` reads the header, and `is IGeoJsonValidityProperties validity` the period, of any feature without a `switch` over the 31 DTOs. `MetadataProperties`, `SigwxReportMetadata` and `UnknownGeoJsonProperties` implement neither. The interfaces only expose members the DTOs already declare, so the JSON and the schemas are unchanged.
- `Type` (of the document, the feature and each geometry) and `FeatureType` are get-only constants, written with the same names and values; a document with another value (`"type":"Banana"`, a `featureType` that is not the one of the DTO) and a geometry whose members do not fit its `type` are a `JsonException`.
- The lists are `IReadOnlyList<T>`: `Features`, `BoundingBox`, every `Coordinates`, `Center`, the `*Uris` members and `SigwxReports`. A DTO copies what it is given into a read-only collection, so an array or a list assigned in an object initializer works, but changing it afterwards does not change the DTO and the value cannot be cast back to an array.
- Members that a properties DTO does not declare (for example one added by a later 2.x release) are read into `AdditionalProperties` (`IReadOnlyDictionary<string, JsonElement>`, on the abstract base `GeoJsonPropertiesBase` of every properties DTO and of `MetadataProperties`), written back after the declared members, and not written when there are none. Unknown members of the `FeatureCollection` and `Feature` objects are not kept, and byte identity holds only when the unknown members of a properties object were last. Assigning a key that repeats a declared member, or a default `JsonElement`, throws an `ArgumentException`. The JSON Schemas still describe the output of this library (`additionalProperties: false`).
- An instant without an offset (`Z` or `±hh:mm`) is a `JsonException`: `System.Text.Json` would read it in the local time zone. The golden files of the tests are read this way, feature by feature, and a document written back is byte-identical to the text that was read.

```csharp
using System.Text.Json;
using Iwxxm.Net.Reports;

GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(geoJsonText)!;
foreach (GeoJsonFeatureDto feature in document.Features)
{
    if (feature.GetFeatureType() == GeoJsonFeatureType.MetarObservation
        && feature.Properties is MetarObservationProperties metar)
    {
        System.Console.WriteLine(metar.AerodromeDesignator);
    }
}
```

**`GeoJsonFeatureType`.** An enumeration of the `featureType` values of this library's own GeoJSON vocabulary (not defined by IWXXM), one member per name of `GeoJsonSchemas.Names` except `metadata`, which is not a featureType: `Unknown = 0`, then `SigmetEvolvingVolume`, `MetarObservation`, `Jetstream`, `JetstreamCorePoint`, ... (the wire name is the UPPER_SNAKE string, for example `JETSTREAM_CORE_POINT`). It sits next to the string: `FeatureType` on the properties DTOs, the JSON output, the schemas and the golden files are unchanged. A test fails when the members and `GeoJsonSchemas.Names` drift apart.

- `GeoJsonFeatureDto.GetFeatureType()` returns the member for a feature read from JSON, a feature built with a properties DTO, and a feature without properties; it never throws and returns `Unknown` when the `featureType` is absent, not a string or not known to this version (`Properties` is then an `UnknownGeoJsonProperties`, and `GetProperties()` still throws a `JsonException` for it).
- `GeoJsonFeatureTypes.ToName(member)` returns the wire name (`ArgumentOutOfRangeException` for `Unknown` or an undefined value). `Parse(text)` returns the member, or `Unknown` for `null`, an empty text, another case or a name this version does not know. `TryParse(text, out member)` returns `false` in those cases. The match is case-sensitive and ordinal, and both directions derive from one internal table (`GeoJsonFeatureTypeTable`, no reflection): a new featureType is one enum member, one name constant in `GeoJsonFeatureTypeNames`, one DTO and one table row.
- **Compatibility.** New members may be added in any 2.x release and the numbers are never changed or reused, so a `switch` must have a `default` branch and a stored value should be the wire name. There is no `JsonStringEnumConverter` and no public converter for the enumeration: the JSON keeps the string.

```csharp
GeoJsonFeatureType type = feature.GetFeatureType();
string? name = type == GeoJsonFeatureType.Unknown ? null : GeoJsonFeatureTypes.ToName(type); // "JETSTREAM"
GeoJsonFeatureType again = GeoJsonFeatureTypes.Parse(name);                                  // Jetstream
```

**Grouping by feature type without a `switch`.** `GetFeatureType()` is a plain enumeration, so it is a grouping key. `ToName` throws for `Unknown`, so name a group only after checking it (the `metadata` is not a feature and never appears in `Features`):

```csharp
foreach (IGrouping<GeoJsonFeatureType, GeoJsonFeatureDto> group in document.Features.GroupBy(f => f.GetFeatureType()))
{
    string label = group.Key == GeoJsonFeatureType.Unknown ? "(unknown)" : GeoJsonFeatureTypes.ToName(group.Key);
    Console.WriteLine($"{label}: {group.Count()}");
}
```

**Validating a `.geojson` file.** The schemas validate the GeoJSON output; they do not validate the IWXXM input, which the parser (XSD) and `Iwxxm.Net.Validation.Saxon` (official Schematron) check. No JSON Schema validator is a dependency of the library: validate `metadata` with `GeoJsonSchemas.GetSchema("metadata")` and the `properties` of each feature with `GeoJsonSchemas.GetSchema(featureType)`, using any validator of draft 2020-12 (with `format` assertion on, so that a time without an offset is rejected). The [guide](GUIDE.md#validate-a-geojson-file-against-the-schemas) has a tested example with `Corvus.Text.Json.Validator` (Apache-2.0, added to your own project).

**Naming convention.** `GeoJsonFeatureCollectionDto`, `GeoJsonFeatureDto` and the geometries (`GeoJsonPointGeometryDto`, `GeoJsonLineStringGeometryDto`, `GeoJsonMultiLineStringGeometryDto`, `GeoJsonPolygonGeometryDto`, `GeoJsonMultiPolygonGeometryDto`, with the abstract base `GeoJsonGeometryDto`) are the generic GeoJSON structure: prefix `GeoJson`, suffix `Dto`. The DTO of the `properties` of a `featureType` is named after the feature (`MetarObservationProperties`, `CloudProperties`, ...) with the suffix `Properties` and derives from `GeoJsonPropertiesBase` (which implements `IGeoJsonProperties`); `MetadataProperties` and its entry `SigwxReportMetadata` follow the same base. `UnknownGeoJsonProperties` implements the interface for a featureType that has no DTO. `GeoJsonPosition` is the value type of a position.

**Writing and options.** The exporter writes with `System.Text.Json` and options it owns. `GeoJsonSerializerOptions.Create(indented)` returns a new `JsonSerializerOptions` with the same settings (relaxed JSON escaping, LF line endings and a non-finite `double` written as `null`) for code that reads or writes the DTOs itself; `GeoJsonSerializerOptions.Configure(options)` adds the non-finite rule to your own options. The converters of the contract (positions, geometries, instants, the properties of a feature, the non-finite numbers) are attached to the DTOs by attributes and are not public, so a plain `JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)` reads the document completely. A custom `JsonSerializerContext` (source generation) is not supported: the DTOs are serialized by reflection, so the GeoJSON DTOs are not compatible with Native AOT or trimming (a trimmed application must preserve the public members of the DTOs of `Iwxxm.Net.Reports`).

**Typed access without a round trip.** `IwxxmGeoJsonExporter.ToFeatureCollection(document, options)` returns the `GeoJsonFeatureCollectionDto` that `ToGeoJson` serializes (`Result<GeoJsonFeatureCollectionDto>`, with the same `GEOJSON-EXPORT-ERROR` failure and the same `ArgumentNullException` for a `null` document), and `ToMetadata(document)` returns its `MetadataProperties` (for a bulletin: the bulletin identifier, the report count and `SigwxReports`). Use them to read the features without producing and parsing the text. `ToMetadata` builds the whole collection to return only its `metadata` member, so for a large bulletin it costs as much as `ToFeatureCollection`. `JsonSerializer.Serialize(collection, GeoJsonSerializerOptions.Create(indented))` gives exactly the text of `ToGeoJson` with the same `GeoJsonExportOptions` (`IncludeBoundingBox` is honoured by `ToFeatureCollection` too; `Indented` only selects the layout of the text). The instance forms are `ExportFeatureCollection` and `ExportMetadata`. Each call builds a new tree.

**Filtering and re-exporting a subset.** `GeoJsonFeatureCollectionDto.WithFeatures(features)` returns a new collection with the features you pass (a copy is frozen into a read-only list; the source is unchanged) and a recomputed `BoundingBox`, so a consumer that filters features can write the result with `JsonSerializer.Serialize(collection, GeoJsonSerializerOptions.Create(indented))` without building DTOs by hand. It needs no `init` accessor, so it works from any language version. A [worked example](GUIDE.md#filter-and-re-export-a-subset-of-the-features) is in the guide.

- The box is `GeoJsonBoundingBoxes.Of(features)`, which is public too (`null` when no feature has a position; `ArgumentNullException` for a `null` sequence). It follows the rules of the exporter, with one difference: a DTO has no "crosses the antimeridian" flag, so it is derived from the coordinates. A collection wraps (`west` greater than `east`, an arc of at most 180 degrees) when one geometry has positions at both `-180` and `+180` and no single line or ring of it holds both (a polar cap or a global ring does, and gets the plain extent). This equals the exporter for the samples; the corner case is one unsplit `MultiPolygon` of unrelated adjacent surfaces, one ending at `+180` and one starting at `-180`, which is taken as a split geometry. Separate features (three points at `-180`, `0` and `180`) are never taken as crossing, as in the exporter.
- `Metadata` is the object of the source document, shared and not recomputed: `ReportCount`, `SigwxReports`, the identifiers and the times describe the **source** report or bulletin, not the subset.

**Language version.** The DTO members are `init`-only, so building or modifying a DTO with an object initializer (`new MetarObservationProperties { ... }`, `new GeoJsonFeatureCollectionDto { ... }`) needs C# 9 or later. `LangVersion` 9 is enough, also when the project targets .NET Framework 4.8 or `netstandard2.0`; with `LangVersion` 8 the compiler reports `CS8400`. Reading, serializing, the exporter's `ToFeatureCollection` and `WithFeatures` work from any language version.

**Vertical bounds of a bulletin.** The root `metadata` of a bulletin has no elevation keys (see the SIGWX vertical bounds above); read them per chart, from `metadata.sigwxReports[i]` (`SigwxReportMetadata`: `LowerElevation`, `LowerElevationUom`, `LowerElevationReference`, `LowerElevationFlightLevel`, the special-value and nil-reason members, and the same with `Upper`), or from `Sigwx.LowerLimit` / `Sigwx.UpperLimit` (`VerticalLimit`: `Amount`, `UnitOfMeasure`, `ReferenceCode`, `SpecialValueCode`) of the domain object. A bound is a number with its unit and reference, `null` for a special value (`GND`, `UNL`) or a nil bound, and nothing is converted, so compare two bounds only when they have the same unit and reference. The [guide](GUIDE.md#overall-vertical-range-of-a-bulletin) computes an overall range.

**Minimum members for reading.** Reading is strict by design: a missing required member, a `type` or `featureType` that is not the constant of the DTO, an instant without an offset, and a geometry type the library does not produce are a `JsonException`; unknown extra members of a `properties` object are kept in `AdditionalProperties`. The document needs `type`, `metadata` and `features` (`bbox` is optional); a feature needs `type`, `geometry` (which may be `null`) and `properties`; `metadata` needs `id`, `reportType`, `issueTimeUtc`, `reportStatus` and `permissibleUsage` (an entry of `sigwxReports` needs `id`). Every feature's `properties` needs `featureType`, `reportId`, `reportType` and `issueTimeUtc`, plus these members; the JSON Schema of the featureType (`GeoJsonSchemas.GetSchema(name)`) is the source of truth, and a test fails when this table and the schemas differ:

| `featureType` | Required in addition to the four above |
| --- | --- |
| `AIRFRAME_ICING` | `degree` |
| `ASH_CONCENTRATION_CLOUD` | `ashDensityEqualsOrExceedsMgPerM3`, `interiorHoleCount` |
| `CLOUD` | `distributionCode`, `typeCode` |
| `JETSTREAM_CORE_POINT` | `parentJetStreamId` |
| `METAR_OBSERVATION` | `aerodromeDesignator`, `observationTimeUtc`, `isAutomatedStation`, `isNilObservation`, `cloudAndVisibilityOk` |
| `SPACE_WEATHER_ANALYSIS_NIL` | `issuingSwxcName` |
| `SPACE_WEATHER_REGION` | `issuingSwxcName` |
| `SPECI_OBSERVATION` | `aerodromeDesignator`, `observationTimeUtc`, `isAutomatedStation`, `isNilObservation`, `cloudAndVisibilityOk` |
| `TAF_FORECAST` | `aerodromeDesignator`, `isCancelReport`, `isNilForecast`, `changeForecastCount` |
| `TURBULENCE` | `degree` |

The other featureTypes need only the four common members: `AIRMET_EVOLVING_VOLUME`, `ERUPTING_VOLCANO`, `FORECAST_ASH_CLOUD`, `FORECAST_ASH_CONDITIONS`, `JETSTREAM`, `OBSERVED_ASH_CLOUD`, `OBSERVED_ASH_CONDITIONS`, `RADIATION_INCIDENT`, `SANDSTORM`, `SIGMET_EVOLVING_VOLUME`, `SIGMET_FORECAST_VOLUME`, `TC_CUMULONIMBUS_CLOUD`, `TC_FORECAST`, `TC_OBSERVATION`, `TC_TRACK`, `TROPICAL_CYCLONE`, `TROPICAL_CYCLONE_CENTRE`, `TROPOPAUSE_CONTOUR`, `TROPOPAUSE_SPOT_HEIGHT`, `VOLCANO`, `VONA_VOLCANO`.

**To a stream or a writer.** `IwxxmGeoJsonExporter.ExportTo(document, TextWriter | Stream, options)` and `ExportToAsync(...)` write the text of `Export` to a destination (UTF-8 without a byte order mark for a stream) and return the number of characters or bytes written. The text is produced in full before anything is written (it is not streamed token by token), so a failed export writes nothing and returns the failure of `Export`; the destination is neither flushed nor disposed, and an error of the destination is an `IOException`, not an export failure. A stream that is not writable (read-only or closed) is such an error: an `IOException` ("not writable"), raised before anything is produced. `ExportToAsync` validates its arguments at the call (`ArgumentNullException` is thrown by the call, not through the returned task); a cancelled `CancellationToken` raises `OperationCanceledException` (it is never a failed `Result`), checked before the text is produced and before it is written, so a token cancelled before the call writes nothing; a cancellation during the write to a stream can leave it partly written, and a `TextWriter` write cannot be cancelled once started.

**Schema `$id`.** Every schema has the `$id` `urn:iwxxm.net:geojson-properties:1:{name}`, where `{name}` is the `featureType` (`METAR_OBSERVATION`) or `metadata`, and `1` is the version of the properties contract. The version is raised when a document that conformed to the earlier schema can stop conforming in a way that a reader can notice: a key is removed or renamed, its JSON type or `format` changes, a key becomes required, or the `const` of a `featureType` changes. Adding an optional key is not a change of version, but the schemas have `additionalProperties: false`, so a document of a newer library can fail an older copy of the schema: validate with the schemas of the library version that wrote the document (`GeoJsonSchemas.GetSchema`), and read the `CHANGELOG` for the keys that each version adds.

- A feature of a polygon whose interior rings were dropped at the antimeridian carries `droppedInteriorRings` (the number of rings), in any feature type with a polygon.

---

## GeoPackage tables and columns

The optional package `Iwxxm.Net.Export.GeoPackage` writes an OGC GeoPackage (see [section 8B of the guide](GUIDE.md#8b-geopackage-export) for the API, the options and the notes for .NET Framework). This section is the layout of the file. Every table is in WGS 84 (EPSG:4326, x = longitude, y = latitude), and rows are written in the order of the features of the GeoJSON export, so `fid` follows that order (1, 2, 3, ...) within a table.

### File header and mandatory tables

| Item | Value |
| :--- | :--- |
| `application_id` | `0x47504B47` (`GPKG`) |
| `user_version` | `10400` for `GeoPackageVersion.Version14` (default), `10300` for `Version13` |
| `gpkg_spatial_ref_sys` | Three rows: `-1` (undefined Cartesian), `0` (undefined geographic) and `4326` (WGS 84, `EPSG`, the WKT 1 definition) |
| `gpkg_contents` | One row per data table and, with the typed views, per view. `identifier` is the table or view name. Features tables: `data_type` `features`, `srs_id` 4326, `min_x`, `min_y`, `max_x`, `max_y` the plain minimum and maximum of the stored coordinates. Attributes tables: `data_type` `attributes`, `srs_id` 0, extent `NULL`. `last_change` is `yyyy-MM-ddTHH:mm:ss.fffZ` in UTC: the `LastChangeUtc` option, else the issue time of the document, else `1970-01-01T00:00:00.000Z`. |
| `gpkg_geometry_columns` | One row per features table and per view: column `geom`, the geometry type name of the table, `srs_id` 4326, `z` 0, `m` 0 |

Written only with `GeoPackageContent.SchemaExtension` (on by default): `gpkg_extensions`, `gpkg_data_columns` and `gpkg_data_column_constraints` (see [The schema extension](#the-schema-extension-gpkg_schema)). Never written: `gpkg_metadata` and its reference table, `gpkg_ogr_contents`, triggers, R-tree index tables, tile and raster tables.

### Data tables

| Table | `gpkg_contents.data_type` | Geometry column | Rows |
| :--- | :--- | :--- | :--- |
| `iwxxm_points` | `features` | `geom POINT NOT NULL` | Features with a point geometry. Created only when it has rows. |
| `iwxxm_lines` | `features` | `geom MULTILINESTRING NOT NULL` | Features with a line geometry (a `LineString` is stored as a `MultiLineString` of one member). Created only when it has rows. |
| `iwxxm_polygons` | `features` | `geom MULTIPOLYGON NOT NULL` | Features with a polygon geometry (a `Polygon` is stored as a `MultiPolygon` of one member; circles are the densified polygons of the GeoJSON export). Created only when it has rows. |
| `iwxxm_attributes` | `attributes` | none | Features that have no geometry. Always created, possibly empty. |
| `iwxxm_reports` | `attributes` | none | One row per report: a standalone report gives one row, a bulletin one per contained report. |
| `iwxxm_metadata` | `attributes` | none | Key/value rows of the file. |

### Columns of the feature and attribute tables

`iwxxm_points`, `iwxxm_lines`, `iwxxm_polygons` and `iwxxm_attributes` share these columns (`iwxxm_attributes` has no `geom`):

| Column | Type | Content |
| :--- | :--- | :--- |
| `fid` | `INTEGER PRIMARY KEY NOT NULL` | Row id, in feature order. |
| `geom` | `POINT`, `MULTILINESTRING` or `MULTIPOLYGON`, `NOT NULL` | `StandardGeoPackageBinary`: header `GP`, version 0, flags `0x01` for a point (little-endian, no envelope) or `0x03` for lines and polygons (little-endian, envelope `[minx, maxx, miny, maxy]`), SRS id 4326, then little-endian WKB. 2D only. |
| `feature_id` | `TEXT` | The GeoJSON feature `id`; `NULL` when the feature has none. |
| `feature_type` | `TEXT` | The `featureType` property (for example `METAR_OBSERVATION`, `SIGMET_EVOLVING_VOLUME`, `JETSTREAM`). |
| `report_id` | `TEXT` | The `reportId` property: the id of the report the feature belongs to. |
| `report_type` | `TEXT` | The `reportType` property: the name of `IwxxmReportType` (for example `Metar`, `TropicalCycloneSigmet`). |
| `bulletin_identifier` | `TEXT` | The bulletin identifier for a feature of a report inside a bulletin; `NULL` otherwise. |
| `issue_time_utc` | `DATETIME` | The `issueTimeUtc` property as `yyyy-MM-ddTHH:mm:ss.fffZ`; `NULL` when absent. |
| `valid_from_utc` | `DATETIME` | The `validFromUtc` property in the same format; `NULL` when the property is absent: the feature belongs to a report that has no validity period (VAA, TCA, VONA, QVACI, space weather, METAR, SPECI) or does not state this bound. |
| `valid_until_utc` | `DATETIME` | The `validUntilUtc` property, with the same rules. |
| `properties` | `TEXT NOT NULL` | The GeoJSON `properties` object as compact JSON, the same text and key order as the GeoJSON export (a negative zero is `-0` on .NET and `0` on .NET Framework and Mono, as in the GeoJSON export). Properties whose value is null are omitted, and a non-finite number is written as `null`, as there. |

The columns `feature_type`, `report_id`, `report_type`, `bulletin_identifier`, `issue_time_utc`, `valid_from_utc` and `valid_until_utc` are read from the same properties object that is written to `properties`, so the column and the JSON cannot disagree. A feature that lacks one of those properties leaves its column `NULL`.

### `iwxxm_reports`

| Column | Type | Content |
| :--- | :--- | :--- |
| `fid` | `INTEGER PRIMARY KEY NOT NULL` | Row id, in report order. |
| `report_id` | `TEXT NOT NULL` | The report id. |
| `report_type` | `TEXT NOT NULL` | The `IwxxmReportType` name. |
| `report_status` | `TEXT NOT NULL` | The report status code (for example `NORMAL`). |
| `permissible_usage` | `TEXT NOT NULL` | The permissible usage code (for example `OPERATIONAL`). |
| `permissible_usage_reason` | `TEXT` | The permissible usage reason code (`TEST` or `EXERCISE`) when the report has one; `NULL` otherwise. The same value as `permissibleUsageReason` in the GeoJSON metadata of that report. |
| `permissible_usage_supplementary` | `TEXT` | The free supplementary text of the permissible usage when the report has one; `NULL` otherwise (`permissibleUsageSupplementary` in the GeoJSON metadata). |
| `issue_time_utc` | `DATETIME NOT NULL` | The issue time, `yyyy-MM-ddTHH:mm:ss.fffZ`. |
| `valid_from_utc` | `DATETIME` | The start of the validity period of this report (`Sigwx`, `Sigmet`, `Airmet` and `Taf`: `ValidFromUtc`), in the same format; `NULL` when the report has no validity period in the model or does not state the start. In a bulletin it is the period of that report, never of the bulletin. The period of a cancelled report is not used. |
| `valid_until_utc` | `DATETIME` | The end of the validity period of this report (`ValidUntilUtc`), with the same rules. |
| `bulletin_identifier` | `TEXT` | The bulletin identifier, for a report inside a bulletin; `NULL` otherwise. |
| `lower_elevation` | `REAL` | The lower vertical bound of a SIGWX chart (`boundingVolume/ElevatedEnvelope`, or `lowerLimit` of the compact format) as reported, without conversion (`lowerElevation` in the GeoJSON metadata); `NULL` for a special value or a nil bound, and for every report that is not a SIGWX chart. The columns below are `NULL` in the same cases. |
| `lower_elevation_uom` | `TEXT` | The unit as reported (`FL`, `FT`, `M`, `km`, `SM`); `lowerElevationUom`. |
| `lower_elevation_reference` | `TEXT` | The vertical reference as reported (`SFC`, `MSL`, `W84`, `STD`, `OTHER`); `NULL` when the chart reports none, it is never assumed; `lowerElevationReference`. |
| `lower_elevation_special_value` | `TEXT` | `GND`, `UNL`, `FLOOR` or `CEILING` when the bound is not a number; `lowerElevationSpecialValue`. |
| `lower_elevation_nil_reason` | `TEXT` | The nil reason when the bound is nil, as the GeoJSON writes it (`lowerElevationNilReason`). |
| `lower_elevation_fl` | `REAL` | The flight level number when the bound is a standard-pressure level (a `STD` reference), the same rule as the GeoJSON `lowerElevationFlightLevel` (`100` for `FL100`); otherwise `NULL`, so a flight level against `MSL` has no `_fl`. |
| `upper_elevation` | `REAL` | The upper vertical bound of a SIGWX chart (`boundingVolume/ElevatedEnvelope`, or `upperLimit` of the compact format) as reported, without conversion (`upperElevation` in the GeoJSON metadata); `NULL` for a special value or a nil bound, and for every report that is not a SIGWX chart. The columns below are `NULL` in the same cases. |
| `upper_elevation_uom` | `TEXT` | The unit as reported (`FL`, `FT`, `M`, `km`, `SM`); `upperElevationUom`. |
| `upper_elevation_reference` | `TEXT` | The vertical reference as reported (`SFC`, `MSL`, `W84`, `STD`, `OTHER`); `NULL` when the chart reports none, it is never assumed; `upperElevationReference`. |
| `upper_elevation_special_value` | `TEXT` | `GND`, `UNL`, `FLOOR` or `CEILING` when the bound is not a number; `upperElevationSpecialValue`. |
| `upper_elevation_nil_reason` | `TEXT` | The nil reason when the bound is nil, as the GeoJSON writes it (`upperElevationNilReason`). |
| `upper_elevation_fl` | `REAL` | The flight level number when the bound is a standard-pressure level (a `STD` reference), the same rule as the GeoJSON `upperElevationFlightLevel` (`100` for `FL100`); otherwise `NULL`, so a flight level against `MSL` has no `_fl`. |

The vertical bounds of a SIGWX chart are kept in `iwxxm_reports` and not in a feature table, because a chart without any feature (NO DATA) has no feature to carry them. In a bulletin each `Sigwx` member has its own row, which matches the `metadata.sigwxReports` entries of the GeoJSON export.

### `iwxxm_metadata`

| Column | Type | Content |
| :--- | :--- | :--- |
| `fid` | `INTEGER PRIMARY KEY NOT NULL` | Row id. |
| `key` | `TEXT NOT NULL UNIQUE` | One of the keys below. |
| `value` | `TEXT NOT NULL` | The value. |

| Key | Value |
| :--- | :--- |
| `geopackage_version` | `1.3` or `1.4` |
| `library_version` | The version of `Iwxxm.Net.Export.GeoPackage` that wrote the file |
| `source_document_id` | The id of the exported document |
| `source_document_type` | The `IwxxmReportType` name of the document (`MeteorologicalBulletin` for a bulletin) |
| `bulletin_identifier` | Only for a bulletin that has a non-blank identifier |
| `report_count` | The number of rows of `iwxxm_reports` |

The rows are written in the order of the table above: five rows, or six for a bulletin that has a non-blank identifier (a bulletin with a blank identifier gets the five rows).

### Typed views (`iwxxm_v_*`)

Written with `GeoPackageContent.TypedViews`, which is on by default. A typed view is a SQL view over one of the geometry tables that selects the features of one group of feature types and exposes the properties of those features as typed columns, so that a GIS can filter and style them without JSON expressions. The base tables are not changed and stay the source of truth: they are the same, row for row, with and without the views.

| Rule | What it means |
| :--- | :--- |
| Which views exist | One view per row of the table below, created only when the document has features of its feature types (like a geometry table, a view with no rows is not created) and after the data tables, in the same transaction. The set of views and the columns of a view are fixed in the library and never depend on the document: two files have the same columns for the same view. |
| Registration | Each view is a feature layer: a `gpkg_contents` row with `data_type` `features`, `identifier` the view name, `srs_id` 4326, the `last_change` of the file and the plain minimum and maximum of the geometries **of the rows of the view** (not a copy of the table's extent), and a `gpkg_geometry_columns` row with `geom`, the geometry type name of its base table, `srs_id` 4326, `z` 0 and `m` 0. The standard allows a feature layer to be a view (Requirements 14, 18, 24 and 150 of 1.3.1 and 1.4: the first column is an `INTEGER` with unique values, here the `fid` of the base table); the `gpkg_geometry_columns` row goes beyond Requirement 22, which speaks of a data table, and is read by GDAL and QGIS. |
| First columns | The ten fixed columns of the base table: `fid`, `geom`, `feature_id`, `feature_type`, `report_id`, `report_type`, `bulletin_identifier`, `issue_time_utc`, `valid_from_utc` and `valid_until_utc`, as they are in the base table (`DATETIME` for the three times). |
| Typed columns | One column for every property key that the GeoJSON builders write for the feature types of the view, in the order the builder writes them, between the fixed columns and `properties`. The name is the snake_case form of the key (`firDesignator` is `fir_designator`). Every expression is `CAST(json_extract(properties, '$.key') AS type)` with `type` `REAL`, `INTEGER` or `TEXT` (the validator of GDAL accepts a view column only when its type is visible; SQLite shows `INTEGER` as `INT` and GDAL reads it as `Integer64`). A column is `NULL` when the key is absent. |
| `properties` | The last column of every view: the complete JSON, the same text as in the base table, so nothing is ever lost. |
| As reported | The number or text of the key, unchanged. A measure has its unit next to it as reported, `<name>_uom`; a vertical limit also `<name>_reference` (`SFC`, `MSL`, `W84`, `STD`, `OTHER`), `<name>_special_value` (`GND`, `UNL`, `FLOOR`, `CEILING`: the limit is not a number, and the number column is then `NULL`) and `<name>_nil_reason`. A special value is never silently a `NULL`: it is in its own column. |
| Normalised (`_kt`, `_fl`, `_m`) | Computed only where the conversion is exact, from the reported value and unit, and `NULL` for any other unit (never a guess). **Speed** `<name>_kt` in knots: `[kn_i]` as it is, `m/s` times 3600/1852, `km/h` times 1000/1852 (1 kt is exactly 1852/3600 m/s; the units are those the library emits). **Level** `<name>_fl` in flight levels **only when the reported unit is `FL`** (the reference is not looked at: the Met Office writes `FL` with a `MSL` reference); a height in metres or feet is never converted to a flight level, because a height above mean sea level is not a pressure altitude. **Length** `<name>_m` in metres: `M` as it is, `FT` and `[ft_i]` times 0.3048, `km` times 1000, `[nmi_i]` times 1852, `[mi_i]` times 1609.344; `FL` and `SM` give `NULL`. With a `STD` reference the metres are a pressure altitude, not a geometric height. The factors are exact by definition; the result is a floating point number. |
| Instants | A property that is an instant (`phenomenonTimeUtc`, `observationTimeUtc`) is the ISO 8601 text of the property rewritten as the `DATETIME` text of the base tables, `yyyy-MM-ddTHH:mm:ss.fffZ` in UTC, but its **type is `TEXT`**: a column made by an expression cannot be declared `DATETIME` in SQLite (a `CAST` to `DATETIME` is a number and corrupts the text), so GDAL and QGIS show it as text; the text sorts and compares correctly, and `to_datetime()` in QGIS reads it. Instants are written with millisecond precision; a finer fraction is rounded in the view, so the value can differ by up to 1 ms from the truncated base column (nothing tests this case). The fixed time columns are real `DATETIME` columns. |
| Booleans | `INTEGER`: 1 for true, 0 for false, `NULL` when the key is absent. |
| Lists | A property that is an array (`presentWeatherUris`, `locationIndicatorUris`, `surfaceVisibilityCauseUris`, `center`) is the JSON fragment as `TEXT`, which `json_extract` and `json_each` read. |
| Circle centre | The `center` array of a view with a circle is kept as JSON text in `center`, and its two numbers are also the `REAL` columns `center_lon` (`$.center[0]`) and `center_lat` (`$.center[1]`), the values as they are with no conversion (WGS 84 decimal degrees); both are `NULL` when the area was not a circle. |
| Not promoted | Keys that have no column, each with a reason (the table after this one). They stay in `properties`. A test fails when a key that a builder writes is neither a column nor in that list, and when the registry names a key that no builder writes. |
| Requirement | The views read `properties` with SQLite's JSON functions (`json_extract`, on by default in SQLite 3.38 and later and in the SQLite of `Microsoft.Data.Sqlite`). **A reader whose SQLite has no JSON functions cannot read the views**, and it may refuse the whole file (not tested). Write the file without `GeoPackageContent.TypedViews` for such a reader. A view is read only: do not edit through it. |

| Not promoted | Where | Reason |
| :--- | :--- | :--- |
| `<name>FlightLevel` (for example `levelFlightLevel`) | every vertical limit | The flight level that the library derives from the value, the unit and the reference (a `STD` reference with `FL` or `FT`). `<name>_fl` carries the flight level of a value reported in `FL` only, by decision, so this derived text stays in `properties`. |
| `circleSegments` | the polygon views of a feature built from a surface | The fixed number of segments of the polygon that approximates a circle: it describes how the polygon was built, not what the feature is. |
| `patchCount` | `iwxxm_v_clouds`, `iwxxm_v_turbulence`, `iwxxm_v_icing` | The number of patches that became the polygons of one multipolygon: a note on the geometry. |
| `droppedInteriorRings` | every polygon view | The number of interior rings that could not be written: a note on the geometry. |

Features without a geometry are in `iwxxm_attributes` and have no view. A view that has the features of two geometry tables would need one view per table; none does today.

The views, in the order they are written:

| View | Geometry (base table) | Feature types | Columns |
| :--- | :--- | :--- | ---: |
| [`iwxxm_v_jetstream_axes`](#iwxxm_v_jetstream_axes) | `MULTILINESTRING` (`iwxxm_lines`) | `JETSTREAM` | 21 |
| [`iwxxm_v_jetstream_symbols`](#iwxxm_v_jetstream_symbols) | `POINT` (`iwxxm_points`) | `JETSTREAM_CORE_POINT` | 36 |
| [`iwxxm_v_clouds`](#iwxxm_v_clouds) | `MULTIPOLYGON` (`iwxxm_polygons`) | `CLOUD` | 37 |
| [`iwxxm_v_turbulence`](#iwxxm_v_turbulence) | `MULTIPOLYGON` (`iwxxm_polygons`) | `TURBULENCE` | 34 |
| [`iwxxm_v_icing`](#iwxxm_v_icing) | `MULTIPOLYGON` (`iwxxm_polygons`) | `AIRFRAME_ICING` | 34 |
| [`iwxxm_v_tropopause_contours`](#iwxxm_v_tropopause_contours) | `MULTIPOLYGON` (`iwxxm_polygons`) | `TROPOPAUSE_CONTOUR` | 19 |
| [`iwxxm_v_tropopause_spot_heights`](#iwxxm_v_tropopause_spot_heights) | `POINT` (`iwxxm_points`) | `TROPOPAUSE_SPOT_HEIGHT` | 19 |
| [`iwxxm_v_volcanoes`](#iwxxm_v_volcanoes) | `POINT` (`iwxxm_points`) | `VOLCANO` | 24 |
| [`iwxxm_v_tropical_cyclones`](#iwxxm_v_tropical_cyclones) | `POINT` (`iwxxm_points`) | `TROPICAL_CYCLONE` | 12 |
| [`iwxxm_v_sandstorms`](#iwxxm_v_sandstorms) | `POINT` (`iwxxm_points`) | `SANDSTORM` | 11 |
| [`iwxxm_v_radiation_incidents`](#iwxxm_v_radiation_incidents) | `POINT` (`iwxxm_points`) | `RADIATION_INCIDENT` | 12 |
| [`iwxxm_v_sigmet_volumes`](#iwxxm_v_sigmet_volumes) | `MULTIPOLYGON` (`iwxxm_polygons`) | `SIGMET_EVOLVING_VOLUME`, `SIGMET_FORECAST_VOLUME` | 41 |
| [`iwxxm_v_airmet_volumes`](#iwxxm_v_airmet_volumes) | `MULTIPOLYGON` (`iwxxm_polygons`) | `AIRMET_EVOLVING_VOLUME` | 64 |
| [`iwxxm_v_erupting_volcanoes`](#iwxxm_v_erupting_volcanoes) | `POINT` (`iwxxm_points`) | `ERUPTING_VOLCANO` | 15 |
| [`iwxxm_v_tropical_cyclone_centres`](#iwxxm_v_tropical_cyclone_centres) | `POINT` (`iwxxm_points`) | `TROPICAL_CYCLONE_CENTRE` | 14 |
| [`iwxxm_v_vona_volcanoes`](#iwxxm_v_vona_volcanoes) | `POINT` (`iwxxm_points`) | `VONA_VOLCANO` | 31 |
| [`iwxxm_v_ash_concentration_clouds`](#iwxxm_v_ash_concentration_clouds) | `MULTIPOLYGON` (`iwxxm_polygons`) | `ASH_CONCENTRATION_CLOUD` | 28 |
| [`iwxxm_v_vaa_ash_clouds`](#iwxxm_v_vaa_ash_clouds) | `MULTIPOLYGON` (`iwxxm_polygons`) | `OBSERVED_ASH_CLOUD`, `FORECAST_ASH_CLOUD` | 38 |
| [`iwxxm_v_tca_positions`](#iwxxm_v_tca_positions) | `POINT` (`iwxxm_points`) | `TC_OBSERVATION`, `TC_FORECAST` | 18 |
| [`iwxxm_v_tca_cumulonimbus_clouds`](#iwxxm_v_tca_cumulonimbus_clouds) | `MULTIPOLYGON` (`iwxxm_polygons`) | `TC_CUMULONIMBUS_CLOUD` | 33 |
| [`iwxxm_v_tca_tracks`](#iwxxm_v_tca_tracks) | `MULTILINESTRING` (`iwxxm_lines`) | `TC_TRACK` | 13 |
| [`iwxxm_v_space_weather_regions`](#iwxxm_v_space_weather_regions) | `MULTIPOLYGON` (`iwxxm_polygons`) | `SPACE_WEATHER_REGION` | 37 |
| [`iwxxm_v_aerodrome_observations`](#iwxxm_v_aerodrome_observations) | `POINT` (`iwxxm_points`) | `METAR_OBSERVATION`, `SPECI_OBSERVATION` | 29 |
| [`iwxxm_v_taf_forecasts`](#iwxxm_v_taf_forecasts) | `POINT` (`iwxxm_points`) | `TAF_FORECAST` | 16 |

The columns of every view, after the ten fixed ones and before `properties`. The `Alias` and `Description` columns are the `name` and `description` that `gpkg_data_columns` holds for the column (with the schema extension); the fixed columns and `properties` have the text of the table above.

#### `iwxxm_v_jetstream_axes`

SIGWX jet stream axes (lines). Selects `JETSTREAM` from `iwxxm_lines`; 21 columns (10 fixed, 10 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `core_level` | REAL | `coreLevel` | as reported | Core level | Core level, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `core_level_uom` | TEXT | `coreLevelUom` | as reported | Core level unit | Unit of core level as reported (FL, FT, M, km or SM) |
| `core_level_reference` | TEXT | `coreLevelReference` | as reported | Core level reference | Vertical reference of core level as reported (SFC, MSL, W84, STD or OTHER) |
| `core_level_special_value` | TEXT | `coreLevelSpecialValue` | as reported | Core level special | Special value of core level when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `core_level_nil_reason` | TEXT | `coreLevelNilReason` | as reported | Core level nil reason | Nil reason of core level when the report states it as nil; NULL otherwise |
| `core_level_fl` | REAL | `coreLevel`, `coreLevelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Core level (FL) | Core level as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `core_level_m` | REAL | `coreLevel`, `coreLevelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Core level (m) | Core level in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `max_wind_speed` | REAL | `maxWindSpeed` | as reported | Max wind speed | Max wind speed, value as reported (read it with the unit column) |
| `max_wind_speed_uom` | TEXT | `maxWindSpeedUom` | as reported | Max wind speed unit | Unit of max wind speed as reported: [kn_i], m/s or km/h |
| `max_wind_kt` | REAL | `maxWindSpeed`, `maxWindSpeedUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Max wind speed (kt) | Max wind speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |

Not promoted: `coreLevelFlightLevel`.

#### `iwxxm_v_jetstream_symbols`

SIGWX jet stream wind symbols at the core points (points). Selects `JETSTREAM_CORE_POINT` from `iwxxm_points`; 36 columns (10 fixed, 25 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `parent_jet_stream_id` | TEXT | `parentJetStreamId` | as reported | Jet stream ID | Identifier of the jet stream the symbol belongs to (feature_id of its axis) |
| `level` | REAL | `level` | as reported | Level value | Level, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `level_uom` | TEXT | `levelUom` | as reported | Level unit | Unit of level as reported (FL, FT, M, km or SM) |
| `level_reference` | TEXT | `levelReference` | as reported | Level reference | Vertical reference of level as reported (SFC, MSL, W84, STD or OTHER) |
| `level_special_value` | TEXT | `levelSpecialValue` | as reported | Level special | Special value of level when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `level_nil_reason` | TEXT | `levelNilReason` | as reported | Level nil reason | Nil reason of level when the report states it as nil; NULL otherwise |
| `level_fl` | REAL | `level`, `levelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Level (FL) | Level as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `level_m` | REAL | `level`, `levelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Level (m) | Level in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `wind_speed` | REAL | `windSpeed` | as reported | Wind speed | Wind speed, value as reported (read it with the unit column) |
| `wind_speed_uom` | TEXT | `windSpeedUom` | as reported | Wind speed unit | Unit of wind speed as reported: [kn_i], m/s or km/h |
| `wind_kt` | REAL | `windSpeed`, `windSpeedUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Wind speed (kt) | Wind speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `lower_isotach_level` | REAL | `lowerIsotachLevel` | as reported | Lower isotach | Lower isotach, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_isotach_level_uom` | TEXT | `lowerIsotachLevelUom` | as reported | Lower isotach unit | Unit of lower isotach as reported (FL, FT, M, km or SM) |
| `lower_isotach_level_reference` | TEXT | `lowerIsotachLevelReference` | as reported | Lower isotach reference | Vertical reference of lower isotach as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_isotach_level_special_value` | TEXT | `lowerIsotachLevelSpecialValue` | as reported | Lower isotach special | Special value of lower isotach when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_isotach_level_nil_reason` | TEXT | `lowerIsotachLevelNilReason` | as reported | Lower isotach nil reason | Nil reason of lower isotach when the report states it as nil; NULL otherwise |
| `lower_isotach_level_fl` | REAL | `lowerIsotachLevel`, `lowerIsotachLevelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower isotach (FL) | Lower isotach as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_isotach_level_m` | REAL | `lowerIsotachLevel`, `lowerIsotachLevelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower isotach (m) | Lower isotach in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_isotach_level` | REAL | `upperIsotachLevel` | as reported | Upper isotach | Upper isotach, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_isotach_level_uom` | TEXT | `upperIsotachLevelUom` | as reported | Upper isotach unit | Unit of upper isotach as reported (FL, FT, M, km or SM) |
| `upper_isotach_level_reference` | TEXT | `upperIsotachLevelReference` | as reported | Upper isotach reference | Vertical reference of upper isotach as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_isotach_level_special_value` | TEXT | `upperIsotachLevelSpecialValue` | as reported | Upper isotach special | Special value of upper isotach when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_isotach_level_nil_reason` | TEXT | `upperIsotachLevelNilReason` | as reported | Upper isotach nil reason | Nil reason of upper isotach when the report states it as nil; NULL otherwise |
| `upper_isotach_level_fl` | REAL | `upperIsotachLevel`, `upperIsotachLevelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper isotach (FL) | Upper isotach as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_isotach_level_m` | REAL | `upperIsotachLevel`, `upperIsotachLevelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper isotach (m) | Upper isotach in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |

Not promoted: `levelFlightLevel`, `lowerIsotachLevelFlightLevel`, `upperIsotachLevelFlightLevel`.

#### `iwxxm_v_clouds`

SIGWX cloud areas (polygons). Selects `CLOUD` from `iwxxm_polygons`; 37 columns (10 fixed, 26 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `cloud_amount_uri` | TEXT | `cloudAmountUri` | as reported | Amount URI | Code list URI of the cloud amount (distribution) |
| `distribution_code` | TEXT | `distributionCode` | as reported | Distribution | Name of the cloud distribution code, for example OCNL or FRQ; Unknown when not reported |
| `distribution_numeric_code` | INTEGER | `distributionNumericCode` | as reported | Distribution number | WMO numeric code of the cloud distribution |
| `cloud_type_uri` | TEXT | `cloudTypeUri` | as reported | Type URI | Code list URI of the cloud type |
| `type_code` | TEXT | `typeCode` | as reported | Cloud type | Name of the cloud type code, for example CB; Unknown when not reported |
| `type_numeric_code` | INTEGER | `typeNumericCode` | as reported | Type number | WMO numeric code of the cloud type |
| `base` | REAL | `base` | as reported | Base value | Base, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `base_uom` | TEXT | `baseUom` | as reported | Base unit | Unit of base as reported (FL, FT, M, km or SM) |
| `base_reference` | TEXT | `baseReference` | as reported | Base reference | Vertical reference of base as reported (SFC, MSL, W84, STD or OTHER) |
| `base_special_value` | TEXT | `baseSpecialValue` | as reported | Base special | Special value of base when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `base_nil_reason` | TEXT | `baseNilReason` | as reported | Base nil reason | Nil reason of base when the report states it as nil; NULL otherwise |
| `base_fl` | REAL | `base`, `baseUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Base (FL) | Base as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `base_m` | REAL | `base`, `baseUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Base (m) | Base in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `top` | REAL | `top` | as reported | Top value | Top, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `top_uom` | TEXT | `topUom` | as reported | Top unit | Unit of top as reported (FL, FT, M, km or SM) |
| `top_reference` | TEXT | `topReference` | as reported | Top reference | Vertical reference of top as reported (SFC, MSL, W84, STD or OTHER) |
| `top_special_value` | TEXT | `topSpecialValue` | as reported | Top special | Special value of top when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `top_nil_reason` | TEXT | `topNilReason` | as reported | Top nil reason | Nil reason of top when the report states it as nil; NULL otherwise |
| `top_fl` | REAL | `top`, `topUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Top (FL) | Top as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `top_m` | REAL | `top`, `topUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Top (m) | Top in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `baseFlightLevel`, `topFlightLevel`, `circleSegments`, `patchCount`, `droppedInteriorRings`.

#### `iwxxm_v_turbulence`

SIGWX turbulence areas (polygons). Selects `TURBULENCE` from `iwxxm_polygons`; 34 columns (10 fixed, 23 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `degree_uri` | TEXT | `degreeUri` | as reported | Degree URI | Code list URI of the turbulence degree |
| `degree` | TEXT | `degree` | as reported | Degree code | Name of the turbulence degree code, for example MODERATE or SEVERE; Unknown when not reported |
| `degree_numeric_code` | INTEGER | `degreeNumericCode` | as reported | Degree number | WMO numeric code of the turbulence degree |
| `base` | REAL | `base` | as reported | Base value | Base, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `base_uom` | TEXT | `baseUom` | as reported | Base unit | Unit of base as reported (FL, FT, M, km or SM) |
| `base_reference` | TEXT | `baseReference` | as reported | Base reference | Vertical reference of base as reported (SFC, MSL, W84, STD or OTHER) |
| `base_special_value` | TEXT | `baseSpecialValue` | as reported | Base special | Special value of base when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `base_nil_reason` | TEXT | `baseNilReason` | as reported | Base nil reason | Nil reason of base when the report states it as nil; NULL otherwise |
| `base_fl` | REAL | `base`, `baseUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Base (FL) | Base as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `base_m` | REAL | `base`, `baseUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Base (m) | Base in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `top` | REAL | `top` | as reported | Top value | Top, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `top_uom` | TEXT | `topUom` | as reported | Top unit | Unit of top as reported (FL, FT, M, km or SM) |
| `top_reference` | TEXT | `topReference` | as reported | Top reference | Vertical reference of top as reported (SFC, MSL, W84, STD or OTHER) |
| `top_special_value` | TEXT | `topSpecialValue` | as reported | Top special | Special value of top when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `top_nil_reason` | TEXT | `topNilReason` | as reported | Top nil reason | Nil reason of top when the report states it as nil; NULL otherwise |
| `top_fl` | REAL | `top`, `topUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Top (FL) | Top as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `top_m` | REAL | `top`, `topUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Top (m) | Top in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `baseFlightLevel`, `topFlightLevel`, `circleSegments`, `patchCount`, `droppedInteriorRings`.

#### `iwxxm_v_icing`

SIGWX airframe icing areas (polygons). Selects `AIRFRAME_ICING` from `iwxxm_polygons`; 34 columns (10 fixed, 23 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `degree_uri` | TEXT | `degreeUri` | as reported | Degree URI | Code list URI of the icing degree |
| `degree` | TEXT | `degree` | as reported | Degree code | Name of the icing degree code, for example MODERATE or SEVERE; Unknown when not reported |
| `degree_numeric_code` | INTEGER | `degreeNumericCode` | as reported | Degree number | WMO numeric code of the icing degree |
| `base` | REAL | `base` | as reported | Base value | Base, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `base_uom` | TEXT | `baseUom` | as reported | Base unit | Unit of base as reported (FL, FT, M, km or SM) |
| `base_reference` | TEXT | `baseReference` | as reported | Base reference | Vertical reference of base as reported (SFC, MSL, W84, STD or OTHER) |
| `base_special_value` | TEXT | `baseSpecialValue` | as reported | Base special | Special value of base when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `base_nil_reason` | TEXT | `baseNilReason` | as reported | Base nil reason | Nil reason of base when the report states it as nil; NULL otherwise |
| `base_fl` | REAL | `base`, `baseUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Base (FL) | Base as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `base_m` | REAL | `base`, `baseUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Base (m) | Base in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `top` | REAL | `top` | as reported | Top value | Top, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `top_uom` | TEXT | `topUom` | as reported | Top unit | Unit of top as reported (FL, FT, M, km or SM) |
| `top_reference` | TEXT | `topReference` | as reported | Top reference | Vertical reference of top as reported (SFC, MSL, W84, STD or OTHER) |
| `top_special_value` | TEXT | `topSpecialValue` | as reported | Top special | Special value of top when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `top_nil_reason` | TEXT | `topNilReason` | as reported | Top nil reason | Nil reason of top when the report states it as nil; NULL otherwise |
| `top_fl` | REAL | `top`, `topUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Top (FL) | Top as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `top_m` | REAL | `top`, `topUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Top (m) | Top in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `baseFlightLevel`, `topFlightLevel`, `circleSegments`, `patchCount`, `droppedInteriorRings`.

#### `iwxxm_v_tropopause_contours`

SIGWX tropopause height contours (polygons). Selects `TROPOPAUSE_CONTOUR` from `iwxxm_polygons`; 19 columns (10 fixed, 8 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `level_modification` | TEXT | `levelModification` | as reported | Level modification | How the level is to be read: the level type of the tropopause (for example a maximum or a minimum) |
| `level` | REAL | `level` | as reported | Level value | Level, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `level_uom` | TEXT | `levelUom` | as reported | Level unit | Unit of level as reported (FL, FT, M, km or SM) |
| `level_reference` | TEXT | `levelReference` | as reported | Level reference | Vertical reference of level as reported (SFC, MSL, W84, STD or OTHER) |
| `level_special_value` | TEXT | `levelSpecialValue` | as reported | Level special | Special value of level when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `level_nil_reason` | TEXT | `levelNilReason` | as reported | Level nil reason | Nil reason of level when the report states it as nil; NULL otherwise |
| `level_fl` | REAL | `level`, `levelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Level (FL) | Level as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `level_m` | REAL | `level`, `levelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Level (m) | Level in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |

Not promoted: `levelFlightLevel`, `droppedInteriorRings`.

#### `iwxxm_v_tropopause_spot_heights`

SIGWX tropopause spot heights (points). Selects `TROPOPAUSE_SPOT_HEIGHT` from `iwxxm_points`; 19 columns (10 fixed, 8 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `level_modification` | TEXT | `levelModification` | as reported | Level modification | How the level is to be read: the level type of the tropopause (for example a maximum or a minimum) |
| `level` | REAL | `level` | as reported | Level value | Level, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `level_uom` | TEXT | `levelUom` | as reported | Level unit | Unit of level as reported (FL, FT, M, km or SM) |
| `level_reference` | TEXT | `levelReference` | as reported | Level reference | Vertical reference of level as reported (SFC, MSL, W84, STD or OTHER) |
| `level_special_value` | TEXT | `levelSpecialValue` | as reported | Level special | Special value of level when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `level_nil_reason` | TEXT | `levelNilReason` | as reported | Level nil reason | Nil reason of level when the report states it as nil; NULL otherwise |
| `level_fl` | REAL | `level`, `levelUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Level (FL) | Level as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `level_m` | REAL | `level`, `levelUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Level (m) | Level in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |

Not promoted: `levelFlightLevel`.

#### `iwxxm_v_volcanoes`

Volcano positions of SIGWX, volcanic ash concentration (QVACI) and volcanic ash advisory reports (points). Selects `VOLCANO` from `iwxxm_points`; 24 columns (10 fixed, 13 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `name` | TEXT | `name` | as reported | Volcano name | Name of the volcano |
| `iavcei_number` | TEXT | `iavceiNumber` | as reported | IAVCEI number | IAVCEI number of the volcano, as text |
| `activity_status` | TEXT | `activityStatus` | as reported | Activity status | Activity status of the volcano (QVACI), for example Erupting |
| `source_elevation` | REAL | `sourceElevation` | as reported | Elevation | Elevation, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `source_elevation_uom` | TEXT | `sourceElevationUom` | as reported | Elevation unit | Unit of elevation as reported (FL, FT, M, km or SM, or a length unit: m, [ft_i], [nmi_i], [mi_i]) |
| `source_elevation_reference` | TEXT | `sourceElevationReference` | as reported | Elevation reference | Vertical reference of elevation as reported (SFC, MSL, W84, STD or OTHER) |
| `source_elevation_special_value` | TEXT | `sourceElevationSpecialValue` | as reported | Elevation special | Special value of elevation when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `source_elevation_nil_reason` | TEXT | `sourceElevationNilReason` | as reported | Elevation nil reason | Nil reason of elevation when the report states it as nil; NULL otherwise |
| `source_elevation_fl` | REAL | `sourceElevation`, `sourceElevationUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Elevation (FL) | Elevation as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `source_elevation_m` | REAL | `sourceElevation`, `sourceElevationUom` | M as is; FT x 0.3048; km x 1000; m as is; [ft_i] x 0.3048; [nmi_i] x 1852; [mi_i] x 1609.344; any other unit (FL, SM) NULL | Elevation (m) | Elevation in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `originating_centre_name` | TEXT | `originatingCentreName` | as reported | Originating centre | Name of the originating centre of the QVACI report |
| `issuing_vaac_name` | TEXT | `issuingVaacName` | as reported | Issuing VAAC | Name of the issuing volcanic ash advisory centre |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |

Not promoted: `sourceElevationFlightLevel`.

#### `iwxxm_v_tropical_cyclones`

SIGWX tropical cyclone positions (points). Selects `TROPICAL_CYCLONE` from `iwxxm_points`; 12 columns (10 fixed, 1 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `name` | TEXT | `name` | as reported | Cyclone name | Name of the tropical cyclone |

#### `iwxxm_v_sandstorms`

SIGWX sandstorm positions (points). Selects `SANDSTORM` from `iwxxm_points`; 11 columns (10 fixed, 0 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |

#### `iwxxm_v_radiation_incidents`

SIGWX radiation incident positions (points). Selects `RADIATION_INCIDENT` from `iwxxm_points`; 12 columns (10 fixed, 1 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `site_name` | TEXT | `siteName` | as reported | Site name | Name of the site of the incident |

#### `iwxxm_v_sigmet_volumes`

SIGMET phenomenon volumes, evolving and forecast (polygons). Selects `SIGMET_EVOLVING_VOLUME`, `SIGMET_FORECAST_VOLUME` from `iwxxm_polygons`; 41 columns (10 fixed, 30 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `fir_designator` | TEXT | `firDesignator` | as reported | FIR | Designator of the flight information region the report is issued for |
| `sequence_number` | TEXT | `sequenceNumber` | as reported | Sequence number | Sequence number of the report |
| `phenomenon_uri` | TEXT | `phenomenonUri` | as reported | Phenomenon URI | Code list URI of the phenomenon, for example a SIGMET phenomenon |
| `time_indicator` | TEXT | `timeIndicator` | as reported | Time indicator | OBSERVATION or FORECAST |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the volume is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `intensity_change` | TEXT | `intensityChange` | as reported | Intensity change | NO_CHANGE, WEAKEN or INTENSIFY |
| `direction_of_motion_degrees` | REAL | `directionOfMotionDegrees` | as reported | Motion direction | Direction the phenomenon moves in, in degrees |
| `speed_of_motion` | REAL | `speedOfMotion` | as reported | Motion speed | Motion speed, value as reported (read it with the unit column) |
| `speed_of_motion_uom` | TEXT | `speedOfMotionUom` | as reported | Motion speed unit | Unit of motion speed as reported: [kn_i], m/s or km/h |
| `speed_of_motion_kt` | REAL | `speedOfMotion`, `speedOfMotionUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Motion speed (kt) | Motion speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `circleSegments`, `droppedInteriorRings`.

#### `iwxxm_v_airmet_volumes`

AIRMET phenomenon volumes (polygons). Selects `AIRMET_EVOLVING_VOLUME` from `iwxxm_polygons`; 64 columns (10 fixed, 53 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `fir_designator` | TEXT | `firDesignator` | as reported | FIR | Designator of the flight information region the report is issued for |
| `sequence_number` | TEXT | `sequenceNumber` | as reported | Sequence number | Sequence number of the report |
| `phenomenon_uri` | TEXT | `phenomenonUri` | as reported | Phenomenon URI | Code list URI of the phenomenon, for example a SIGMET phenomenon |
| `time_indicator` | TEXT | `timeIndicator` | as reported | Time indicator | OBSERVATION or FORECAST |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the volume is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `intensity_change` | TEXT | `intensityChange` | as reported | Intensity change | NO_CHANGE, WEAKEN or INTENSIFY |
| `direction_of_motion_degrees` | REAL | `directionOfMotionDegrees` | as reported | Motion direction | Direction the phenomenon moves in, in degrees |
| `speed_of_motion` | REAL | `speedOfMotion` | as reported | Motion speed | Motion speed, value as reported (read it with the unit column) |
| `speed_of_motion_uom` | TEXT | `speedOfMotionUom` | as reported | Motion speed unit | Unit of motion speed as reported: [kn_i], m/s or km/h |
| `speed_of_motion_kt` | REAL | `speedOfMotion`, `speedOfMotionUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Motion speed (kt) | Motion speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `cloud_base` | REAL | `cloudBase` | as reported | Cloud base | Cloud base, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `cloud_base_uom` | TEXT | `cloudBaseUom` | as reported | Cloud base unit | Unit of cloud base as reported (FL, FT, M, km or SM) |
| `cloud_base_reference` | TEXT | `cloudBaseReference` | as reported | Cloud base reference | Vertical reference of cloud base as reported (SFC, MSL, W84, STD or OTHER) |
| `cloud_base_special_value` | TEXT | `cloudBaseSpecialValue` | as reported | Cloud base special | Special value of cloud base when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `cloud_base_nil_reason` | TEXT | `cloudBaseNilReason` | as reported | Cloud base nil reason | Nil reason of cloud base when the report states it as nil; NULL otherwise |
| `cloud_base_fl` | REAL | `cloudBase`, `cloudBaseUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Cloud base (FL) | Cloud base as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `cloud_base_m` | REAL | `cloudBase`, `cloudBaseUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Cloud base (m) | Cloud base in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `cloud_top` | REAL | `cloudTop` | as reported | Cloud top | Cloud top, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `cloud_top_uom` | TEXT | `cloudTopUom` | as reported | Cloud top unit | Unit of cloud top as reported (FL, FT, M, km or SM) |
| `cloud_top_reference` | TEXT | `cloudTopReference` | as reported | Cloud top reference | Vertical reference of cloud top as reported (SFC, MSL, W84, STD or OTHER) |
| `cloud_top_special_value` | TEXT | `cloudTopSpecialValue` | as reported | Cloud top special | Special value of cloud top when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `cloud_top_nil_reason` | TEXT | `cloudTopNilReason` | as reported | Cloud top nil reason | Nil reason of cloud top when the report states it as nil; NULL otherwise |
| `cloud_top_fl` | REAL | `cloudTop`, `cloudTopUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Cloud top (FL) | Cloud top as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `cloud_top_m` | REAL | `cloudTop`, `cloudTopUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Cloud top (m) | Cloud top in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `cloud_top_above` | INTEGER | `cloudTopAbove` | boolean as 1 or 0 | Cloud top above | Whether the cloud top is above the stated level; 1 is true, 0 is false |
| `surface_visibility` | REAL | `surfaceVisibility` | as reported | Surface visibility | Surface visibility, value as reported (read it with the unit column) |
| `surface_visibility_uom` | TEXT | `surfaceVisibilityUom` | as reported | Surface visibility unit | Unit of surface visibility as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `surface_visibility_m` | REAL | `surfaceVisibility`, `surfaceVisibilityUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Surface visibility (m) | Surface visibility in metres, converted exactly from the reported unit |
| `surface_visibility_cause_uris` | TEXT | `surfaceVisibilityCauseUris` | JSON fragment kept as text | Visibility causes | Code list URIs of the causes of the reduced surface visibility (a JSON array as text) |
| `surface_wind_direction_degrees` | REAL | `surfaceWindDirectionDegrees` | as reported | Surface wind direction | Direction of the surface wind in degrees |
| `surface_wind_speed` | REAL | `surfaceWindSpeed` | as reported | Surface wind speed | Surface wind speed, value as reported (read it with the unit column) |
| `surface_wind_speed_uom` | TEXT | `surfaceWindSpeedUom` | as reported | Surface wind speed unit | Unit of surface wind speed as reported: [kn_i], m/s or km/h |
| `surface_wind_kt` | REAL | `surfaceWindSpeed`, `surfaceWindSpeedUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Surface wind speed (kt) | Surface wind speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `cloudBaseFlightLevel`, `cloudTopFlightLevel`, `circleSegments`, `droppedInteriorRings`.

#### `iwxxm_v_erupting_volcanoes`

Erupting volcano of a SIGMET (points). Selects `ERUPTING_VOLCANO` from `iwxxm_points`; 15 columns (10 fixed, 4 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `name` | TEXT | `name` | as reported | Volcano name | Name of the volcano |
| `iavcei_number` | TEXT | `iavceiNumber` | as reported | IAVCEI number | IAVCEI number of the volcano, as text |
| `fir_designator` | TEXT | `firDesignator` | as reported | FIR | Designator of the flight information region the SIGMET is issued for |
| `sequence_number` | TEXT | `sequenceNumber` | as reported | Sequence number | Sequence number of the SIGMET |

#### `iwxxm_v_tropical_cyclone_centres`

Tropical cyclone centres of SIGMET and AIRMET volumes (points). Selects `TROPICAL_CYCLONE_CENTRE` from `iwxxm_points`; 14 columns (10 fixed, 3 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `fir_designator` | TEXT | `firDesignator` | as reported | FIR | Designator of the flight information region the report is issued for |
| `sequence_number` | TEXT | `sequenceNumber` | as reported | Sequence number | Sequence number of the report |
| `phenomenon_uri` | TEXT | `phenomenonUri` | as reported | Phenomenon URI | Code list URI of the phenomenon |

#### `iwxxm_v_vona_volcanoes`

VONA volcano positions (points). Selects `VONA_VOLCANO` from `iwxxm_points`; 31 columns (10 fixed, 20 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `name` | TEXT | `name` | as reported | Volcano name | Name of the volcano |
| `iavcei_number` | TEXT | `iavceiNumber` | as reported | IAVCEI number | IAVCEI number of the volcano, as text |
| `activity_status` | TEXT | `activityStatus` | as reported | Activity status | Activity status of the volcano, for example Erupting |
| `source_elevation` | REAL | `sourceElevation` | as reported | Elevation | Elevation, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `source_elevation_uom` | TEXT | `sourceElevationUom` | as reported | Elevation unit | Unit of elevation as reported (FL, FT, M, km or SM) |
| `source_elevation_reference` | TEXT | `sourceElevationReference` | as reported | Elevation reference | Vertical reference of elevation as reported (SFC, MSL, W84, STD or OTHER) |
| `source_elevation_special_value` | TEXT | `sourceElevationSpecialValue` | as reported | Elevation special | Special value of elevation when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `source_elevation_nil_reason` | TEXT | `sourceElevationNilReason` | as reported | Elevation nil reason | Nil reason of elevation when the report states it as nil; NULL otherwise |
| `source_elevation_fl` | REAL | `sourceElevation`, `sourceElevationUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Elevation (FL) | Elevation as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `source_elevation_m` | REAL | `sourceElevation`, `sourceElevationUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Elevation (m) | Elevation in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `notice_number` | TEXT | `noticeNumber` | as reported | Notice number | Number of the notice |
| `current_colour_code_uri` | TEXT | `currentColourCodeUri` | as reported | Colour code URI | Code list URI of the current aviation colour code |
| `previous_colour_code_uri` | TEXT | `previousColourCodeUri` | as reported | Previous colour URI | Code list URI of the previous aviation colour code |
| `ash_cloud_elevation` | REAL | `ashCloudElevation` | as reported | Ash elevation | Ash elevation, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `ash_cloud_elevation_uom` | TEXT | `ashCloudElevationUom` | as reported | Ash elevation unit | Unit of ash elevation as reported (FL, FT, M, km or SM) |
| `ash_cloud_elevation_reference` | TEXT | `ashCloudElevationReference` | as reported | Ash elevation reference | Vertical reference of ash elevation as reported (SFC, MSL, W84, STD or OTHER) |
| `ash_cloud_elevation_special_value` | TEXT | `ashCloudElevationSpecialValue` | as reported | Ash elevation special | Special value of ash elevation when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `ash_cloud_elevation_nil_reason` | TEXT | `ashCloudElevationNilReason` | as reported | Ash elevation nil reason | Nil reason of ash elevation when the report states it as nil; NULL otherwise |
| `ash_cloud_elevation_fl` | REAL | `ashCloudElevation`, `ashCloudElevationUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Ash elevation (FL) | Ash elevation as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `ash_cloud_elevation_m` | REAL | `ashCloudElevation`, `ashCloudElevationUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Ash elevation (m) | Ash elevation in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |

Not promoted: `sourceElevationFlightLevel`, `ashCloudElevationFlightLevel`.

#### `iwxxm_v_ash_concentration_clouds`

QVACI volcanic ash concentration clouds (polygons). Selects `ASH_CONCENTRATION_CLOUD` from `iwxxm_polygons`; 28 columns (10 fixed, 17 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ash_density_equals_or_exceeds_mg_per_m3` | REAL | `ashDensityEqualsOrExceedsMgPerM3` | as reported | Ash density (mg/m3) | Ash density, in mg/m3, that the concentration equals or exceeds |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `interior_hole_count` | INTEGER | `interiorHoleCount` | as reported | Interior holes | Number of interior rings (holes) of the area |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the phenomenon is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `droppedInteriorRings`.

#### `iwxxm_v_vaa_ash_clouds`

Volcanic ash advisory observed and forecast ash clouds (polygons). Selects `OBSERVED_ASH_CLOUD`, `FORECAST_ASH_CLOUD` from `iwxxm_polygons`; 38 columns (10 fixed, 27 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the ash cloud is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `status` | TEXT | `status` | as reported | Ash status | Status of the ash conditions, for example PROVIDED |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `direction_of_motion_degrees` | REAL | `directionOfMotionDegrees` | as reported | Motion direction | Direction the ash cloud moves in, in degrees |
| `speed_of_motion` | REAL | `speedOfMotion` | as reported | Motion speed | Motion speed, value as reported (read it with the unit column) |
| `speed_of_motion_uom` | TEXT | `speedOfMotionUom` | as reported | Motion speed unit | Unit of motion speed as reported: [kn_i], m/s or km/h |
| `speed_of_motion_kt` | REAL | `speedOfMotion`, `speedOfMotionUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Motion speed (kt) | Motion speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `circleSegments`, `droppedInteriorRings`.

#### `iwxxm_v_tca_positions`

Tropical cyclone advisory observed and forecast centres (points). Selects `TC_OBSERVATION`, `TC_FORECAST` from `iwxxm_points`; 18 columns (10 fixed, 7 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `cyclone_name` | TEXT | `cycloneName` | as reported | Cyclone name | Name of the tropical cyclone |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the centre is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `max_surface_wind_speed` | REAL | `maxSurfaceWindSpeed` | as reported | Max surface wind | Max surface wind, value as reported (read it with the unit column) |
| `max_surface_wind_speed_uom` | TEXT | `maxSurfaceWindSpeedUom` | as reported | Max surface wind unit | Unit of max surface wind as reported: [kn_i], m/s or km/h |
| `max_surface_wind_kt` | REAL | `maxSurfaceWindSpeed`, `maxSurfaceWindSpeedUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Max surface wind (kt) | Max surface wind in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `central_pressure_hpa` | REAL | `centralPressureHpa` | as reported | Central pressure (hPa) | Central pressure in hPa; observations only |

#### `iwxxm_v_tca_cumulonimbus_clouds`

Tropical cyclone advisory cumulonimbus areas (polygons). Selects `TC_CUMULONIMBUS_CLOUD` from `iwxxm_polygons`; 33 columns (10 fixed, 22 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `cyclone_name` | TEXT | `cycloneName` | as reported | Cyclone name | Name of the tropical cyclone |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `circleSegments`, `droppedInteriorRings`.

#### `iwxxm_v_tca_tracks`

Tropical cyclone advisory tracks through the observed and forecast centres (lines). Selects `TC_TRACK` from `iwxxm_lines`; 13 columns (10 fixed, 2 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `cyclone_name` | TEXT | `cycloneName` | as reported | Cyclone name | Name of the tropical cyclone |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |

#### `iwxxm_v_space_weather_regions`

Space weather advisory regions (polygons). Selects `SPACE_WEATHER_REGION` from `iwxxm_polygons`; 37 columns (10 fixed, 26 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `issuing_swxc_name` | TEXT | `issuingSwxcName` | as reported | Issuing centre | Name of the issuing space weather centre |
| `advisory_number` | TEXT | `advisoryNumber` | as reported | Advisory number | Number of the advisory |
| `time_indicator` | TEXT | `timeIndicator` | as reported | Time indicator | OBSERVATION or FORECAST |
| `phenomenon_time_utc` | TEXT | `phenomenonTimeUtc` | UTC text as in issue_time_utc | Phenomenon time | Time the analysis is observed or forecast for (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `intensity` | TEXT | `intensity` | as reported | Space weather intensity | Intensity of the phenomenon, for example MOD or SEV |
| `location_indicator_uris` | TEXT | `locationIndicatorUris` | JSON fragment kept as text | Locations | Code list URIs of the location indicators of the region (a JSON array as text) |
| `lower_limit` | REAL | `lowerLimit` | as reported | Lower limit | Lower limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `lower_limit_uom` | TEXT | `lowerLimitUom` | as reported | Lower limit unit | Unit of lower limit as reported (FL, FT, M, km or SM) |
| `lower_limit_reference` | TEXT | `lowerLimitReference` | as reported | Lower limit reference | Vertical reference of lower limit as reported (SFC, MSL, W84, STD or OTHER) |
| `lower_limit_special_value` | TEXT | `lowerLimitSpecialValue` | as reported | Lower limit special | Special value of lower limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_limit_nil_reason` | TEXT | `lowerLimitNilReason` | as reported | Lower limit nil reason | Nil reason of lower limit when the report states it as nil; NULL otherwise |
| `lower_limit_fl` | REAL | `lowerLimit`, `lowerLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Lower limit (FL) | Lower limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `lower_limit_m` | REAL | `lowerLimit`, `lowerLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Lower limit (m) | Lower limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `upper_limit` | REAL | `upperLimit` | as reported | Upper limit | Upper limit, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit |
| `upper_limit_uom` | TEXT | `upperLimitUom` | as reported | Upper limit unit | Unit of upper limit as reported (FL, FT, M, km or SM) |
| `upper_limit_reference` | TEXT | `upperLimitReference` | as reported | Upper limit reference | Vertical reference of upper limit as reported (SFC, MSL, W84, STD or OTHER) |
| `upper_limit_special_value` | TEXT | `upperLimitSpecialValue` | as reported | Upper limit special | Special value of upper limit when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_limit_nil_reason` | TEXT | `upperLimitNilReason` | as reported | Upper limit nil reason | Nil reason of upper limit when the report states it as nil; NULL otherwise |
| `upper_limit_fl` | REAL | `upperLimit`, `upperLimitUom` | FL as is; any other unit NULL (a height in metres or feet is never turned into a flight level) | Upper limit (FL) | Upper limit as a flight level, only when the reported unit is FL (the reference is not looked at); NULL otherwise |
| `upper_limit_m` | REAL | `upperLimit`, `upperLimitUom` | M as is; FT x 0.3048; km x 1000; any other unit (FL, SM) NULL | Upper limit (m) | Upper limit in metres, converted exactly from a length unit; NULL for FL and SM. With a STD reference it is a pressure altitude |
| `center` | TEXT | `center` | JSON fragment kept as text | Circle centre | Centre [longitude, latitude] of the circle the polygon approximates; NULL when the area was not a circle (a JSON array as text) |
| `center_lon` | REAL | `center` (element 0) | element 0 of the array as is | Circle centre longitude | Longitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `center_lat` | REAL | `center` (element 1) | element 1 of the array as is | Circle centre latitude | Latitude of the centre of the circle the polygon approximates, in decimal degrees (WGS 84); NULL when the area was not a circle |
| `radius` | REAL | `radius` | as reported | Circle radius | Circle radius, value as reported (read it with the unit column) |
| `radius_uom` | TEXT | `radiusUom` | as reported | Circle radius unit | Unit of circle radius as reported (m, [ft_i], km, [nmi_i] or [mi_i]) |
| `radius_m` | REAL | `radius`, `radiusUom` | m as is; [ft_i] x 0.3048; km x 1000; [nmi_i] x 1852; [mi_i] x 1609.344 | Circle radius (m) | Circle radius in metres, converted exactly from the reported unit |

Not promoted: `lowerLimitFlightLevel`, `upperLimitFlightLevel`, `circleSegments`, `droppedInteriorRings`.

#### `iwxxm_v_aerodrome_observations`

METAR and SPECI observations at an aerodrome position (points). Selects `METAR_OBSERVATION`, `SPECI_OBSERVATION` from `iwxxm_points`; 29 columns (10 fixed, 18 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `aerodrome_designator` | TEXT | `aerodromeDesignator` | as reported | Aerodrome | ICAO designator of the aerodrome |
| `aerodrome_name` | TEXT | `aerodromeName` | as reported | Aerodrome name | Name of the aerodrome |
| `observation_time_utc` | TEXT | `observationTimeUtc` | UTC text as in issue_time_utc | Observation time | Time of the observation (UTC, yyyy-MM-ddTHH:mm:ss.fffZ, the format of issue_time_utc) |
| `is_automated_station` | INTEGER | `isAutomatedStation` | boolean as 1 or 0 | Automated station | Whether the observation comes from an automated station; 1 is true, 0 is false |
| `is_nil_observation` | INTEGER | `isNilObservation` | boolean as 1 or 0 | Nil observation | Whether the report is a nil observation; 1 is true, 0 is false |
| `cloud_and_visibility_ok` | INTEGER | `cloudAndVisibilityOk` | boolean as 1 or 0 | CAVOK | Whether cloud and visibility are OK (CAVOK); 1 is true, 0 is false |
| `air_temperature_celsius` | REAL | `airTemperatureCelsius` | as reported | Air temperature (C) | Air temperature in degrees Celsius |
| `dewpoint_temperature_celsius` | REAL | `dewpointTemperatureCelsius` | as reported | Dewpoint (C) | Dewpoint temperature in degrees Celsius |
| `qnh_hpa` | REAL | `qnhHpa` | as reported | QNH (hPa) | Altimeter setting (QNH) in hPa |
| `prevailing_visibility_meters` | REAL | `prevailingVisibilityMeters` | as reported | Visibility (m) | Prevailing visibility in metres |
| `wind_direction_degrees` | REAL | `windDirectionDegrees` | as reported | Wind direction | Mean wind direction in degrees |
| `wind_speed` | REAL | `windSpeed` | as reported | Wind speed | Wind speed, value as reported (read it with the unit column) |
| `wind_speed_uom` | TEXT | `windSpeedUom` | as reported | Wind speed unit | Unit of wind speed as reported: [kn_i], m/s or km/h |
| `wind_kt` | REAL | `windSpeed`, `windSpeedUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Wind speed (kt) | Wind speed in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `wind_gust` | REAL | `windGust` | as reported | Wind gust | Wind gust, value as reported (read it with the unit column) |
| `wind_gust_uom` | TEXT | `windGustUom` | as reported | Wind gust unit | Unit of wind gust as reported: [kn_i], m/s or km/h |
| `wind_gust_kt` | REAL | `windGust`, `windGustUom` | [kn_i] as is; m/s x 3600/1852; km/h x 1000/1852; any other unit NULL | Wind gust (kt) | Wind gust in knots, converted exactly from [kn_i], m/s or km/h; NULL for another unit |
| `present_weather_uris` | TEXT | `presentWeatherUris` | JSON fragment kept as text | Present weather | Code list URIs of the present weather (a JSON array as text) |

#### `iwxxm_v_taf_forecasts`

Aerodrome forecasts (TAF) at an aerodrome position (points). Selects `TAF_FORECAST` from `iwxxm_points`; 16 columns (10 fixed, 5 typed, `properties`).

| Column | Type | Origin | Conversion | Alias | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `aerodrome_designator` | TEXT | `aerodromeDesignator` | as reported | Aerodrome | ICAO designator of the aerodrome |
| `aerodrome_name` | TEXT | `aerodromeName` | as reported | Aerodrome name | Name of the aerodrome |
| `is_cancel_report` | INTEGER | `isCancelReport` | boolean as 1 or 0 | Cancellation | Whether the report cancels an earlier forecast; 1 is true, 0 is false |
| `is_nil_forecast` | INTEGER | `isNilForecast` | boolean as 1 or 0 | Nil forecast | Whether the report is a nil forecast; 1 is true, 0 is false |
| `change_forecast_count` | INTEGER | `changeForecastCount` | as reported | Change groups | Number of change forecast groups |

### The schema extension (`gpkg_schema`)

With `GeoPackageContent.SchemaExtension`, on by default, the file has the `gpkg_schema` extension of the GeoPackage standard (1.4, Annex F). Without it (`GeoPackageContent.None` or `GeoPackageContent.TypedViews` alone) none of the three tables below exists and nothing else changes: the tables above are the same, row for row, with and without it.

| Table | Content |
| :--- | :--- |
| `gpkg_extensions` | Created with the standard definition. Two rows, in this order: `gpkg_data_columns` and `gpkg_data_column_constraints`, both with `column_name` `NULL`, `extension_name` `gpkg_schema`, `definition` `http://www.geopackage.org/spec121/#extension_schema` and `scope` `read-write`. |
| `gpkg_data_columns` | One row for every column of every data table and every typed view the file has (`fid` and `geom` included), table by table in the order `iwxxm_points`, `iwxxm_lines`, `iwxxm_polygons`, `iwxxm_attributes`, `iwxxm_reports`, `iwxxm_metadata`, then the views in the order of the table of views, and column by column in table order. `constraint_name` is `NULL` everywhere and `mime_type` is `NULL` except for `properties`, which has `application/json`. |
| `gpkg_data_column_constraints` | Created empty (Requirement 141 asks for both tables); no column has an enumerated or ranged constraint. |

How the readers use the columns of `gpkg_data_columns`, as observed with GDAL 3.13 and QGIS 4.5:

| Column | GDAL | QGIS |
| :--- | :--- | :--- |
| `name` | The alternative name of the field | The alias of the field, shown instead of the column name (unique within a table: the standard makes `(table_name, name)` unique; GDAL drops an alias that only repeats the column name, so none does) |
| `description` | The comment of the field | The comment of the field (the tooltip) |
| `title` | Not read | Not read |
| `mime_type` `application/json` | The field is a string with the JSON subtype | The field is a JSON field |

**The JSON type is a convention of GDAL and QGIS, not of the GeoPackage standard.** The standard lists `mime_type` as a free MIME type of the column and does not say what a reader does with `application/json`; a reader that does not know the convention shows `properties` as text. The SQL type of `properties` stays `TEXT` on purpose: declaring a column `JSON` is not recognised by GDAL, which then ignores the column. **`gpkg_schema` has the scope `read-write` in the standard**, which means that software that does not implement it should neither read nor write what it covers (the two `gpkg_data_*` tables). A strict reader or validator may therefore refuse the file: write it without `GeoPackageContent.SchemaExtension` for such a reader (`new GeoPackageExportOptions(GeoPackageVersion.Version14, null, GeoPackageContent.TypedViews)`, or `GeoPackageContent.None` to leave the views out as well).

The text of every row is kept in one place in the code and a test checks that every column of every data table and every typed view has exactly one row and that no row describes a column that does not exist. The rows of the typed views are the fixed columns below (`fid` has the description "Row identifier: the fid of the same feature in" and the name of the base table), the typed columns of the [views](#typed-views-iwxxm_v_) and `properties`. These are the rows of the data tables (`title` is the label, `description` the comment):

**`iwxxm_points`, `iwxxm_lines`, `iwxxm_polygons` and `iwxxm_attributes`** (`iwxxm_attributes` has no `geom`):

| Column | `name` (alias) | `title` | `description` |
| :--- | :--- | :--- | :--- |
| `fid` | Row ID | Row identifier | Row identifier, numbered in the order of the features of the document |
| `geom` | Geometry | Geometry | (see below) |
| `feature_id` | Feature ID | Feature identifier | Identifier of the feature (the id of the GeoJSON feature); NULL when the feature has none |
| `feature_type` | Feature type | Feature type | Kind of feature, for example METAR_OBSERVATION, SIGMET_EVOLVING_VOLUME or JETSTREAM |
| `report_id` | Report ID | Report identifier | Identifier of the report the feature belongs to |
| `report_type` | Report type | Report type | Type of the report the feature belongs to, for example Metar or TropicalCycloneSigmet |
| `bulletin_identifier` | Bulletin ID | Bulletin identifier | Identifier of the bulletin that contains the report; NULL when the report is not in a bulletin |
| `issue_time_utc` | Issue time | Issue time (UTC) | Issue time of the report (UTC) |
| `valid_from_utc` | Valid from | Validity start (UTC) | Start of the validity period of the report (UTC); NULL when the report has none or does not state it |
| `valid_until_utc` | Valid until | Validity end (UTC) | End of the validity period of the report (UTC); NULL when the report has none or does not state it |
| `properties` | Properties (JSON) | Feature properties | All properties of the feature as a JSON object, the same text as the properties member of the GeoJSON export |

`geom` has the `description` "Point geometry, longitude and latitude in decimal degrees (WGS 84, EPSG:4326)" in `iwxxm_points`, "Line geometry (MultiLineString), longitude and latitude in decimal degrees (WGS 84, EPSG:4326)" in `iwxxm_lines` and "Polygon geometry (MultiPolygon), longitude and latitude in decimal degrees (WGS 84, EPSG:4326)" in `iwxxm_polygons`.

**`iwxxm_reports`:**

| Column | `name` (alias) | `title` | `description` |
| :--- | :--- | :--- | :--- |
| `fid` | Row ID | Row identifier | Row identifier, numbered in the order of the reports of the document |
| `report_id` | Report ID | Report identifier | Identifier of the report |
| `report_type` | Report type | Report type | Type of the report, for example Metar or TropicalCycloneSigmet |
| `report_status` | Status | Report status | Status code of the report, for example NORMAL |
| `permissible_usage` | Usage | Permissible usage | Permissible usage code of the report, for example OPERATIONAL |
| `permissible_usage_reason` | Usage reason | Permissible usage reason | Reason code (TEST or EXERCISE) of a non-operational report; NULL when the report has none |
| `permissible_usage_supplementary` | Usage note | Permissible usage supplementary text | Free text that supplements the permissible usage; NULL when the report has none |
| `issue_time_utc` | Issue time | Issue time (UTC) | Issue time of the report (UTC) |
| `valid_from_utc` | Valid from | Validity start (UTC) | Report validity start (UTC); NULL when the report has no validity period or does not state it |
| `valid_until_utc` | Valid until | Validity end (UTC) | Report validity end (UTC); NULL when the report has no validity period or does not state it |
| `bulletin_identifier` | Bulletin ID | Bulletin identifier | Identifier of the bulletin that contains the report; NULL when the report is not in a bulletin |
| `lower_elevation` | Lower limit | Lower elevation | Lower elevation of the SIGWX chart, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit; NULL when the report is not a SIGWX chart |
| `lower_elevation_uom` | Lower limit unit | Lower elevation unit | Unit of lower elevation as reported (FL, FT, M, km or SM); NULL when the report is not a SIGWX chart |
| `lower_elevation_reference` | Lower limit reference | Lower elevation reference | Vertical reference of lower elevation as reported (SFC, MSL, W84, STD or OTHER); NULL when the chart reports none |
| `lower_elevation_special_value` | Lower limit special | Lower elevation special value | Special value of lower elevation when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `lower_elevation_nil_reason` | Lower limit nil reason | Lower elevation nil reason | Nil reason of lower elevation when the chart states it as nil; NULL otherwise |
| `lower_elevation_fl` | Lower limit (FL) | Lower elevation as a flight level | Lower elevation as a flight level, only when the limit is a standard-pressure level (a STD reference, as the GeoJSON FlightLevel); NULL otherwise, for example for FL against MSL |
| `upper_elevation` | Upper limit | Upper elevation | Upper elevation of the SIGWX chart, value as reported (read it with the unit and reference columns); NULL for a special value or a nil limit; NULL when the report is not a SIGWX chart |
| `upper_elevation_uom` | Upper limit unit | Upper elevation unit | Unit of upper elevation as reported (FL, FT, M, km or SM); NULL when the report is not a SIGWX chart |
| `upper_elevation_reference` | Upper limit reference | Upper elevation reference | Vertical reference of upper elevation as reported (SFC, MSL, W84, STD or OTHER); NULL when the chart reports none |
| `upper_elevation_special_value` | Upper limit special | Upper elevation special value | Special value of upper elevation when it is not a number (GND, UNL, FLOOR or CEILING); NULL otherwise |
| `upper_elevation_nil_reason` | Upper limit nil reason | Upper elevation nil reason | Nil reason of upper elevation when the chart states it as nil; NULL otherwise |
| `upper_elevation_fl` | Upper limit (FL) | Upper elevation as a flight level | Upper elevation as a flight level, only when the limit is a standard-pressure level (a STD reference, as the GeoJSON FlightLevel); NULL otherwise, for example for FL against MSL |

**`iwxxm_metadata`:**

| Column | `name` (alias) | `title` | `description` |
| :--- | :--- | :--- | :--- |
| `fid` | Row ID | Row identifier | Row identifier, numbered in the order the keys are written |
| `key` | Entry key | Key | Name of the entry: geopackage_version, library_version, source_document_id, source_document_type, bulletin_identifier or report_count |
| `value` | Entry value | Value | Value of the entry |

### Limits of the export

The failure message of `GEOPACKAGE-EXPORT-ERROR` can contain host paths, library locations and the text of an internal exception; when the innermost exception differs from the one thrown, the message ends with its type and message in brackets, which can name the same. Log the message; do not return it to end users. `ExportToBytes` uses the shared temporary directory (use `Export` with a private directory on a multi-user host). `OutOfMemoryException` is not converted to a result. Two exports to the same path are not supported, and a target, existing or not, with a `-wal` or `-journal` file next to it is not published to. The path is not confined and a symbolic link at the path is replaced; on Unix the new file keeps its own mode and owner. The directory is not flushed to disk. A killed process can leave a hidden `.iwxxm-*.tmp` file. A network share without reliable locking is not supported.

**Windows leftovers.** The old file is first moved to `.<name>.<guid>.bak` next to the target. If the swap fails after that, the target is absent, the new file is kept as `.iwxxm-<hex>.tmp`, the old one as the `.bak` file, and the error message names the kept paths (so "the target is left as it was" and "no temporary file is left behind" do not hold in this case). If the swap succeeded but the `.bak` file cannot be deleted because the old file was still held open, the export succeeds and the `.bak` file is left next to the target. On Linux and macOS the swap is a single rename and neither happens. The [guide](GUIDE.md#limits-and-things-to-know) has the details.

### Compatibility checks

Files written by the package were opened with GDAL (`ogrinfo -al`) and checked with GDAL's GeoPackage validator (`validate_gpkg.py --extra --warning-as-error`), with `PRAGMA integrity_check` and `foreign_key_check`; for the files with the schema extension also that GDAL reports the JSON subtype of `properties` and a non-empty alias and comment on every GDAL field (the exact alias is compared only for the three time columns; `fid` and the geometry column are not GDAL fields and are checked only through their `gpkg_data_columns` rows), three files written with `GeoPackageContent.None`, one with the schema extension only and one with the views only must be part of the run and are checked without the checks of what they leave out; for every view the registration in `gpkg_contents` and `gpkg_geometry_columns`, its layer, geometry type, extent, field types and FIDs in GDAL, every typed value (read again from the properties JSON of the row) and a filter on `wind_kt` and `level_fl` through `ogrinfo -sql` against `json_extract` on the base table are checked, and the validator accepts every view. The repository keeps those checks as `tools/validate-geopackage-file.sh` (every sample, through a pinned GDAL container image) and `tools/validate-geopackage-geometry.sh` (the geometry blobs against GDAL's reading of them); they are not part of the unit tests and need podman.

---

## Composition root and dependency injection

There are two ways to get a facade; their constructors are `internal`. For the common case use the default instances (`IwxxmParser.Default`, `IwxxmGeoJsonExporter.Default` and the optional `IwxxmSigwxParser.Default`) or the static `Parse*` / `ToGeoJson` helpers, which are thin wrappers over them. When you need options or a different Schematron engine, `IwxxmParserBuilder` is the composition root: it selects the options and the business-rule engine, connects the built-in internal adapters and returns immutable, thread-safe facades. The Schematron engine can be replaced through the public `ISchematronValidator` in `Iwxxm.Net.Extensibility`, or switched off; the other adapters (schema validator, mappers, GeoJSON exporter) are internal.

A custom Schematron engine is small. This one implements the Schematron port with a rule of its own: it works on the raw bytes and reports a *warning* (the document stays valid) when a message is unusually large:

```csharp
using System;
using System.Collections.Generic;
using Iwxxm.Net;
using Iwxxm.Net.Extensibility;

public sealed class MyRuleEngine : ISchematronValidator
{
    public IReadOnlyList<ValidationError> Validate(IwxxmDocumentContext document)
    {
        // document.OpenRead() gives the raw bytes if you need them; the facade has already parsed them safely once.
        if (document.Length <= 5_000)
        {
            return Array.Empty<ValidationError>();
        }

        return new[]
        {
            new ValidationError(
                "MY-RULE-001",
                $"Unusually large message ({document.Length} bytes).",
                ErrorCategory.BusinessRuleViolation,
                ValidationSeverity.Warning),
        };
    }
}
```

Wiring it, and registering the result with Microsoft's container:

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Extensibility;
using Iwxxm.Net.Reports;
using Microsoft.Extensions.DependencyInjection;

var builder = new IwxxmParserBuilder()
    .WithOptions(IwxxmParserOptions.Default)
    .UseSchematronValidator(new MyRuleEngine());   // an ISchematronValidator adapter
    // .WithoutSchematron()                        // or: XSD validation only
    // .UseOfficialSchematron()                    // or: all 165 official rules (Iwxxm.Net.Validation.Saxon)

var services = new ServiceCollection();
services.AddSingleton(builder.Build());                // IwxxmParser (convenience facade)
services.AddSingleton(builder.BuildSigwxParser());     // IwxxmSigwxParser
services.AddSingleton(builder.BuildGeoJsonExporter()); // IwxxmGeoJsonExporter


using ServiceProvider provider = services.BuildServiceProvider();
IwxxmParser parser = provider.GetRequiredService<IwxxmParser>();
// Process(Stream) reads from the current position of the stream and does not dispose it: the caller owns it.
using System.IO.FileStream input = System.IO.File.OpenRead("samples/metar-A3-1.xml");
Result<IwxxmDocument> result = parser.Process(input);
Console.WriteLine($"custom rule engine in the pipeline: success = {result.IsSuccess}, warnings = {result.Warnings.Count}");
foreach (ValidationError warning in result.Warnings)
{
    Console.WriteLine($"  {warning.Severity} {warning.Code}: {warning.Message}");
}
```
```output
custom rule engine in the pipeline: success = True, warnings = 1
  Warning MY-RULE-001: Unusually large message (6854 bytes).
```

| Port | Kind | Visibility | Default adapter |
| :--- | :--- | :--- | :--- |
| `ISchematronValidator` | outbound | public, `Iwxxm.Net.Extensibility` | built-in XSLT 1.0 rule subset (or `UseOfficialSchematron()`) |
| `ISchemaValidator` | outbound | internal | embedded official WMO XSDs |
| `IIwxxmDocumentMapper` | outbound | internal | built-in anti-corruption-layer mapper |
| `ISigwxDocumentMapper` | outbound | internal | built-in SIGWX mapper |
| `IGeoJsonExporter` | outbound | internal | built-in RFC 7946 writer |

Only the Schematron port is an extension point because it is the only one with more than one adapter (the built-in subset and the Saxon package). The other ports have a single implementation and stay internal; making a type public later is a compatible change, closing it is not.

Outbound ports receive an **`IwxxmDocumentContext`**: the facade has already bounded the size, converted text input to UTF-8 and parsed the document once with the hardened reader settings (DTD prohibited, no resolver, character quotas), so a malformed or DTD-bearing document never reaches an adapter (`XML-MALFORMED`). `OpenRead()` returns a read-only stream of the document bytes for adapters that need raw XML; the built-in adapters share the parsed tree. You can call an adapter directly with `new IwxxmDocumentContext(bytes, options)`.

Validators return `IReadOnlyList<ValidationError>`: findings with `ValidationSeverity.Error` stop the pipeline; `Warning` findings come back as `Result<T>.Warnings` of the successful result (as the example above shows). Each validator reports at most `IwxxmParserOptions.MaxValidationErrors` findings (then a `...-TOO-MANY-ERRORS` sentinel), and Schematron reports are bounded by `MaxRuleReportBytes` (`SCHEMATRON-REPORT-SIZE-LIMIT`).

---

## Official WMO Schematron

The official `iwxxm.sch` declares `queryBinding="xslt2"`, which the .NET base library cannot execute. The optional package `Iwxxm.Net.Validation.Saxon` runs it with SaxonCS-HE (Saxonica's Home Edition for .NET):

- The **byte-identical official `iwxxm.sch`** (165 rule patterns, no rewriting) is compiled once per process to XSLT with the vendored SchXslt 1.10.1 compiler (MIT) and cached as an immutable, thread-safe Saxon executable. The first compilation takes roughly a second.
- It is **air-gapped**: the `document('codes.wmo.int-*.rdf')` code-list lookups resolve to the official WMO RDF files embedded in `Iwxxm.Net`; every other URI (network, file system) is refused.
- SVRL `failed-assert` and `successful-report` findings become `ValidationError`s with `ErrorCategory.BusinessRuleViolation`, the **official rule (pattern) id** as `Code` (for example `METAR_SPECI.MeteorologicalAerodromeObservation-5`), the official message, an absolute XPath as `Location` (see [Locations of findings](#locations-of-findings)), and a `Severity` taken from `@role` / `@flag` (the official rules declare none, so every failed assertion is an `Error`; a fired `successful-report` without an error role is a `Warning`). The SVRL report is streamed from a size-bounded buffer and findings are capped.
- All 29 official WMO examples pass. The official rules are not exhaustive: for example, an ordinary TAF whose `iwxxm:baseForecast` is entirely absent is not reported by `TAF.TAF-5` (its test compares an empty attribute sequence).
- It needs a `net10.0` application. No Saxonica licence key is needed: the package only requests Saxon-HE capabilities (`new Processor(false)`), which the package tests verify in CI.

```csharp
using System;
using Iwxxm.Net;
using Iwxxm.Net.Reports;
using Iwxxm.Net.Validation.Saxon;

TimeSpan compile = OfficialSchematronValidator.Warmup();   // optional: compile eagerly at start-up
Console.WriteLine($"rules compiled: {compile.TotalMilliseconds >= 0}");

IwxxmParser parser = new IwxxmParserBuilder()
    .UseOfficialSchematron()   // extension method from Iwxxm.Net.Validation.Saxon
    .Build();

Result<IwxxmDocument> result = parser.ProcessFile("samples/metar-A3-1.xml");
Console.WriteLine($"official rules accept the sample METAR: {result.IsSuccess}");
```
```output
rules compiled: True
official rules accept the sample METAR: True
```

---

## Error codes

`ValidationError.Code` strings are the stable contract; messages may be reworded; `ErrorCategory` names stay technology-agnostic. Only the first findings of a validator are reported (`MaxValidationErrors`).

**What is stable.** Every code listed below, written exactly as shown, is part of the contract: it is not renamed or removed without a CHANGELOG entry. Three kinds of code are *families* rather than a closed list:

- **Official Schematron rule ids** (`Code` of a `BusinessRuleViolation`, for example `METAR_SPECI.MeteorologicalAerodromeObservation-5`): defined by the WMO rules, one per failed assertion.
- **`GML-*` coordinate codes**: raised by the GML position readers; the codes listed in [Geometry](#geometry) are the current members, and new `GML-*` members may appear when a new malformed-coordinate shape is rejected.
- **`ACL-*` and `DOMAIN-*` codes**: new mandatory-content or invariant checks add new members; the `ACL-` / `DOMAIN-` prefix and the `DomainMapping` category are stable.

`tests/Iwxxm.Net.Tests/ErrorCodeDocumentationTests.cs` fails when a code literal emitted by `src/` is missing from the tables below, or when a table row names a code that no longer exists, so this list cannot drift from the code. Where the same condition can be reached from two entry points (the SIGWX and the general parser), both report the same code (for example `STREAM-EMPTY`).

### Error categories

`ValidationError.Category` groups the codes by the stage where the problem arose. The numeric values are stable: `Io` was appended (5), the others keep their numbers.

| Category | Value | Meaning | Usual reaction |
| :--- | :---: | :--- | :--- |
| `MalformedInput` | 0 | The input was read but is empty, over a size or depth limit, or not well-formed XML. | Reject the message: the sender's content is unusable. |
| `SchemaViolation` | 1 | Well-formed XML that breaks the official schema (also a failing schema validator adapter). | Reject the message. |
| `BusinessRuleViolation` | 2 | A Schematron or code-list rule failed (also a failing rule validator adapter). | Reject or quarantine. |
| `Deserialization` | 3 | A valid document of a shape the requested entry point or mapper does not handle. | Routing error: use another entry point. |
| `DomainMapping` | 4 | Valid XML whose content cannot become a safe domain object, or a pipeline or export adapter failed. | Log and investigate. |
| `Io` | 5 | The input could not be read at all: missing or inaccessible file, unreadable or failing stream. The message was never seen, so the cause is the environment, not the content. | Fix the path or permissions, or retry. |

`Io` is deliberately narrow. An empty stream (`STREAM-EMPTY`), an empty string (`XML-EMPTY-STRING`) and a size limit are `MalformedInput`: the read succeeded and the *content* is what is wrong.

### Constants for the codes you branch on

`IwxxmErrorCodes` (namespace `Iwxxm.Net`) holds the codes a caller realistically branches on as `public const string`, so a comparison cannot drift from the code and the constants work in `switch` statements:

```csharp
using System;
using System.Linq;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

Result<IwxxmDocument> result = IwxxmParser.ParseFile("samples/does-not-exist.xml");

if (result.Errors.Any(e => e.Code == IwxxmErrorCodes.FileNotFound))
{
    Console.WriteLine($"file missing ({result.Errors[0].Category}): check the path");
}
```
```output
file missing (Io): check the path
```

The library emits exactly these strings and refers to them through the constants only (a test fails on a second literal). The several hundred `ACL-*`, `DOMAIN-*`, `GML-*` and `GEO-*` mapping codes, the `SCHEMATRON-*` engine codes and the official rule ids are not constants: they describe document content or engine internals, may gain members, and are matched by prefix. They are listed in the tables below. A test checks that this table and the class contain the same constants with the same values.

| Constant | Code | Category | Meaning |
| :--- | :--- | :--- | :--- |
| `IwxxmErrorCodes.FileNotFound` | `FILE-NOT-FOUND` | `Io` | The file or its directory does not exist. |
| `IwxxmErrorCodes.AccessDenied` | `ACCESS-DENIED` | `Io` | Permission denied, or the path is a directory. |
| `IwxxmErrorCodes.FileReadError` | `FILE-READ-ERROR` | `Io` | Sharing violation, path too long, malformed path or another I/O error on a file. |
| `IwxxmErrorCodes.StreamUnreadable` | `STREAM-UNREADABLE` | `Io` | The stream does not support reading. |
| `IwxxmErrorCodes.StreamReadError` | `STREAM-READ-ERROR` | `Io` | Reading the stream or text reader threw an I/O error. |
| `IwxxmErrorCodes.StreamEmpty` | `STREAM-EMPTY` | `MalformedInput` | The stream was read and has zero bytes. |
| `IwxxmErrorCodes.XmlEmptyString` | `XML-EMPTY-STRING` | `MalformedInput` | The XML string, reader or file content is null, empty or whitespace. |
| `IwxxmErrorCodes.XmlSizeLimit` | `XML-SIZE-LIMIT` | `MalformedInput` | The input exceeds `MaxDocumentBytes`. |
| `IwxxmErrorCodes.XmlDepthLimit` | `XML-DEPTH-LIMIT` | `MalformedInput` | An element is nested deeper than `MaxElementDepth`. |
| `IwxxmErrorCodes.XmlMalformed` | `XML-MALFORMED` | `MalformedInput` | Not well-formed XML, or a DTD was found. |
| `IwxxmErrorCodes.XmlNoRootElement` | `XML-NO-ROOT-ELEMENT` | `MalformedInput` | The XML has no root element. |
| `IwxxmErrorCodes.XsdSchemaViolation` | `XSD-SCHEMA-VIOLATION` | `SchemaViolation` | The document violates the official XSD (one finding per violation). |
| `IwxxmErrorCodes.XsdUnknownRootElement` | `XSD-UNKNOWN-ROOT-ELEMENT` | `SchemaViolation` | The root element is not declared by the IWXXM / COLLECT schemas. |
| `IwxxmErrorCodes.XsdUnexpectedRootElement` | `XSD-UNEXPECTED-ROOT-ELEMENT` | `SchemaViolation` | `IwxxmSigwxParser` received a root element that is not a SIGWX document. |
| `IwxxmErrorCodes.SchemaValidatorError` | `SCHEMA-VALIDATOR-ERROR` | `SchemaViolation` | A schema validator threw or returned nothing. |
| `IwxxmErrorCodes.RuleValidatorError` | `RULE-VALIDATOR-ERROR` | `BusinessRuleViolation` | A business-rule validator threw or returned nothing. |
| `IwxxmErrorCodes.NotABulletin` | `DISPATCH-NOT-A-BULLETIN` | `Deserialization` | `ProcessBulletin` received a document that is not a `collect:MeteorologicalBulletin`. |
| `IwxxmErrorCodes.XmlUnsupportedNamespace` | `XML-UNSUPPORTED-NAMESPACE` | `Deserialization` | The root element is not in the IWXXM 2025-2 namespace. |
| `IwxxmErrorCodes.XmlUnsupportedReport` | `XML-UNSUPPORTED-REPORT` | `Deserialization` | The IWXXM root element is not a supported 2025-2 report. |
| `IwxxmErrorCodes.CollectNestedBulletin` | `COLLECT-NESTED-BULLETIN` | `Deserialization` | A bulletin entry is itself a bulletin (an item error). |
| `IwxxmErrorCodes.UnexpectedReportType` | `IWXXM-UNEXPECTED-REPORT-TYPE` | `DomainMapping` | `ParseAs<T>` parsed a different document type than `T`. |
| `IwxxmErrorCodes.MapperError` | `MAPPER-ERROR` | `DomainMapping` | A document or report mapper threw or returned nothing (for a bulletin: the item error of that entry). |
| `IwxxmErrorCodes.BulletinEmpty` | `DOMAIN-BULLETIN-EMPTY` | `DomainMapping` | No report of the bulletin could be mapped. |
| `IwxxmErrorCodes.GeoJsonExportError` | `GEOJSON-EXPORT-ERROR` | `DomainMapping` | The GeoJSON exporter threw or returned nothing. |
| `IwxxmErrorCodes.CsvExportError` | `CSV-EXPORT-ERROR` | `DomainMapping` | The CSV exporter threw or returned nothing. |

### Input, files and streams (`Io`, `MalformedInput`)

| Code | Category | Meaning | Typical cause and remediation |
| :--- | :--- | :--- | :--- |
| `FILE-NOT-FOUND` | `Io` | The file or its directory does not exist. | Wrong path; check the path and working directory. |
| `ACCESS-DENIED` | `Io` | Permission denied (or the path is a directory). | Fix file permissions or pass a file, not a directory. |
| `FILE-READ-ERROR` | `Io` | Sharing violation, path too long, malformed path or other I/O error. | Close the other process holding the file, shorten the path. |
| `XML-EMPTY-STRING` | `MalformedInput` | The XML string, reader or file content is null, empty or whitespace. | Nothing was read upstream; check the producer. |
| `STREAM-EMPTY` | `MalformedInput` | The input stream has zero bytes. | The upstream read returned nothing, or the stream was already consumed (rewind it). |
| `STREAM-UNREADABLE` | `Io` | The stream does not support reading. | Pass a readable stream (not a write-only one). |
| `STREAM-READ-ERROR` | `Io` | Reading the stream threw an I/O error. | Transient transport failure; retry. An `OutOfMemoryException` is never converted into this code. |
| `XML-SIZE-LIMIT` | `MalformedInput` | The input exceeds `IwxxmParserOptions.MaxDocumentBytes` (default 50 MiB = 52,428,800 bytes). | Raise the limit deliberately (mind the memory cost in [SECURITY.md](../SECURITY.md)) or reject the oversized message. |
| `XML-DEPTH-LIMIT` | `MalformedInput` | An element is nested deeper than `IwxxmParserOptions.MaxElementDepth` (default 128, root element = depth 1). The message gives the limit and the line and position of the first element over it; the check runs in the single read, before any tree is built or validated. | Real IWXXM products nest at most about 20 levels (the .NET tree validation overflows its stack at about 25,000), so this is a malformed or hostile document: reject it. Raise the limit only for a legitimate deeper document (see [SECURITY.md](../SECURITY.md)). |
| `XML-MALFORMED` | `MalformedInput` | Not well-formed XML, or a DTD was found (DTDs are always refused). | Fix the producer; do not enable DTD processing. |
| `XML-NO-ROOT-ELEMENT` | `MalformedInput` | The XML has no root element. | An empty or truncated document. |

### Schema validation (`SchemaViolation`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `XSD-SCHEMA-VIOLATION` | The document violates the official IWXXM / COLLECT XSD (one finding per violation, with line and position). | Fix the document at the reported position. |
| `XSD-FATAL-ERROR` | The XSD validator stopped with a fatal schema exception. | Usually a structurally broken instance; see the message. |
| `XSD-UNKNOWN-ROOT-ELEMENT` | The root element is not declared by the official IWXXM / COLLECT schemas. | Wrong namespace or element name. |
| `XSD-UNEXPECTED-ROOT-ELEMENT` | The optional SIGWX facade (`IwxxmSigwxParser`) received a root element that is not a SIGWX document (a bulletin included). | Use `IwxxmParser`, which reads SIGWX, every other report and bulletins. |
| `XSD-SCHEMA-SET-UNAVAILABLE` | The embedded schema set could not be compiled (retried on the next validation). | Resource pressure (for example memory); retry. |
| `XSD-TOO-MANY-ERRORS` | More findings than `MaxValidationErrors`; only the first are reported. | Fix the first findings, then re-validate. |
| `SCHEMA-VALIDATOR-ERROR` | A custom or built-in schema validator threw or returned nothing. | Bug in a custom `IIwxxmSchemaValidator` adapter. |

### Business rules (`BusinessRuleViolation`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| official rule ids | A failed assertion of the official IWXXM Schematron (or of the built-in XSLT 1.0 subset / code-list rules); `Code` is the rule id. | Fix the content named by `Message` and `Location`. |
| `SCHEMATRON-ASSERT-FAILED` | A failed assertion that carries no rule id (fallback code). | Read `Message` and `Location`. |
| `SCHEMATRON-TOO-MANY-ERRORS` | More findings than `MaxValidationErrors`; only the first are reported. | Fix the first findings, then re-validate. |
| `SCHEMATRON-REPORT-SIZE-LIMIT` | The SVRL report exceeds `MaxRuleReportBytes`. | Heavily non-conforming document; fix it or raise the limit. |
| `SCHEMATRON-REPORT-INVALID` | The SVRL report produced by the rules could not be read. | Internal rule failure; report it as a bug. |
| `SCHEMATRON-EXECUTION-ERROR` | The rule transform failed while running. | See `Message`; retried on the next validation. |
| `SCHEMATRON-UNAVAILABLE` | The rules could not be compiled (retried on the next validation). | Resource pressure; for the Saxon package, check the `net10.0` runtime. |
| `RULE-VALIDATOR-ERROR` | A custom or built-in rule validator threw or returned nothing. | Bug in a custom `IIwxxmRuleValidator` adapter. |

### Routing and deserialization (`Deserialization`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `DISPATCH-NOT-A-BULLETIN` | `ProcessBulletin` received a document that is not a `collect:MeteorologicalBulletin`. | Use `Process` for single reports. |
| `XML-UNSUPPORTED-ROOT` | The SIGWX entry point cannot deserialize this root element. | Not a SIGWX document. |
| `XML-UNSUPPORTED-REPORT` | The IWXXM root element is not a supported 2025-2 report. | Another IWXXM version, or an element that is not a report. |
| `XML-UNSUPPORTED-NAMESPACE` | The root element is not in the IWXXM 2025-2 namespace. | Wrong namespace (for example IWXXM 3.0 or 2023-1). |
| `COLLECT-NESTED-BULLETIN` | A bulletin entry is itself a bulletin. | Entries must be IWXXM reports. |
| `XML-DESERIALIZATION-ERROR` | The SIGWX transport model could not be deserialized. | Structure that passed the schema but not the transport model; see `Message`. |

### Pipeline and facade (`DomainMapping`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `IWXXM-UNEXPECTED-REPORT-TYPE` | `ParseAs<T>` parsed a different document type than `T`. | Ask for the right type or use `Parse`. |
| `MAPPER-ERROR` | A document mapper threw or returned nothing. For a bulletin, the code is reported as the item error of that one entry and the other entries are kept. | An unexpected failure inside a built-in mapper (the mappers are internal and cannot be replaced): report it as a bug in the library with the document that triggers it. |
| `GEOJSON-EXPORT-ERROR` | The GeoJSON exporter threw or returned nothing (`*ToGeoJson` members of the parser, `IwxxmGeoJsonExporter.Export` and `ToGeoJson`). The error is located at the document id. | An unexpected failure inside the built-in exporter (the exporters are internal and cannot be replaced): report it as a bug in the library with the document that triggers it. |
| `CSV-EXPORT-ERROR` | The CSV exporter threw or returned nothing (`*ToCsv` members of the parser, `IwxxmCsvExporter.Export` and `ToCsv`). The error is located at the document id. | An unexpected failure inside the built-in exporter (the exporters are internal and cannot be replaced): report it as a bug in the library with the document that triggers it. |
| `GEOPACKAGE-EXPORT-ERROR` | The GeoPackage file could not be written (`Iwxxm.Net.Export.GeoPackage` package: `IwxxmGeoPackageExporter.Export`, `ExportToBytes`, `ToGeoPackage`, `ToGeoPackageBytes`, and the `ProcessToGeoPackage`, `ProcessFileToGeoPackage`, `ParseToGeoPackage` and `ParseFileToGeoPackage` members for the parser). The path is empty or invalid, its directory does not exist, it is a directory or is not writable, the target, existing or not, has a `-wal` or `-journal` file next to it, the installed `Iwxxm.Net` is not the version the add-on was built against, or the exporter failed. The error is located at the document id, and the target is left as it was before the call (one exception on Windows, see [Limits of the export](#limits-of-the-export)); the message can contain host paths and ends with the innermost exception type and message when that is a different exception from the one thrown. The value is the constant `GeoPackageErrorCodes.ExportError` of that package. | Fix the path or its permissions; the message names the cause. |
| `ACL-EMPTY-ENVELOPE` | The deserialized SIGWX envelope holds no report instance. | Empty `iwxxm:report` wrapper. |

### Metadata, time and measures (`DomainMapping`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `ACL-REPORT-STATUS-MISSING`, `ACL-REPORT-STATUS-INVALID` | `reportStatus` absent or not an official code (never defaulted to `NORMAL`). | Producer omitted or misspelled the status. |
| `ACL-PERMISSIBLE-USAGE-MISSING`, `ACL-PERMISSIBLE-USAGE-INVALID`, `ACL-PERMISSIBLE-USAGE-REASON-INVALID` | Permissible usage (or its reason) absent or not an official code (never defaulted to `OPERATIONAL`). | Producer omitted or misspelled it. |
| `ACL-ISSUE-TIME-MISSING`, `ACL-OBSERVATION-TIME-MISSING`, `ACL-VALID-PERIOD-MISSING` | Mandatory time absent (an `issueTime` given only by `xlink:href` is also reported). | Supply the time inline. |
| `ACL-TIME-INVALID`, `ACL-TIME-INDICATOR-INVALID` | A time value, or the time indicator, cannot be parsed. | Use ISO 8601 / the official indicator codes. |
| `ACL-MISSING-TIME-INSTANT`, `ACL-MISSING-TIME-PERIOD` | A mandatory SIGWX time instant / validity period is missing. | Supply the element. |
| `ACL-MEASURE-UOM-NON-UCUM-ALIAS` | Warning, not an error: a speed carries the legacy spelling `kn_i` instead of the UCUM code `[kn_i]`. It is read as knots, and one warning per document and field reports the alias, the UCUM code and the number of values. | Ask the producer to write the UCUM code. |
| `ACL-MEASURE-UOM-MISSING`, `ACL-MEASURE-UOM-UNSUPPORTED`, `ACL-MEASURE-UOM-MISMATCH`, `ACL-MEASURE-UOM-NOT-ALLOWED` | A quantity has no `@uom`, an unknown one, a unit other than its single allowed unit (`hPa`, `Cel`, `deg`, `m`...), or a unit outside the allowed subset. | Correct the unit; no unit is assumed. |
| `ACL-MEASURE-VALUE-INVALID` | A measure value is not a finite number. | Correct the value. |
| `ACL-VERTICAL-UOM-UNSUPPORTED`, `ACL-VERTICAL-REFERENCE-UNSUPPORTED` | Vertical unit or reference outside the AIXM / UCUM codes. | Use `FL`, `M`, `[ft_i]`... with `STD`, `MSL`, `SFC`... |
| `ACL-OPERATOR-INVALID` | A relational operator other than `ABOVE` / `BELOW`. | Correct the value. |
| `ACL-RVR-TENDENCY-INVALID` | An RVR tendency that is not an official code. | Correct the value. |
| `ACL-ASH-DENSITY-MISSING`, `ACL-VOLCANO-NAME-MISSING` | Mandatory QVACI density / volcano name absent. | Supply the element. |
| `ACL-VAA-STATUS-INVALID`, `ACL-TCA-VALUE-INVALID`, `ACL-ENROUTE-INTENSITY-CHANGE-INVALID` | A VAA conditions status / TCA trend value / SIGMET or AIRMET `intensityChange` outside the official set (`NO_CHANGE`, `WEAKEN`, `INTENSIFY`); the value is left `null`. | Correct the value. |
| `DOMAIN-ISSUE-TIME-MISSING`, `DOMAIN-TIME-NOT-UTC` | A default issue time was supplied / a `*Utc` value has a non-zero offset. | Pass a real UTC time. |
| `DOMAIN-REPORT-STATUS-INVALID`, `DOMAIN-PERMISSIBLE-USAGE-INVALID`, `DOMAIN-PERMISSIBLE-USAGE-REASON-INVALID` | An undefined enumeration value reached an aggregate factory. | Use the defined enum members. |

### Geometry

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `GML-EMPTY-POS`, `GML-EMPTY-POSLIST`, `GML-POINT-EMPTY`, `GML-POSLIST-EMPTY` | A `gml:pos` / `gml:posList` / point is empty. | Supply coordinates. |
| `GML-INVALID-COORD-NUMBER` | A coordinate is not a valid number. | Correct the token. |
| `GML-UNBALANCED-POSLIST` | The number of values is not a multiple of the dimension. | Correct the list. |
| `GML-INVALID-POINT` | A point does not have the expected number of values. | Correct the position. |
| `GML-UNSUPPORTED-SRSDIM` | An `srsDimension` other than 2 or 3. | Use 2 or 3. |
| `ACL-CRS-UNSUPPORTED`, `ACL-CRS-AXIS-LABELS-UNSUPPORTED`, `ACL-CRS-DIMENSION-UNSUPPORTED` | A CRS, axis-label set or dimension other than the supported WGS84 forms; axes are never guessed. | Use `CRS84` / `EPSG:4326` with a supported axis order. |
| `ACL-CIRCLE-RADIUS-MISSING` | A `gml:CircleByCenterPoint` has no radius. | Supply `gml:radius`. |
| `ACL-GEOMETRY-SEGMENT-UNSUPPORTED` | A curve segment that is not a sequence of positions (for example an arc) in a ring; it is not approximated. | Use `LineStringSegment`. |
| `ACL-GML-MULTI-PATCH-UNSUPPORTED` | A surface with several `gml:PolygonPatch` where the report holds a single surface (en-route volumes, ash cloud contours). The first patch is not silently used. Space weather regions keep every patch. | Send one patch per volume. |
| `ACL-GML-INTERIOR-RING-UNREADABLE` | A `gml:interior` ring without readable positions; the hole is not dropped silently. | Correct or remove the ring. |
| `ACL-RING-EMPTY`, `ACL-CURVE-EMPTY`, `ACL-CURVE-NO-SEGMENTS`, `ACL-VOLUME-NO-PATCH` | A SIGWX ring, curve or volume without geometry. | Supply the geometry. |
| `GEO-INVALID-LAT`, `GEO-INVALID-LON` | A coordinate outside [-90, 90] / [-180, 180] or not finite. | Correct the value. |
| `GEO-POLYGON-MIN-VERTICES`, `GEO-POLYGON-DEGENERATE`, `GEO-POLYGON-HOLE-DEGENERATE`, `GEO-CIRCLE-RADIUS-INVALID` | Degenerate polygon, hole or circle. | Provide at least 4 closed positions per ring and a positive radius. |

### SIGWX / WAFS content (`DomainMapping`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `ACL-SIGWX-FEATURE-BY-REFERENCE` | A feature given only by a reference to an external resource was skipped (warning). | Inline the feature. |
| `ACL-SIGWX-PHENOMENON-UNSUPPORTED` | A phenomenon type the SIGWX mapper does not know (warning, feature skipped). | Not an IWXXM 2025-2 WAFS phenomenon. |
| `ACL-MISSING-FLIGHT-LEVEL`, `ACL-MISSING-WIND-SPEED` | A required vertical limit / wind speed is missing. | Supply the element. |
| `ACL-JETSTREAM-MISSING-FL`, `ACL-JS-CORE-FL`, `ACL-WAFS-JS-MISSING-ELEVATION`, `ACL-WAFS-JS-NO-WIND-SYMBOLS` | A jet stream, its core point or a wind symbol misses a level, elevation or wind symbols. | Supply the elements. |
| `ACL-TROPOPAUSE-MISSING-FL`, `ACL-WAFS-TROPO-MISSING-LEVEL` | A tropopause spot height / feature misses its level. | Supply the level. |
| `ACL-WAFS-MISSING-VOLUME`, `ACL-WAFS-MISSING-UPPER-ELEV`, `ACL-CLOUD-MISSING-TOP` | A feature misses its volume, the mandatory upper elevation, or a cloud its top. | Supply the elements. |
| `ACL-VOLCANO-ACTIVITY-INVALID` | A volcano `activityStatus` outside the official set. | Correct the value. |
| `DOMAIN-SIGWX-ID`, `DOMAIN-SIGWX-CENTRE`, `DOMAIN-SIGWX-VALID-PERIOD`, `DOMAIN-SIGWX-VERTICAL-LIMITS`, `DOMAIN-SIGWX-NO-FEATURE` | The chart misses its identifier or centre, its validity ends before it starts (an instant, `ValidFromUtc == ValidUntilUtc`, is valid), its vertical limits are not ordered, or it has no mapped feature. | Supply the content. |
| `DOMAIN-CLOUD-ID`, `DOMAIN-CLOUD-AREA`, `DOMAIN-CLOUD-VERTICAL-EXTENT` | Cloud feature without id / area, or whose top is not above its base. | Correct the feature. |
| `DOMAIN-ICING-ID`, `DOMAIN-ICING-AREA`, `DOMAIN-ICING-VERTICAL-EXTENT` | Same checks for icing. | Correct the feature. |
| `DOMAIN-TURBULENCE-ID`, `DOMAIN-TURBULENCE-AREA`, `DOMAIN-TURBULENCE-VERTICAL-EXTENT` | Same checks for turbulence. | Correct the feature. |
| `DOMAIN-JETSTREAM-ID`, `DOMAIN-JETSTREAM-TRAJECTORY`, `DOMAIN-JETSTREAM-SPEED` | Jet stream without id / trajectory, or below the 80 kt ICAO threshold. | Correct the feature. |
| `DOMAIN-TROPOPAUSE-ID`, `DOMAIN-TROPOPAUSE-EMPTY`, `DOMAIN-TROPOPAUSE-CONTOUR-LEVEL` | Tropopause feature without id, without a contour or spot height, or a contour without its level. | Correct the feature. |
| `DOMAIN-RADIATION-ID`, `DOMAIN-SANDSTORM-ID` | Point feature without id. | Supply `gml:id`. |

### Aggregates and value objects (`DomainMapping`)

| Code | Meaning | Typical cause and remediation |
| :--- | :--- | :--- |
| `DOMAIN-METAR-ID`, `DOMAIN-METAR-AERODROME`, `DOMAIN-TAF-ID`, `DOMAIN-TAF-AERODROME` | Aerodrome report without id or aerodrome designator. | Supply the element. |
| `DOMAIN-TAF-VALID-PERIOD`, `DOMAIN-TAF-CANCELLED-VALID-PERIOD`, `DOMAIN-FORECAST-GROUP-PERIOD` | End of a period not strictly after its start (for a forecast group, before its start: an instant is accepted). | Correct the period. |
| `DOMAIN-SIGMET-ID`, `DOMAIN-SIGMET-ATS-UNIT`, `DOMAIN-SIGMET-VALID-PERIOD`, `DOMAIN-SIGMET-CANCELLED-VALID-PERIOD` | SIGMET without id / ATS unit, or with an invalid period. | Correct the report. |
| `DOMAIN-AIRMET-ID`, `DOMAIN-AIRMET-ATS-UNIT`, `DOMAIN-AIRMET-VALID-PERIOD`, `DOMAIN-AIRMET-CANCELLED-VALID-PERIOD`, `DOMAIN-AIRMET-CANCEL-CONTENT`, `DOMAIN-AIRMET-CONDITION-NULL` | AIRMET without id / ATS unit, with an invalid period, content in a cancellation, or a null condition. | Correct the report. |
| `DOMAIN-VAA-ID`, `DOMAIN-VAA-CONDITIONS-NULL`, `DOMAIN-VOLCANO-ID`, `DOMAIN-VONA-ID`, `DOMAIN-QVACI-ID` | Volcanic ash products without id or with null conditions. | Correct the report. |
| `DOMAIN-TC-ID`, `DOMAIN-TC-NAME`, `DOMAIN-TCA-ID`, `DOMAIN-SWX-ID` | Tropical cyclone / space weather products without id or name. | Correct the report. |
| `DOMAIN-BULLETIN-ID`, `DOMAIN-BULLETIN-IDENTIFIER`, `DOMAIN-BULLETIN-EMPTY` | Bulletin without `gml:id` / `bulletinIdentifier`, or with no successfully mapped report. | Correct the envelope; the entry errors are returned together with this code. |
| `DOMAIN-DIRECTION-OUT-OF-RANGE`, `DOMAIN-NEGATIVE-SPEED`, `DOMAIN-NEGATIVE-VISIBILITY`, `DOMAIN-NEGATIVE-RVR` | Physical ranges: direction within [0, 360] degrees, non-negative magnitudes. | Correct the value. |
| `DOMAIN-FL-INVALID-UOM`, `DOMAIN-FL-MISSING-UOM`, `DOMAIN-FL-OUT-OF-RANGE`, `DOMAIN-VERTICAL-LIMIT-INVALID` | Flight level or vertical limit with an invalid unit or value (non-finite, negative flight level...). | Correct the value. |

### Locations of findings

`ValidationError.Location` is `null` when a finding has no position. When it is set, it has one of these forms:

| Source | Form | Example |
| :--- | :--- | :--- |
| Malformed input (`XML-MALFORMED`) | none; `LineNumber` / `LinePosition` | |
| XSD findings | `/` plus the local name of the root element for root-element findings (`XSD-UNKNOWN-ROOT-ELEMENT`); otherwise the source URI of the schema exception when there is one (usually none for in-memory input: use `LineNumber` / `LinePosition`) | `/Unknown` |
| Built-in rules (XSLT 1.0 subset) | absolute XPath that uses **the prefixes of the instance**, one positional step per element | `/iwxxm:METAR[1]/iwxxm:observation[1]/iwxxm:MeteorologicalAerodromeObservation[1]/iwxxm:presentWeather[1]` |
| Official Schematron (`Iwxxm.Net.Validation.Saxon`) | absolute **namespace-independent XPath 1.0**, one positional step per element | see below |

The official Schematron form does not depend on the prefixes or the default namespace of the document, so it can be evaluated by any XPath engine without namespace bindings:

```text
/*[namespace-uri()='http://def.wmo.int/collect/2014' and local-name()='MeteorologicalBulletin'][1]/*[namespace-uri()='http://def.wmo.int/collect/2014' and local-name()='meteorologicalInformation'][2]/*[namespace-uri()='http://icao.int/iwxxm/2025-2' and local-name()='METAR'][1]/...
```

The `[n]` predicate is the position among the siblings with the same expanded name (the second `collect:meteorologicalInformation` above). Attribute steps look like `@*[namespace-uri()='ns' and local-name()='name']`. Namespace URIs come from the input, so they are always emitted as correctly quoted XPath literals.

The compiled official rules (SchXslt 1.10.1, vendored unchanged) write the same path as `/Q{http://icao.int/iwxxm/2025-2}METAR[1]/...`, the XPath 3.0 braced-URI syntax, which `System.Xml.XPath` and other XPath 1.0 / 2.0 engines cannot parse. The adapter therefore rewrites each `Q{ns}name[n]` step while it reads the SVRL report (`Internal/SvrlLocation.cs`); the rewrite is purely syntactic and the positions keep their meaning. Evaluating a location against the instance selects exactly the offending element:

```csharp
using System;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using Iwxxm.Net;
using Iwxxm.Net.Reports;
using Iwxxm.Net.Validation.Saxon;

string xml = System.IO.File.ReadAllText("samples/metar-A3-1.xml")
    .Replace("<iwxxm:qnh uom=\"hPa\">", "<iwxxm:qnh uom=\"mbar\">");

Result<IwxxmDocument> result = new IwxxmParserBuilder().UseOfficialSchematron().Build().Process(xml);
ValidationError error = result.Errors.Single();

XElement offending = XDocument.Parse(xml).XPathSelectElements(error.Location!).Single();
Console.WriteLine(error.Code);
Console.WriteLine(offending.Name.LocalName);
```
```output
METAR_SPECI.MeteorologicalAerodromeObservation-5
MeteorologicalAerodromeObservation
```

---

## Performance notes

Indicative numbers, not guarantees. They were measured with the BenchmarkDotNet project `tests/Iwxxm.Net.Benchmarks` (`--job short`, three iterations, so the error margins are wide) inside the repository's container on an AMD Ryzen 5 6600H limited to 2 logical cores, .NET 10.0.14, Linux. Expect different absolute values on other hardware; compare the ratios and the allocated bytes, which are stable.

| Benchmark | Mean | Allocated | What it shows |
| :--- | ---: | ---: | :--- |
| SIGWX report, standalone (`IwxxmSigwxParser`) | 1.48 ms | 613 KB | Baseline. |
| The same SIGWX report inside a SWIM bulletin (`ParseBulletin`) | 1.49 ms | 652 KB | Within noise of the baseline (BenchmarkDotNet ratio 1.05, RatioSD 0.38; +6% memory): the embedded report is mapped from the already parsed element, it is not serialized and parsed again. |
| METAR, repeated call through the default facade | 0.33 ms | 210 KB | Steady state: compiled schemas and rules, cached code lists. |
| Code list read from the shared resolver | 31 ns | 40 B | One cached `XPathDocument` per code list and process. |
| The same code list parsed on every call | 3.0 ms | 1.1 MB | What a per-transform parse would cost: about nine METAR parses for one code list. |
| First METAR parse in a fresh process | 307 ms | n/a | One-time cost: XSD set and rule compilation plus the first code-list parses (five launches, 288 to 325 ms confidence interval). Call a parser once at start-up to move it out of the first request. |
| All 29 official examples through the default facade | 16 ms | 6.2 MB | Baseline for the whole pipeline (about 0.55 ms per document). |

Reproduce them with `dotnet run --project tests/Iwxxm.Net.Benchmarks -c Release -- --filter "*SigwxInBulletin*" --job short` (and `*ValidationCache*`, `*FullSuiteBaseline*`; `*FirstCall*` must run without `--job`). The unit test `RuleCacheReuseTests` guards the code-list cache without timing: the number of parses is bounded by the number of embedded lists, not by the number of validations.

---

## Domain value objects and spatial primitives

| Value object | Description |
| :--- | :--- |
| **`Wgs84Coordinate`** | Immutable `readonly struct` enforcing WGS84 bounds (latitude in [-90, 90], longitude in [-180, 180]). Values are quantised once at construction to 7 decimal degrees (`Wgs84Coordinate.Precision` = 1e-7, about 1.1 cm) and compared exactly, so `Equals` and `GetHashCode` agree and equality is transitive. |
| **`GeoSurface`** | Closed union of horizontal surfaces: `GeoPolygon` or `GeoCircle`. Two consumption styles: `Match(polygon => ..., circle => ...)` with two functions (a value) or two actions (statements), which forces a handler per case; or pattern matching (`switch (area) { case GeoPolygon p: ...; case GeoCircle c: ...; }`) on the public sealed subtypes, which the compiler does not check for completeness. Used by `EnRoutePhenomenonVolume.Area`, `SpaceWeatherRegion.Areas` and the SIGWX `Cloud`, `Turbulence` and `AirframeIcing` areas. |
| **`GeoCircle`** | Circle from `gml:CircleByCenterPoint`: `Centre` and `Radius` (a `Length`, amount and unit as reported, strictly positive). |
| **`GeoPolygon`** | Immutable polygon with at least 3 distinct vertices, automatic ring closure and optional `InteriorRings` for hollow contours. Equality and hash code cover every exterior and interior vertex. |
| **`VerticalLimit`** | Immutable `readonly struct` keeping a limit exactly as reported: `Amount` (`double?`; `null` for special values and nil limits), `Unit` (`FlightLevel`, `Feet`, `Meters`, `Kilometers`, `StandardMeters`), `Reference` (`Sfc`, `Msl`, `W84`, `Std`, `Other`; `null` when not reported), `SpecialValue` (`GND`, `UNL`, `FLOOR`, `CEILING`) and `NilReason`. "15 km AMSL" is not FL492 and `GND SFC` is not FL000. `TryCompareTo` compares only commensurable limits. |
| **`FlightLevel`** | Derived view (`Number` = hundreds of feet): `VerticalLimit.AsFlightLevel()` returns a flight level only for STD limits in `FL` (or exact hundreds of `FT`). |
| **`ReportStatus`, `PermissibleUsage`, `PermissibleUsageReason`** | Typed report metadata (`common.xsd`). Missing or unknown required values are mapping errors; a report is never presented as operational by default. |
| **`Speed`** | Reported speed (`Amount`) and `SpeedUnit` (`MetersPerSecond`, `Knots`, `KilometersPerHour`); exact conversions `ToMetersPerSecond()`, `ToKnots()`, `ToKilometersPerHour()` (1 kt = 1852/3600 m/s). Equality is exact on `Amount` and unit. |
| **`Length`** | Reported length (`Amount`) and `LengthUnit` (`Meters`, `Feet`, `Kilometers`, `NauticalMiles`, `StatuteMiles`); exact conversions `ToMeters()`, `ToFeet()`, ... (1 ft = 0.3048 m). |
| **BUFR codes** | `Cloud.Distribution`, `Cloud.CloudType`, `Turbulence.Degree` and `AirframeIcing.Degree` are `CodeListValue<CloudDistributionCode / CloudTypeCode / TurbulenceDegreeCode / IcingDegreeCode>`, translated from the WMO BUFR code tables (`0-20-008`, `0-20-012`, `0-11-030`, `0-20-041`), bare codes and TAC abbreviations. Each member's numeric value equals the official code; `Notation` keeps the code as reported. |
| **`CodeListValue<NilReason>`** | `@nilReason` translated against the official register `http://codes.wmo.int/common/nil`: distinguishes `NSW` (`AerodromeForecastGroup.IsNoSignificantWeather`), `NSC` / `NCD` (`AerodromeCloud.IsNoSignificantCloud` / `IsNoCloudDetected`), `VV///`, `//` and `SKC` from content that is not reported. Every nil reason of the model has this type: `AerodromeCloud.NilReason` / `VerticalVisibilityNilReason`, `AerodromeCloudLayer.AmountNilReason` / `BaseNilReason` / `NilReason`, `AerodromeForecastGroup.WeatherNilReason`, `AerodromeObservation.PresentWeatherNilReason` / `ObservationNilReason` (nil `observation`), `Taf.BaseForecastNilReason` (nil `baseForecast`), `SpaceWeatherAnalysis.NilReason` and `VerticalLimit.NilReason`. A known code maps to its member with `Notation` = the code; anything else (an unlisted register code, a case variant, a foreign URI, a bare token such as `unknown`) is `Code = Unknown` with the reference as written in `Notation`, without a warning; the GeoJSON `...NilReason` / `nilReason` properties carry the reason as reported. |
| **`RelationalOperator`** | TAC `P` / `M` qualifiers on wind and gust speeds, RVR and prevailing visibility (`SurfaceWind.MeanSpeedOperator`, `RunwayVisualRange.MeanRvrOperator`, `AerodromeHorizontalVisibility.PrevailingOperator`). |
| **`TranslationMetadata`** | `IwxxmReport.Translation`: translated bulletin id, reception time, translation centre designator and name, and translation time (`null` when the report was not translated from TAC). |

---

## Namespaces and layers

### Public namespaces (consumer view)

Consumers never need a layer name in a `using` directive:

| Namespace | Contents |
| :--- | :--- |
| `Iwxxm.Net` | Facades (`IwxxmParser`, `IwxxmSigwxParser`, `IwxxmGeoJsonExporter`, `IwxxmCsvExporter`), composition root (`IwxxmParserBuilder`), options (`IwxxmParserOptions`, `GeoJsonExportOptions`, `CsvExportOptions`), `Result<T>`, `ValidationError`, `ErrorCategory`, `IwxxmErrorCodes`, `ValidationSeverity`, and the `UseOfficialSchematron()` extension of the optional Saxon package |
| `Iwxxm.Net.Reports` | Domain model: the closed hierarchy (`IwxxmDocument`, `IwxxmReport`, `MeteorologicalBulletin`, `IIwxxmDocumentVisitor<TResult>`, `AerodromeObservation`, `Metar`, `Speci`, `Taf`, `Sigmet`, `Airmet`, `Vona`, `Qvaci`, `Vaa`, `Tca`, `SpaceWx`, `Sigwx`) and the value objects |
| `Iwxxm.Net.Extensibility` | The `ISchematronValidator` port for custom business-rule engines and `IwxxmDocumentContext` |
| `Iwxxm.Net.Validation.Saxon` | `OfficialSchematronValidator` (optional package) |
| `Iwxxm.Net.Export.GeoPackage` | `IwxxmGeoPackageExporter`, `GeoPackageExportOptions`, `GeoPackageVersion`, `GeoPackageContent`, `GeoPackageErrorCodes` (optional package). Its parser members (`ProcessToGeoPackage`, `ProcessFileToGeoPackage`, `ParseToGeoPackage`, `ParseFileToGeoPackage`) are in `IwxxmParserGeoPackageExtensions`, namespace `Iwxxm.Net`. |

Everything else (`Iwxxm.Net.Application.*`, `Iwxxm.Net.Infrastructure.*`, `Iwxxm20252.Generated`) is `internal`.

### Layers (source view)

Folders express the hexagonal layers; IL-level tests (`HexagonalArchitectureTests`, NetArchTest and Mono.Cecil) enforce the dependency rules on the compiled assembly.

```text
src/Iwxxm.Net/
├── Domain/                     # Depends on no other layer and on no System.Xml, System.IO, System.Net or System.Reflection; System.Text.Json only in Reports/GeoJson
│   ├── Common/                 # Result<T>, ValidationError, ErrorCategory, IwxxmErrorCodes, ValidationSeverity (ns Iwxxm.Net)
│   ├── ValueObjects/           # Wgs84Coordinate, GeoPolygon, VerticalLimit, SurfaceWind, ..., CodeLists/ (ns Iwxxm.Net.Reports)
│   └── Aggregates/             # IwxxmDocument, IwxxmReport, IIwxxmDocumentVisitor<TResult>, aggregates (ns Iwxxm.Net.Reports)
├── Reports/GeoJson/            # The typed GeoJSON DTOs (ns Iwxxm.Net.Reports): the only Domain types that use System.Text.Json attributes and converters
├── Application/                # Depends only on Domain (no System.Xml)
│   ├── Options/                # IwxxmParserOptions, GeoJsonExportOptions                            (ns Iwxxm.Net)
│   ├── Ports/Out/              # Outbound ports (driven adapters)                                    (ns Iwxxm.Net.Extensibility: ISchematronValidator, IwxxmDocumentContext; others internal, ns Iwxxm.Net.Application.Ports.Out)
│   └── UseCases/               # BoundedDocumentBuffer, ValidationPipeline, PipelineGuard (internal helpers)
├── Infrastructure/             # Driven adapters, all internal
│   ├── Generated/              # SIGWX transport model (hand-maintained, namespace Iwxxm20252.Generated)
│   ├── Resources/              # EmbeddedResourceLoader and EmbeddedXmlUrlResolver (air-gapped XSD, XSLT, RDF)
│   ├── Validation/             # XsdValidator, XsltSchematronValidator, DisabledSchematronValidator
│   ├── Serialization/          # SigwxXmlDeserializer + AttributeDrivenXmlReader
│   ├── Mapping/                # IwxxmSuiteMapper (composite), SigwxDocumentMapper, UomMeasureReader, GmlCoordinateTokenizer
│   │   ├── Reports/            # One mapper per report family + IwxxmReportMapperRegistry (dispatch by root QName)
│   │   ├── Xml/                # Shared LINQ to XML readers: GML time and geometry, AIXM features, text, error codes
│   │   ├── CodeLists/          # WMO code-list anti-corruption layer (tables checked against the embedded RDFs)
│   │   └── Wafs/               # WAFS and compact SIGWX mappers, one extractor per phenomenon family
│   └── GeoJson/                # Rfc7946GeoJsonExporter + GeoJsonFeatureCollector (an IIwxxmDocumentVisitor); GeoJsonFeature holds the typed IGeoJsonProperties DTO
│       ├── Features/           # One feature builder per report family (they construct the typed DTOs directly) + PropertyParts.cs (ReportHeader, MeasureParts, VerticalLimitParts, GeometryParts)
│       ├── Serialization/      # GeoJsonSerializer (System.Text.Json with GeoJsonSerializerOptions)
│       └── Writing/            # Geometry factory, antimeridian splitter and FeatureCollection writer
├── Composition/                # IwxxmParserBuilder: the only place that references Infrastructure  (ns Iwxxm.Net)
└── Presentation/               # Facades running the pipeline over outbound ports                   (ns Iwxxm.Net)

src/Iwxxm.Net.Validation.Saxon/ # Optional driven adapter package (net10.0): ISchematronValidator over SaxonCS-HE
src/Iwxxm.Net.Export.GeoPackage/ # Optional export package (netstandard2.0): GeoPackage writer over Microsoft.Data.Sqlite, reads the features of the core GeoJSON collector
```

The rules checked by `HexagonalArchitectureTests`: Domain depends on nothing outside the Domain, with one exception: the types declared in `src/Iwxxm.Net/Reports/GeoJson` (the GeoJSON output DTOs, which share the namespace `Iwxxm.Net.Reports`) may use `System.Text.Json`, and the test identifies them by exact full name, so no other Domain type may depend on it; Application depends only on Domain; Presentation never depends on Infrastructure or `System.Xml`; Infrastructure is reached only through the composition root and never calls facades; `Iwxxm20252.Generated` and Infrastructure types are not public; public types live only in the documented namespaces; every root-namespace type is assigned to a layer; and `Iwxxm.Net` has no third-party runtime dependency (only the Microsoft `System.*` packages and `Microsoft.Bcl.AsyncInterfaces`). See [CONTRIBUTING.md](../CONTRIBUTING.md#hexagonal-architecture-rules) for the contributor view.
