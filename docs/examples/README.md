# Example outputs

GeoJSON and GeoPackage files written by Iwxxm.Net for five small IWXXM 2025-2 documents, so that you can look at the output without installing anything.

They are written from the sources of this repository (the content of `1.1.0`, which `iwxxm_metadata` records as `library_version`, plus the SIGWX vertical bounds of the unreleased change: the `metadata` of the two SIGWX GeoJSON files and the `lower_elevation*` / `upper_elevation*` columns of `iwxxm_reports`), not downloaded from a package. The XML sources are not copied here; they are test samples:

| Name | Source XML |
| :--- | :--- |
| `metar-A3-1` | [metar-A3-1.xml](../../tests/Iwxxm.Net.Tests/Samples/wmo-examples/metar-A3-1.xml) (WMO example) |
| `taf-A5-1` | [taf-A5-1.xml](../../tests/Iwxxm.Net.Tests/Samples/wmo-examples/taf-A5-1.xml) (WMO example) |
| `sigmet-A6-2-TC` | [sigmet-A6-2-TC.xml](../../tests/Iwxxm.Net.Tests/Samples/wmo-examples/sigmet-A6-2-TC.xml) (WMO example, tropical cyclone SIGMET) |
| `sigwx-swh-2025-2` | [sigwx-swh-2025-2.xml](../../tests/Iwxxm.Net.Tests/Samples/sigwx-swh-2025-2.xml) (SIGWX sample of this repository) |
| `WAFS-Example` | [WAFS-Example.xml](../../tests/Iwxxm.Net.Tests/Samples/wmo-examples/WAFS-Example.xml) (WMO example, WAFS SIGWX with jet streams, clouds, turbulence and icing) |

The WMO examples are test data of this project; see section 4 of [THIRD-PARTY-NOTICES.md](../../THIRD-PARTY-NOTICES.md).

## The files

For each name there are two files:

- `<name>.geojson`: the GeoJSON export, indented (`GeoJsonExportOptions.Pretty`). Library call: `IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Pretty)`.
- `<name>.gpkg`: the GeoPackage export with the default options (`GeoPackageExportOptions.Default`: GeoPackage 1.4, `GeoPackageContent.SchemaExtension | GeoPackageContent.TypedViews`). Library call: `IwxxmGeoPackageExporter.Default.Export(document, path)`.

Both were written by the demo application, one run per document:

```bash
dotnet run --project samples/Iwxxm.Net.Demo -c Release -- <source.xml> --geojson <name>.geojson --pretty --geopackage <name>.gpkg
```

To regenerate all ten files (podman, the pinned .NET SDK image, network access once to restore the NuGet packages):

```bash
tools/generate-examples.sh
```

| File | Bytes | GeoJSON features | Feature tables | Typed views (`iwxxm_v_*`) | Other tables |
| :--- | ---: | ---: | :--- | :--- | :--- |
| `metar-A3-1.geojson` | 1349 | 1 | | | |
| `metar-A3-1.gpkg` | 102400 | | `iwxxm_points` (1) | `aerodrome_observations` | 3 |
| `taf-A5-1.geojson` | 1042 | 1 | | | |
| `taf-A5-1.gpkg` | 98304 | | `iwxxm_points` (1) | `taf_forecasts` | 3 |
| `sigmet-A6-2-TC.geojson` | 4571 | 3 | | | |
| `sigmet-A6-2-TC.gpkg` | 135168 | | `iwxxm_points` (2), `iwxxm_polygons` (1) | `sigmet_volumes`, `tropical_cyclone_centres` | 3 |
| `sigwx-swh-2025-2.geojson` | 3953 | 5 | | | |
| `sigwx-swh-2025-2.gpkg` | 172032 | | `iwxxm_points` (3), `iwxxm_lines` (1), `iwxxm_polygons` (1) | `jetstream_axes`, `jetstream_symbols`, `clouds`, `tropopause_spot_heights`, `volcanoes` | 3 |
| `WAFS-Example.geojson` | 12475 | 14 | | | |
| `WAFS-Example.gpkg` | 204800 | | `iwxxm_points` (9), `iwxxm_lines` (1), `iwxxm_polygons` (4) | `jetstream_axes`, `jetstream_symbols`, `clouds`, `turbulence`, `icing`, `tropopause_contours`, `volcanoes`, `tropical_cyclones`, `sandstorms`, `radiation_incidents` | 3 |

