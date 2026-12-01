# QGIS styles for the typed views

One QML style for each key view of a GeoPackage written by `Iwxxm.Net.Export.GeoPackage` (the views are described in the [guide](../../GUIDE.md#typed-views-columns-instead-of-json) and the [reference](../../REFERENCE.md#typed-views-iwxxm_v_); recipes are in [QGIS.md](../../QGIS.md)). The file name is the name of the view the style is for. A style holds symbology and labels only: no data source, no filter.

| Style | View | What it does |
| :--- | :--- | :--- |
| `iwxxm_v_jetstream_axes.qml` | jet stream axes (lines) | Rule-based by `max_wind_kt`: 150 kt or more (dark red, 0.9 mm), 120 to under 150 (red), 100 to under 120 (orange), under 100 (yellow), and grey for an axis whose speed is not in kt or not reported. |
| `iwxxm_v_jetstream_symbols.qml` | jet stream symbols (points) | A black dot labelled `<wind_kt> kt FL<level_fl>` (for example `125 kt FL360`); when `level_fl` is NULL (the level is not in FL) the label is `<wind_kt> kt <level_m> m`, and without a level just `<wind_kt> kt`. |
| `iwxxm_v_clouds.qml` | cloud areas (polygons) | Rule-based on `type_code`: Cumulonimbus in a darker grey-blue, any other cloud type in light grey, both semi-transparent. |
| `iwxxm_v_turbulence.qml` | turbulence areas | Rule-based on `degree`: severe (red), moderate (orange), any other degree (yellow), semi-transparent. |
| `iwxxm_v_icing.qml` | airframe icing areas | Rule-based on `degree`: severe (dark blue), moderate (blue), any other degree (pale blue), semi-transparent. |
| `iwxxm_v_tropopause_contours.qml` | tropopause height contours | No fill, a teal outline, labelled `FL<level_fl>` (or `<level_m> m` when the level is not in FL). |
| `iwxxm_v_volcanoes.qml` | volcano positions | A red triangle labelled with `name`. |

The styles use the typed columns (`wind_kt`, `level_fl`, `level_m`, `degree`, `type_code`, `name`), so they need the views, not the base tables. They do not select a chart: a bulletin with several charts, such as the Met Office SIGWX sample, draws all of them on top of each other until you filter on `valid_from_utc` (see [QGIS.md](../../QGIS.md#show-one-chart-of-a-multi-chart-bulletin)).

## Load them

In the desktop application the **Style** menu of the layer properties has **Load Style...** (not tried here: only the Python route below was run). In Python, for every view of a file, matching the layer name to the file name:

```python
import glob, os
from qgis.core import QgsVectorLayer

gpkg = "metoffice.gpkg"
for qml in glob.glob("docs/assets/qgis/*.qml"):
    name = os.path.splitext(os.path.basename(qml))[0]      # for example iwxxm_v_clouds
    layer = QgsVectorLayer(f"{gpkg}|layername={name}", name, "ogr")
    if layer.isValid():                                     # a document has only the views of its feature types
        message, ok = layer.loadNamedStyle(qml)
```

## Checked how

`tools/check-qgis-styles.sh <file.gpkg>` applies every style to its layer in a QGIS container (podman, no network), fails when a style does not load, when an expression does not parse, refers to a field the layer does not have or fails on a feature, or when a layer draws nothing, and renders one chart of the file to a PNG in a scratch directory (not in the repository). It does not pull the image: without the image locally it says so and stops.

What was run: the seven styles on the Met Office SIGWX sample (`docs/QGIS.md` says how to write it) with the QGIS 4.5.0 image, headless; all seven loaded and applied without error, and the chart of 2099-01-01 12:00Z drew 388 features. The styles were made with that version, from its Python API (`saveNamedStyle`). **Not checked:** the QGIS desktop application (how the styles look on screen, the legend, the layer panel), any other version of QGIS (no minimum version is claimed: a QML written by a newer QGIS may not load in an older one), and the styles on the small files of `docs/examples`, which have only some of the views.
