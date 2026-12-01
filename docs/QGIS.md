# Working with the GeoPackage in QGIS and GDAL

Recipes for the typed views (`iwxxm_v_*`) of a GeoPackage written by `Iwxxm.Net.Export.GeoPackage` (see [section 8B of the guide](GUIDE.md#8b-geopackage-export) and the [reference](REFERENCE.md#typed-views-iwxxm_v_)). Small example files to try them on are in [examples](examples/README.md).

Every command and expression below was run against the files named here: GDAL 3.13.3 for `ogrinfo`/`ogr2ogr`, and QGIS 4.5.0 through its Python API in a headless container (no QGIS desktop application was used). The counts are the ones those runs printed.

## Show one chart of a multi-chart bulletin

The Met Office SIGWX sample ([external/metoffice](../tests/Iwxxm.Net.Tests/Samples/external/metoffice/README.md), 14 MB) holds 15 charts, valid from 2099-01-01 06:00Z to 2099-01-03 00:00Z every 3 hours, and every layer stacks all of them: 574 jet stream axes, 1850 jet stream symbols and 1903 icing areas. Drawn together they overprint. Each feature carries the validity of its chart in `valid_from_utc`, so a filter on it shows one chart (35 axes, 109 symbols and 128 icing areas at 12:00Z).

The file is not in `docs/examples` (it is 7.8 MB). Write it with the demo, as the [examples README](examples/README.md) does for the small ones:

```bash
dotnet run --project samples/Iwxxm.Net.Demo -c Release -- \
  tests/Iwxxm.Net.Tests/Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml --geopackage metoffice.gpkg
```

### The text literal must match how the time is stored

`valid_from_utc` is stored as text with millisecond precision and a trailing `Z`: `2099-01-01T12:00:00.000Z`. SQLite compares it as text, so only a literal that matches that text, or a range written for it, selects rows. **A literal in another spelling returns no rows and no error.** On the 574 axes:

| Filter on `valid_from_utc` | Axes selected |
| :--- | ---: |
| `= '2099-01-01T12:00:00.000Z'` | 35 |
| `= '2099-01-01T12:00:00Z'` (no milliseconds) | **0** |
| `= '2099-01-01 12:00:00'` (space, no `Z`) | **0** |
| `>= '2099-01-01T12:00:00Z' AND < '2099-01-01T12:00:01Z'` (range, bounds with `Z`) | **0** |
| `>= '2099-01-01T12:00:00' AND < '2099-01-01T12:00:01'` (range, bounds without `Z`) | 35 |
| `>= '2099-01-01T12' AND < '2099-01-01T13'` (the whole hour) | 35 |

The range with bounds **without** `Z` works because the stored text is longer than the bound and sorts after it (`...:00.000Z` is greater than `...:00` and less than `...:01`); a bound ending in `Z` sorts after the stored `.`, so the lower bound excludes the row. Prefer the range form without `Z` (or the exact text with `.000Z`); it does not depend on the milliseconds.

### GDAL

```bash
# the attribute filter of ogrinfo / ogr2ogr (35 features)
ogrinfo -ro -so -where "valid_from_utc >= '2099-01-01T12:00:00' AND valid_from_utc < '2099-01-01T12:00:01'" \
  metoffice.gpkg iwxxm_v_jetstream_axes

# SQL: the 12:00Z symbols with at least 100 kt at FL300 to FL400 (71)
ogrinfo -ro -q -sql "SELECT count(*) AS n FROM iwxxm_v_jetstream_symbols
  WHERE valid_from_utc >= '2099-01-01T12:00:00' AND valid_from_utc < '2099-01-01T12:00:01'
  AND wind_kt >= 100 AND level_fl BETWEEN 300 AND 400" metoffice.gpkg

# one chart as GeoJSON (35 features)
ogr2ogr -f GeoJSON axes_12z.geojson metoffice.gpkg iwxxm_v_jetstream_axes \
  -where "valid_from_utc >= '2099-01-01T12:00:00' AND valid_from_utc < '2099-01-01T12:00:01'"

# the charts and how many axes each one has (36, 36, 35, ... : the first three)
ogrinfo -ro -q -sql "SELECT valid_from_utc, count(*) AS n FROM iwxxm_v_jetstream_axes GROUP BY 1 ORDER BY 1" metoffice.gpkg
```

`datetime(valid_from_utc) = datetime('2099-01-01T12:00:00Z')` also selects the 35 axes in SQL.

### QGIS

`valid_from_utc` is a date-time field in QGIS. Two places take a filter, and they read the literal differently:

- **Layer Properties, Source, Query Builder** (the provider filter, which is SQL on the stored text): the same text as above. Through the API (`setSubsetString`), the exact text with `.000Z`, the range without `Z` and the hour range each kept 35 axes; the text without milliseconds, the text with a space and the range with `Z` bounds kept none.
- **Select by Expression, a rule in a style, or a layer filter expression** (QGIS evaluates it on the date-time value): compare with `to_datetime('2099-01-01T12:00:00Z')`, **with the `Z`**: 35 axes. `to_datetime('2099-01-01T12:00:00')` and `make_datetime(2099,1,1,12,0,0)` build a local-time value that did **not** equal the stored UTC value and selected 0 axes, even in a process whose time zone was UTC. `epoch("valid_from_utc") = epoch(make_datetime(2099,1,1,12,0,0))` and a range with `to_datetime('...Z')` bounds both selected 35.

```
"valid_from_utc" = to_datetime('2099-01-01T12:00:00Z') AND "wind_kt" >= 100 AND "level_fl" BETWEEN 300 AND 400
```

This expression selected 71 of the 1850 symbols.

### Temporal controller

In the headless runs a layer's temporal properties accepted the mode "single field with date/time" (`Qgis.VectorTemporalMode.FeatureDateTimeInstantFromField`) with `valid_from_utc` as the start field, and the layer reported itself visible in a range that contained 12:00Z. **Not verified:** the temporal controller panel, animation and the map canvas, which need the desktop application. The filter expression that QGIS builds from these properties for this field uses `make_datetime(...)`; evaluated headless against the stored values it selected 0 axes, for the local-time reason above, so do not rely on the temporal controller for the charts until you have checked it in your QGIS; the expressions above are the ones that were run.

## Levels: `level_fl` or `level_m`

A level is in the file as the report gave it: `level`, `level_uom`, `level_reference`. The normalised columns exist only where the conversion is exact:

- `level_fl` is the level as a flight level **only when the reported unit is `FL`**; it is `NULL` for any other unit. A height in metres or feet is never turned into a flight level.
- `level_m` is the level in metres, for a length unit (`M`, `FT`, `km`); it is `NULL` for `FL`.

So the two samples need different filters:

| Sample | Reported unit | `level_fl` set | `level_m` set | Filter |
| :--- | :--- | ---: | ---: | :--- |
| Met Office (1850 symbols) | `FL` | 1850 | 0 | `level_fl BETWEEN 300 AND 400` |
| `WAFS-Example` (5 symbols) | `M` | 0 | 5 | `level_m BETWEEN 10000 AND 16000` |

```bash
ogrinfo -ro -q -sql "SELECT count(*) AS n FROM iwxxm_v_jetstream_symbols WHERE level_m BETWEEN 10000 AND 16000 AND wind_kt >= 100" docs/examples/WAFS-Example.gpkg
```

selects 4 of the 5 symbols of `WAFS-Example`, and `level_fl BETWEEN 300 AND 400` selects none of them: the filter finds nothing in a file that reports metres, without an error. If you do not know the unit of a file, read `level_uom` first (`SELECT level_uom, count(*) FROM iwxxm_v_jetstream_symbols GROUP BY 1`), or filter on both: `(level_fl BETWEEN 300 AND 400 OR level_m BETWEEN 9144 AND 12192)` (2 symbols of `WAFS-Example`, 1514 of the Met Office file). The same applies to `base_fl`, `top_fl`, `lower_limit_fl` and every other `_fl`/`_m` pair.

## Styles

Ready-made QML styles for the main views (jet stream axes and symbols with a `kt FLxxx` label, clouds, turbulence, icing, tropopause contours, volcanoes) are in [assets/qgis](assets/qgis/README.md), with the script that applies them to a file in a QGIS container and renders a chart (`tools/check-qgis-styles.sh`). They were checked headless with QGIS 4.5.0, not in the desktop application.

## Things to know

- **The views repeat the features of the base tables.** A GeoPackage with views lists each feature twice (the Met Office file has 14 layers: three base tables, eight views and three non-spatial tables). Add the view layers you need, not the base tables, when you work with typed columns.
- **`ogr2ogr` of the whole file turns the views into tables.** `ogr2ogr -f GPKG copy.gpkg metoffice.gpkg` made a 16,871,424-byte file from the 7,794,688-byte original, and in the copy `iwxxm_v_jetstream_axes` is a table. Copy the layers you need by name (the three base tables and the three non-spatial tables came to 7,913,472 bytes), or copy the file as a file.
- **The views are read-only in practice.** A SQLite view without triggers cannot take an edit, but QGIS reported the capabilities `AddFeatures`, `ChangeAttributeValues`, `DeleteFeatures` and `ChangeGeometries` for a view layer (even from a read-only mount); editing a view was not tried. Edit the base tables if you must, and note that the views then follow them.
- **Polar polygons.** 113 of the 301 tropopause contour polygons of the Met Office file reach 90 or -90 degrees, because they are closed over the pole in longitude/latitude. They are valid in EPSG:4326, the CRS of the file. How they draw in a polar projection was **not tested**.
- **Two time columns are text, the others are date-times.** `issue_time_utc`, `valid_from_utc` and `valid_until_utc` are columns of the base tables and GDAL and QGIS read them as date-times. `observation_time_utc` and `phenomenon_time_utc` are computed by the views from the JSON; a view column made by an expression cannot be declared `DATETIME` in SQLite, so GDAL and QGIS read them as strings (in the same `yyyy-MM-ddTHH:mm:ss.fffZ` form, so they sort and compare as text, and `to_datetime()` reads them in QGIS).
- **Jet stream axes are the control points of the source spline.** The source describes each axis as a cubic spline through control points; the library writes the control points as a polyline, and does not use the tangents or densify the curve, so facets show when you zoom in (the median segment of the 574 axes is 2.56 degrees, the longest 24.79 degrees; 5570 segments).
- **The files were written with the schema extension.** QGIS shows the aliases and comments of the fields; without it the field names are the column names.
