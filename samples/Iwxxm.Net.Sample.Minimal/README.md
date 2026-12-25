# Iwxxm.Net.Sample.Minimal

The smallest program that uses the library: parse one IWXXM 2025-2 file, say what it is, show the warnings and errors, and print the GeoJSON of the document, in a short [Program.cs](Program.cs).

It needs **nothing but `Iwxxm.Net`**: the project has one `ProjectReference` to the core and no `PackageReference` of its own (no Schematron engine, no SQLite); the library itself brings `System.Text.Json` and a few Microsoft packages transitively. For the exports to GeoPackage, the complete official Schematron and the other options, see the [demo](../Iwxxm.Net.Demo/README.md).

## What it shows

| Step | API |
| :--- | :--- |
| Parse a file; the result carries the errors and the warnings, nothing is thrown for a bad document | `IwxxmParser.ParseFile(path)` returns `Result<IwxxmDocument>` |
| What the document is | `document.ReportType`, `document.IssueTimeUtc` |
| The document as RFC 7946 GeoJSON | `IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Pretty)` |

The exit status is 0 when the document was parsed, 1 when it has errors or the export failed, 2 for a usage error. Warnings and errors are written to standard error, the result to standard output.

## Run it

The repository pins SDK 10 in `global.json`. The sample targets `net10.0`; the library itself targets `netstandard2.0` and `netstandard2.1`, so a classic .NET Framework project (4.6.2 and later) or any modern project references it in the same way (`dotnet add package Iwxxm.Net`).

```bash
dotnet run --project samples/Iwxxm.Net.Sample.Minimal -c Release -- tests/Iwxxm.Net.Tests/Samples/wmo-examples/sigmet-A6-2-TC.xml
```

```output
Report type: TropicalCycloneSigmet
Issue time:  2012-08-25 16:00:00Z
GeoJSON:     3 feature(s)
{
  "type": "FeatureCollection",
  ...
```

With podman only (nothing installed on the host):

```bash
podman run --rm -v "$PWD":/workspace -w /workspace mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet run --project samples/Iwxxm.Net.Sample.Minimal -c Release -- tests/Iwxxm.Net.Tests/Samples/wmo-examples/sigmet-A6-2-TC.xml
```

The build writes `bin/` and `obj/` in the sample folder, which Git ignores.

## Build

Like the demo, it is in `Iwxxm.Net.slnx`, so the solution build compiles both samples in Release with warnings as errors, in the CI workflow (Ubuntu and Windows) and in the `build` stage of the `Dockerfile` (`podman build --target build .`). They are never run, tested or packed, and are in no NuGet package.