The numbers in brackets are row counts. "Other tables" are `iwxxm_attributes` (no rows in any of these files), `iwxxm_reports` and `iwxxm_metadata`. Every view repeats features of the base tables, so GDAL lists each feature twice (once as the base table, once as the view): a GeoPackage here has 5 to 16 layers in total, counting the three non-spatial tables. `WAFS-Example` reports one warning when it is parsed (`ACL-SIGWX-FEATURE-BY-REFERENCE`): a feature that is given only by a reference to an online resource is skipped, which is why the GeoJSON has 14 features.

## Open them

With GDAL, no installation needed beyond the image (the one that `tools/validate-geopackage-file.sh` uses):

```bash
ogrinfo -ro -al -so docs/examples/WAFS-Example.gpkg             # every layer: geometry type, extent, fields
ogrinfo -ro -al -so docs/examples/metar-A3-1.geojson            # the GeoJSON with the same tool
ogrinfo -ro -q -sql "SELECT feature_id, level, level_uom, wind_kt FROM iwxxm_v_jetstream_symbols WHERE wind_kt >= 110 AND level_m BETWEEN 10000 AND 16000" docs/examples/WAFS-Example.gpkg
```

The `-sql` example reads the typed view `iwxxm_v_jetstream_symbols`: the levels of this document are in metres, so it filters on `level_m` (a `level_fl` column exists too, but it is `NULL` unless the reported unit is `FL`), and `wind_kt` is the wind speed converted exactly from the reported unit. It selects the two jet stream symbols that have 120 kt at 15240 m.

In QGIS: Layer, Add Layer, Add Vector Layer, choose the `.gpkg` or `.geojson` file and pick the layers.

With podman and the pinned GDAL image, read-only and offline:

```bash
podman run --rm --network none -v "$PWD/docs/examples:/d:ro" \
  'ghcr.io/osgeo/gdal:ubuntu-small-3.13.3@sha256:44fee7d4f9be0966851d7b14a0a387216897d8347f9e0ebc4e812f7217bc39d6' \
  ogrinfo -ro -al -so /d/WAFS-Example.gpkg
```

## Things to know

- The GeoPackage views read the `properties` column with SQLite's JSON functions, so a reader whose SQLite has none cannot read the views and may refuse the whole file (not tested). `GeoPackageContent.SchemaExtension` alone writes the same data without views.
- The output is deterministic for one version of the library: running the generator twice from the same sources gives identical files. It is not guaranteed to be byte-identical across versions of the library, nor across versions of SQLite (the file header records the version of the SQLite library that wrote it), so compare content, not bytes, when you regenerate with another version.
- The outputs of the 14 MB Met Office SIGWX bulletin ([external/metoffice](../../tests/Iwxxm.Net.Tests/Samples/external/metoffice/README.md)) are not included because of their size. Run the demo on it with the same options to produce them (see the [demo README](../../samples/Iwxxm.Net.Demo/README.md)).
- These files are not part of any NuGet package.

## What was checked

For the files in this directory (re-checked after the SIGWX vertical bounds were added, with the same tools):

- `tools/generate-examples.sh` run twice into different directories gives files with identical SHA-256 sums.
- `ogrinfo -ro -al -so` (GDAL 3.13.3) opens every `.gpkg` and exits with status 0; the layer counts it reports are 16 (`WAFS-Example`), 5 (`metar-A3-1`), 7 (`sigmet-A6-2-TC`), 11 (`sigwx-swh-2025-2`) and 5 (`taf-A5-1`).
- GDAL's `validate_gpkg.py --extra --warning-as-error` exits with status 0 on every `.gpkg`.
- Every `.geojson` parses as JSON and is a `FeatureCollection` with the feature count in the table.

Not checked here: QGIS, ArcGIS or any other reader on these particular files.
