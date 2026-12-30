# Contributing to Iwxxm.Net

Thank you for contributing to **Iwxxm.Net**, the ICAO/WMO IWXXM 2025-2 library for .NET! This document outlines the pull request workflow, development setup, architectural guidelines, documentation checks and build/packaging workflows. For a map of the documentation itself, see [docs/README.md](docs/README.md).

## Code of Conduct

This project adheres to the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code and keep discussions constructive and respectful.

## Submitting a Pull Request

1. **Fork and branch**: Fork the repository and create a descriptive branch from `main` (e.g., `fix/sigmet-circle-geometry`, `feat/taf-cancellation`, `docs/guide-typo`).
2. **Keep changes focused**: Follow the hexagonal architecture rules below and keep commits logical. Use [Conventional Commits](https://www.conventionalcommits.org/) style (`feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `build:`, `chore:`).
3. **Verify locally**:
   - Build in `Release` with zero warnings (`dotnet build Iwxxm.Net.slnx -c Release`).
   - Ensure all unit, integration, `HexagonalArchitectureTests`, and golden-master tests pass (`dotnet test Iwxxm.Net.slnx -c Release`).
   - If you changed public APIs or documented behaviour, update the runnable snippets in `README.md`, `docs/GUIDE.md`, or `docs/REFERENCE.md`.
4. **Open the PR**: Fill in the pull request template, explain *what* changed and *why*, and link any related issue.

---

## Prerequisites

- **.NET 10 SDK** (configured in [`global.json`](global.json); native `.slnx` solution support).
- `Iwxxm.Net` multi-targets **`netstandard2.0`** and **`netstandard2.1`**; the optional `Iwxxm.Net.Validation.Saxon` package and the test projects target **`net10.0`**; the optional `Iwxxm.Net.Export.GeoPackage` package targets **`netstandard2.0`** and depends on `Microsoft.Data.Sqlite` (its tests also run on `net48` like the core tests). On Windows the core test project also targets **`net48`**, so `netstandard2.0` runs on .NET Framework (keep test code .NET Framework-compatible: no `string.Contains(string, StringComparison)`, span-only or .NET-only APIs). Golden-master comparisons run on .NET only (`#if !NETFRAMEWORK`). The `net48` target uses the test-only `System.Text.Json` package (Central Package Management, never shipped).
- **`net48` outside Windows (opt-in)**: set `IWXXM_TEST_NET48=true` (environment variable or `-p:IWXXM_TEST_NET48=true`) to add `net48` to the core test project on Linux or macOS; the SDK compiles it against the `Microsoft.NETFramework.ReferenceAssemblies` package. `podman build --target net48-compile .` compiles it; `podman build --target net48-test .` also runs it (and the GeoPackage tests, which need a `dllmap` for `libdl` and `-noshadow`, both set by the stage) under Mono with the xunit console runner (an approximation: the authoritative .NET Framework run is the Windows CI job). The default build and `--target pack` are unchanged.
- The reference build is the container pipeline: `podman build --target test -t iwxxm-net-test .` (or `docker build`).
- `tools/run-local-ci.sh` never publishes packages and never forwards `GITHUB_TOKEN`. Publishing belongs to the GitHub Actions workflow; a local publish needs the explicit `--publish` flag, `IWXXM_NUGET_PUBLISH_API_KEY`, an explicit `PACKAGE_VERSION` and a clean git tree (see README).

---

## Local Development Setup

1. **Restore local .NET tools** (installs `dotnet-xscgen` from [`.config/dotnet-tools.json`](.config/dotnet-tools.json), used only by the optional reference scaffold described below):
   ```bash
   dotnet tool restore
   ```

2. **Restore & Build the Solution (`.slnx`)**:
   ```bash
   dotnet build Iwxxm.Net.slnx -c Release
   ```

3. **Run Unit, Integration & Architecture Tests**:
   ```bash
   dotnet test Iwxxm.Net.slnx -c Release
   ```

4. **Generate the NuGet & Symbol Packages (`.nupkg` and `.snupkg`)**:
   ```bash
   dotnet pack src/Iwxxm.Net/Iwxxm.Net.csproj -c Release -o ./artifacts
   dotnet pack src/Iwxxm.Net.Validation.Saxon/Iwxxm.Net.Validation.Saxon.csproj -c Release -o ./artifacts
   dotnet pack src/Iwxxm.Net.Export.GeoPackage/Iwxxm.Net.Export.GeoPackage.csproj -c Release -o ./artifacts
   ```

---

## Benchmarks

`tests/Iwxxm.Net.Benchmarks` holds the BenchmarkDotNet suites (`[MemoryDiagnoser]`): the parser micro-benchmarks and `PipelineBenchmarks.cs` (SIGWX in a bulletin versus standalone, repeated and first call of the validation path with the cached RDF code lists, full-suite baseline). Run them in the container image so that the numbers are comparable, and label any number you publish as indicative with the hardware:

```bash
podman build --target build -t iwxxm-net-build .
podman run --rm iwxxm-net-build dotnet run --project tests/Iwxxm.Net.Benchmarks -c Release --no-build -- --filter "*SigwxInBulletin*" --job short
# FirstCallBenchmarks uses its own cold-start job: run it without --job
podman run --rm iwxxm-net-build dotnet run --project tests/Iwxxm.Net.Benchmarks -c Release --no-build -- --filter "*FirstCall*"
```

Timings are never asserted in tests. Regressions that matter are guarded by deterministic tests instead (for example `RuleCacheReuseTests` counts code-list parses).

---

## Documentation

The guide ([docs/GUIDE.md](docs/GUIDE.md)), the reference ([docs/REFERENCE.md](docs/REFERENCE.md)) and the README contain runnable C# snippets. They must keep compiling against the public API, so when you change a public member or a behaviour that a snippet shows, update the docs in the same change.

Conventions:

- A ` ```csharp ` block is a self-contained snippet (explicit `using` directives, top-level statements). A block that only declares types (for example `Levels` or `DescribeVisitor`) is shared with the snippets that follow it.
- A ` ```output ` block directly after a snippet is its real output. Shorten long outputs with a line that contains only `...`; every other line must appear, in order, in the actual output.
- Paths such as `samples/metar-A3-1.xml` refer to the official examples under `tests/Iwxxm.Net.Tests/Samples/` copied into the snippet project's `samples/` folder.
- Diagrams are Mermaid blocks (rendered by GitHub) or hand-written SVG files in `docs/assets/` with an explicit neutral background rect (they must read well in light and dark themes). Do not commit third-party images; link to the original page and state its licence.
- Documentation is written in English.

To verify the snippets, pack the library and compile them in a throwaway project outside the repository, ideally inside a container so that nothing depends on your local SDK:

```bash
podman build --target pack -t iwxxm-net-pack .
podman run --rm -v "$PWD/artifacts:/out:Z" iwxxm-net-pack sh -c 'cp /workspace/artifacts/*.nupkg /out/'
# Create a net10.0 console project in a temporary folder, add a nuget.config pointing at ./artifacts,
# reference Iwxxm.Net and Iwxxm.Net.Validation.Saxon, wrap each snippet in a method, and run it from a
# folder that contains the samples/ directory. Compare the printed text with the output block.
```

Before committing, also check that every relative link and anchor in the Markdown files resolves, that the SVG files are well-formed XML (for example with `python3 -c "import xml.dom.minidom,sys; xml.dom.minidom.parse(sys.argv[1])" file.svg`) and that the Mermaid blocks render (for example with `mermaid-cli`).

---

## SIGWX Transport Model (hand-maintained)

The internal transport classes in `Iwxxm20252.Generated` (`src/Iwxxm.Net/Infrastructure/Generated/Iwxxm20252.Generated.cs`) follow the hand-written, NON-STANDARD legacy schema subset under `src/Iwxxm.Net/Resources/Xsd/Legacy/`, but they are **maintained by hand**: they contain code that no generator reproduces, and no build target regenerates them. When the legacy schemas change, edit the file by hand. To compare against a fresh generator scaffold, run:

```bash
./tools/generate-xsd-classes.sh
```

It writes the raw `xscgen` output to `artifacts/xscgen-reference/` (git-ignored) and never touches the hand-maintained file. The file name and namespace are historical; Roslyn still treats `*.Generated.cs` files as generated code, so analyzers skip it.

The official WMO IWXXM 2025-2 schemas and their imports (`src/Iwxxm.Net/Resources/Xsd/Official/`) and the official RDF code lists (`src/Iwxxm.Net/Resources/Codelists/`) are byte-identical copies of [wmo-im/iwxxm](https://github.com/wmo-im/iwxxm) (`IWXXM/`, `externalSchema/`, `IWXXM/rule/*.rdf`). Never edit them; to upgrade, copy the new upstream files unchanged, keeping their relative paths, and include only the files reachable from `iwxxm.xsd` / `iwxxm-collect.xsd`.

The same rule applies to `src/Iwxxm.Net.Validation.Saxon/Resources/Schematron/iwxxm.sch` (official `IWXXM/rule/iwxxm.sch`, SHA-256 checked by a test) and to the vendored SchXslt 1.10.1 files under `src/Iwxxm.Net.Validation.Saxon/Resources/SchXslt/` (keep `LICENSE`). Whenever you add, remove or upgrade a vendored file or a package dependency, update [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) (its last section explains how); the file is packed into every NuGet package. The Saxon package reads the RDF code lists from the `Iwxxm.Net` assembly through their manifest names `Iwxxm.Net/Resources/Codelists/*.rdf`; renaming them is a breaking change for that package.

---

## GeoJSON Conformance Rule

Every GeoJSON document the library exports MUST conform to [RFC 7946](https://www.rfc-editor.org/rfc/rfc7946). This applies to the exporter output, to the public DTOs and to any code path that serializes GeoJSON. The conformance is checked on the output: `tests/Iwxxm.Net.Tests/GeoJsonRfc7946Tests.cs` validates every golden GeoJSON file against the structural rules. The reading path accepts the shapes the exporter writes and rejects the others. Concretely:

- A position is always a JSON array `[longitude, latitude]` (this library never writes altitude; its position reader accepts exactly two elements), in every serializer path, including a plain `System.Text.Json` serializer applied to a public type.
- A non-finite coordinate is an error, never a value written as text or `null` inside a position.
- A test must fail if a public GeoJSON type serialized with default options writes anything other than the RFC shape.

A change that breaks this rule is not accepted, whatever the consumer convenience.

## Hexagonal Architecture Rules

All contributions are verified automatically by IL-level tests in [`HexagonalArchitectureTests`](tests/Iwxxm.Net.Tests/HexagonalArchitectureTests.cs) (NetArchTest.Rules / Mono.Cecil, test-only). Layers are identified by folder-aligned internal namespaces plus an explicit catalog of the public root-namespace types (`ArchitectureLayers`); a new public root type fails the build until it is assigned to a layer.

| Layer | Folder | Namespace(s) | May depend on |
| :--- | :--- | :--- | :--- |
| Domain | `Domain/` | `Iwxxm.Net.Reports`; `Result<T>`, `ValidationError`, `ErrorCategory`, `ValidationSeverity` in `Iwxxm.Net` | nothing (no `System.Xml`, `System.IO`, `System.Net`, `System.Reflection`); the one exception is `System.Text.Json` on the GeoJSON output DTOs declared in `src/Iwxxm.Net/Reports/GeoJson`, identified by exact full name because the folder shares the namespace `Iwxxm.Net.Reports` (`HexagonalArchitectureTests.Domain_SystemTextJson_OnlyInTheGeoJsonContract` and `Domain_DependsOnNothingOutsideTheDomain`) |
| Application | `Application/` (`Options`, `Ports/Out`, `UseCases` = internal pipeline helpers) | `Iwxxm.Net` (options), `Iwxxm.Net.Extensibility` (public: `ISchematronValidator`, `IwxxmDocumentContext`), `Iwxxm.Net.Application.*` (internal pipeline helpers and the single-implementation outbound ports in `Application.Ports.Out`) | Domain (no `System.Xml`) |
| Infrastructure | `Infrastructure/` | `Iwxxm.Net.Infrastructure.*`, `Iwxxm20252.Generated` (all `internal`) | Domain, Application; never facades or the composition root |
| Composition root | `Composition/` | `IwxxmParserBuilder` in `Iwxxm.Net` | everything |
| Presentation | `Presentation/` | facades in `Iwxxm.Net` | Domain, Application options, internal pipeline helpers, outbound ports, composition root (default instances only); never Infrastructure or `System.Xml` |

Further rules:

1. **Microsoft Runtime Dependencies Only**: Do not add runtime `<PackageReference>` items other than `System.*` and `Microsoft.*` packages to `src/Iwxxm.Net/Iwxxm.Net.csproj`. Only build-time packages with `PrivateAssets="all"` are permitted (SourceLink is provided by the .NET SDK and needs no package). The pack stage and the release workflow fail if the `Iwxxm.Net` nuspec declares a dependency outside those families. Optional engines go to separate adapter packages (e.g. `Iwxxm.Net.Validation.Saxon`) that implement a public outbound port.
2. **Public API**: public types live only in `Iwxxm.Net`, `Iwxxm.Net.Reports` and `Iwxxm.Net.Extensibility`; consumers must never need a layer name in a `using` directive. Outbound ports receive the neutral `IwxxmDocumentContext` (HEX-01) and return `Result<T>` / `ValidationError`, never `System.Xml` types. Input documents are read in exactly one place, `Infrastructure/Xml/SecureXml` (hardened `XmlReaderSettings`, parse-once cache); the facade parses the document before any adapter runs (`HexagonalArchitectureTests.InputXmlReaderSettings_AreCreatedOnlyBySecureXml`). Facades run the pipeline directly over the outbound ports (HEX-02); there are no inbound ports or use cases. Facade constructors are `internal`: consumers obtain a parser only through `IwxxmParser.Default` (and the static helpers) or `IwxxmParserBuilder`, and the only public extension points are `ISchematronValidator` and `IwxxmDocumentContext`; do not add new public ports without a second adapter.
3. **Error contract**: `ValidationError.Code` strings are the stable contract; `ErrorCategory` names stay technology-agnostic.
4. **Coding Standards**: Follow [`.editorconfig`](.editorconfig) and write all XML documentation and code comments in **English**. Every public and protected member must carry an XML documentation comment, because warning CS1591 is enforced (the Release build treats warnings as errors); say what the member means in IWXXM or the domain, not just its name.
5. **Public API tracking**: the three shipping projects (`Iwxxm.Net`, `Iwxxm.Net.Export.GeoPackage`, `Iwxxm.Net.Validation.Saxon`) use `Microsoft.CodeAnalysis.PublicApiAnalyzers`. `PublicAPI.Shipped.txt` lists the public API of the last published version and must not be edited by hand for a new member; `PublicAPI.Unshipped.txt` lists what changed since. Adding, changing or removing a public or protected member without updating these files fails the build (`RS0016`, `RS0017`) in Release because warnings are errors there. In the IDE, apply the code fix "Add to public API" (it appends the exact line to `PublicAPI.Unshipped.txt`), or copy the symbol line from the diagnostic. A removed or changed member is recorded in `PublicAPI.Unshipped.txt` as `*REMOVED*` followed by the old line. The files are analyzer inputs only and are never packed. Both target frameworks of `Iwxxm.Net` share one file because their public surface is identical (checked for `2.0.0-beta.3`); if a member ever exists on one target only, keep one pair of files per target in separate folders (the analyzer matches the file name `PublicAPI.Shipped.txt` in any folder) and include each pair with a condition on the target.

---

## Adding or Changing a Report Family

IWXXM 2025-2 defines a closed catalog of report types, so extension points are static (no reflection or plug-ins). Each report family is isolated in its own files so that a change to one family cannot regress another:

1. **Domain**: add the aggregate in `Domain/Aggregates` (namespace `Iwxxm.Net.Reports`) as a `sealed` class deriving from `IwxxmReport` (the hierarchy under the closed root `IwxxmDocument` is closed: every abstract type has a `private protected` constructor, so only this assembly can add document types; `MeteorologicalBulletin` is the only non-report branch), override the abstract members, implement `Accept<TResult>` as `visitor.Visit(this)`, and add a `Visit` overload to `IIwxxmDocumentVisitor<TResult>`. Use the operational name of the report (`Metar`, `Taf`, `Sigmet`, ...; no `Report` suffix) and put its value objects in `Domain/ValueObjects` with structural equality (`IEquatable<T>`, `==`/`!=`). Code-list references are translated in `Infrastructure/Mapping/CodeLists` into `CodeListValue<TCode>` (table checked against the embedded official RDF by `CodeListTranslationTests`), never stored as URIs. Every visitor (including `GeoJsonFeatureCollector`) then fails to compile until it handles the new type.
2. **Mapping (LINQ to XML)**: add `Infrastructure/Mapping/Reports/<Family>Mapper.cs` with a static `Map(XElement root)` that starts with `ReportHeader.Read(root, errors)` and reuses the shared readers in `Infrastructure/Mapping/Xml` (`GmlTimeReader`, `GmlGeometryReader`, `AixmFeatureReader`, `XmlValueReader`, `MappingErrors`, `UcumUnits`) and `UomMeasureReader` / `VerticalLimitReader`. Register the root element QName in `IwxxmReportMapperRegistry`; `IwxxmSuiteMapper` stays a thin composite (document loading, SIGWX and bulletin dispatch).
3. **SIGWX phenomena**: add or change the extractor of the phenomenon family in `Infrastructure/Mapping/Wafs` and, for WAFS features, its phenomenon suffix in the `WafsForecastMapper` table.
4. **GeoJSON**: add the typed properties DTO in `src/Iwxxm.Net/Reports/GeoJson` (derive from `GeoJsonPropertiesBase`, implement `IGeoJsonReportProperties` and, when it has a validity period, `IGeoJsonValidityProperties`; the member order is the output order) and its row in `GeoJsonFeatureTypeTable` (the enumeration, the wire name and the schema derive from it, with no reflection). Then add `Infrastructure/GeoJson/Features/<Family>FeatureBuilder.cs`: it constructs the DTO directly, copying values member by member (the shared pieces are in `Features/PropertyParts.cs`: `ReportHeader`, `MeasureParts`, `VerticalLimitParts`, `GeometryParts`; the text forms are in `GeoJsonProperties`), and returns `GeoJsonFeature` instances (`GeoJsonFeature.ForPoint`, `ForLineString` or `ForPolygon` take the id, the geometry source and a `Func<GeometryParts, IGeoJsonProperties>`). Call the builder from the new `Visit` overload of `GeoJsonFeatureCollector`. There is no property bag and no binder: the serializer writes the DTO as is, so the DTO decides the JSON members and their order. The JSON writers in `Infrastructure/GeoJson/Writing` are shared and should not need changes.
5. Add an official example to `tests/Iwxxm.Net.Tests/Samples/wmo-examples` (byte-identical) and generate its golden files (below).

Keep each file to one responsibility (as a guide, under about 300 lines).

---

## Scale Tests

[`ScaleTests`](tests/Iwxxm.Net.Tests/Scale/ScaleTests.cs) look for super-linear time and memory in the pipeline, because the library bounds the document size (50 MiB) and the element depth (128) but not the time or the number of vertices. Each scenario scales a real WMO example by templating (a polygon with N vertices, a ring that crosses the antimeridian many times, polar caps, a bulletin of N reports), measures the median time and the thread's allocated bytes (not on net48) at four growing sizes after a warm-up, and asserts that the cost of the largest input stays below the quadratic cost (about 10x time and 6x allocations for a 4x larger input). No absolute timing is asserted; the table of each scenario and its log-log exponent are written to the test output (`--logger "console;verbosity=detailed"`). The tests share one non-parallel collection, carry `[Trait("Category", "Scale")]` and take about 20 seconds on net10.0:

```bash
podman build --target build -t iwxxm-net-build .
podman run --rm iwxxm-net-build dotnet test tests/Iwxxm.Net.Tests/Iwxxm.Net.Tests.csproj -c Release --no-build \
  --filter "Category=Scale" --logger "console;verbosity=detailed"
```

A scenario that is skipped documents a measured finding; remove its `Skip` to reproduce it. At present no scenario is skipped (TD-SCALE-1 is resolved).

---

## Golden-Master (Characterization) Tests

[`GoldenMasterTests`](tests/Iwxxm.Net.Tests/GoldenMaster/GoldenMasterTests.cs) compare, for every official example in `Samples/wmo-examples` and both SIGWX samples, three outputs against committed files in `tests/Iwxxm.Net.Tests/Golden/{suite,sigwx}/`:

- `<sample>.domain.txt`: the full mapped Domain model, written by the test-only `CanonicalDomainDumper` (reflection over public properties in ordinal order, invariant culture, round-trip numbers, ISO 8601 instants);
- `<sample>.pretty.geojson`: GeoJSON with `GeoJsonExportOptions.Pretty`;
- `<sample>.compact.geojson`: compact GeoJSON without `bbox`.

A refactor must leave every golden file unchanged. If a behaviour change is intentional, document it in `CHANGELOG.md` and regenerate the goldens by running the tests with `IWXXM_UPDATE_GOLDEN=1` (files are written to the source `Golden/` directory, found by walking up from the test output directory to `Iwxxm.Net.Tests.csproj`), or with `IWXXM_UPDATE_GOLDEN=<directory>` to write them elsewhere. Then review the diff before committing:

```bash
IWXXM_UPDATE_GOLDEN=1 dotnet test tests/Iwxxm.Net.Tests/Iwxxm.Net.Tests.csproj -c Release --filter "FullyQualifiedName~GoldenMaster"
git diff --stat tests/Iwxxm.Net.Tests/Golden
```

With the container build, mount the golden directory and pass the variable:

```bash
podman build --target build -t iwxxm-net-build .
podman run --rm -v "$PWD/tests/Iwxxm.Net.Tests/Golden:/golden:Z" -e IWXXM_UPDATE_GOLDEN=/golden iwxxm-net-build \
  dotnet test tests/Iwxxm.Net.Tests/Iwxxm.Net.Tests.csproj -c Release --no-build --filter "FullyQualifiedName~GoldenMaster"
```

The JSON Schemas of the GeoJSON `properties` (`src/Iwxxm.Net/Resources/GeoJsonSchema/*.schema.json`, embedded in the package) are generated from the public DTOs, and `GeoJsonSchemaTests` fails when an embedded schema differs from the generated one. After an intentional change to a GeoJSON DTO, rewrite the files with `IWXXM_UPDATE_SCHEMAS=1` (the run deletes the existing `*.schema.json` files of that directory and writes the generated ones), then run the tests again without the variable. The first run reports a failure when the schemas were stale; that is expected, because the schemas are embedded at build time and the check reads the assembly built before they were rewritten:

```bash
IWXXM_UPDATE_SCHEMAS=1 dotnet test tests/Iwxxm.Net.Tests/Iwxxm.Net.Tests.csproj -c Release -f net10.0 --filter "FullyQualifiedName~GeoJsonSchemaTests"
git diff --stat src/Iwxxm.Net/Resources/GeoJsonSchema
dotnet test tests/Iwxxm.Net.Tests/Iwxxm.Net.Tests.csproj -c Release -f net10.0 --filter "FullyQualifiedName~GeoJsonSchemaTests"
```

The GeoPackage package has the same kind of golden files, in `tests/Iwxxm.Net.Export.GeoPackage.Tests/Golden/`: `GeoPackageGoldenTests` writes a few samples through the public API with a fixed `LastChangeUtc` and compares a canonical text dump of the file (pragmas, schema, rows in rowid order, geometries as WKT with 17 significant digits; never the file bytes, whose header carries the SQLite version) with `<sample>.dump.txt`. The comparison runs on .NET only, like the core goldens. This package has its own variable, `IWXXM_GPKG_UPDATE_GOLDEN=1` (or `true`; any other value, such as a path, is rejected, and `IWXXM_UPDATE_GOLDEN` is not read). The files are written to the source `Golden/` directory and the run then fails on purpose, so it cannot be mistaken for a passing run: regenerate, rerun without the variable, and review the diff:

```bash
IWXXM_GPKG_UPDATE_GOLDEN=1 dotnet test tests/Iwxxm.Net.Export.GeoPackage.Tests -c Release -f net10.0 --filter "FullyQualifiedName~GeoPackageGoldenTests"   # fails by design
dotnet test tests/Iwxxm.Net.Export.GeoPackage.Tests -c Release -f net10.0 --filter "FullyQualifiedName~GeoPackageGoldenTests"
git diff --stat tests/Iwxxm.Net.Export.GeoPackage.Tests/Golden
```

Two scripts check the `.gpkg` files against GDAL, an independent reader. They are not part of the unit tests or of the workflow, need podman and a built test image (`podman build --target test -t iwxxm-net-test .`) and pull a pinned GDAL image the first time: `tools/validate-geopackage-file.sh` writes a file for every sample and checks it with `ogrinfo`, SQLite's integrity checks and GDAL's own GeoPackage validator, and `tools/validate-geopackage-geometry.sh` compares the geometry blobs with what GDAL reads. The demo application can also write a file (`--geopackage`); see its [README](samples/Iwxxm.Net.Demo/README.md).
