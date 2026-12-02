"""Applies the QGIS styles of docs/assets/qgis to the layers of a GeoPackage and renders one chart.

Runs inside the QGIS container started by check-qgis-styles.sh (python3, headless: QT_QPA_PLATFORM=offscreen).
Usage: check-qgis-styles.py <file.gpkg> <styles-directory> <output-directory>

For every <view>.qml in the styles directory whose view is a layer of the file:

1. the layer loads (it is valid) and has the geometry type the style is for (point, line or polygon);
2. the style loads (loadNamedStyle succeeds) and gives the layer a renderer of the expected kind, and, when the QML has labels, labels;
3. every expression of the style (the filter of each rule, the label expression) parses, only refers to fields the layer has, and
   evaluates without an error on every feature of the layer (a value of NULL is allowed: a label may be empty);
4. the layer, drawn alone, is not blank.

A view that is not in the file is listed and skipped (a document has only the views of its feature types); the run fails when no layer
was checked. Then the layers that were checked are drawn together for ONE chart (the earliest valid_from_utc of the file, or the text of
CHART_START: the provider filter `valid_from_utc >= START AND valid_from_utc < START + 1 s`, written without a Z so that it matches the
stored text) to <output-directory>/chart.png; the image must not be blank. Exit status 0 only when every check passes. The PNG is a
scratch result, not part of the repository.
"""
import glob
import os
import sys

os.environ.setdefault("QT_QPA_PLATFORM", "offscreen")

from qgis.core import (  # noqa: E402
    Qgis, QgsApplication, QgsCoordinateReferenceSystem, QgsExpression, QgsExpressionContext, QgsExpressionContextUtils,
    QgsFeatureRequest, QgsMapRendererParallelJob, QgsMapSettings, QgsRectangle, QgsVectorLayer,
)
from qgis.PyQt.QtCore import QDateTime, QSize, Qt  # noqa: E402
from qgis.PyQt.QtGui import QColor  # noqa: E402

# Draw order of the chart, bottom to top.
CHART_ORDER = [
    "iwxxm_v_clouds", "iwxxm_v_icing", "iwxxm_v_turbulence", "iwxxm_v_tropopause_contours",
    "iwxxm_v_jetstream_axes", "iwxxm_v_jetstream_symbols", "iwxxm_v_volcanoes",
]
# The renderer each style must give its layer.
RENDERER_TYPES = {
    "iwxxm_v_jetstream_axes": "RuleRenderer", "iwxxm_v_clouds": "RuleRenderer", "iwxxm_v_turbulence": "RuleRenderer",
    "iwxxm_v_icing": "RuleRenderer", "iwxxm_v_jetstream_symbols": "singleSymbol", "iwxxm_v_tropopause_contours": "singleSymbol",
    "iwxxm_v_volcanoes": "singleSymbol",
}
# The geometry type each style is for: a point style applied to a polygon layer would draw nothing useful, and QGIS does not refuse it.
GEOMETRY_TYPES = {
    "iwxxm_v_jetstream_axes": Qgis.GeometryType.Line, "iwxxm_v_clouds": Qgis.GeometryType.Polygon,
    "iwxxm_v_turbulence": Qgis.GeometryType.Polygon, "iwxxm_v_icing": Qgis.GeometryType.Polygon,
    "iwxxm_v_tropopause_contours": Qgis.GeometryType.Polygon, "iwxxm_v_jetstream_symbols": Qgis.GeometryType.Point,
    "iwxxm_v_volcanoes": Qgis.GeometryType.Point,
}
LABELLED = {"iwxxm_v_jetstream_symbols", "iwxxm_v_tropopause_contours", "iwxxm_v_volcanoes"}
IMAGE_SIZE = QSize(1600, 880)


def open_layer(path, name):
    layer = QgsVectorLayer("%s|layername=%s" % (path, name), name, "ogr")
    return layer if layer.isValid() else None


def expression_problems(label, text, layer):
    """Parse the expression, check its fields, evaluate it on every feature (a NULL result is fine)."""
    problems = []
    expression = QgsExpression(text)
    if expression.hasParserError():
        return ["%s: parser error: %s" % (label, expression.parserErrorString())]
    fields = set(layer.fields().names())
    missing = sorted(c for c in expression.referencedColumns() if c not in fields and c != QgsFeatureRequest.ALL_ATTRIBUTES)
    if missing:
        problems.append("%s: refers to fields the layer does not have: %s" % (label, ", ".join(missing)))
    context = QgsExpressionContext()
    context.appendScopes(QgsExpressionContextUtils.globalProjectLayerScopes(layer))
    expression.prepare(context)
    for feature in layer.getFeatures():
        context.setFeature(feature)
        expression.evaluate(context)
        if expression.hasEvalError():
            problems.append("%s: evaluation error on feature %d: %s" % (label, feature.id(), expression.evalErrorString()))
            break
    return problems


def renderer_rules(renderer):
    """The rules that have a filter of their own (the ELSE rule has none to check)."""
    return [rule for rule in renderer.rootRule().descendants() if rule.filterExpression() and not rule.isElse()]


def style_problems(layer, name, qml):
    problems = []
    if layer.geometryType() != GEOMETRY_TYPES[name]:
        return ["the layer has the geometry type %s, the style is for %s" % (layer.geometryType().name, GEOMETRY_TYPES[name].name)]
    message, ok = layer.loadNamedStyle(qml)
    if not ok:
        return ["loadNamedStyle failed: %s" % message]
    renderer = layer.renderer()
    if renderer is None:
        return ["the style gave the layer no renderer"]
    if renderer.type() != RENDERER_TYPES[name]:
        problems.append("renderer is %s, expected %s" % (renderer.type(), RENDERER_TYPES[name]))
    if renderer.type() == "RuleRenderer":
        rules = renderer_rules(renderer)
        if not rules:
            problems.append("the rule-based renderer has no rule with a filter")
        for rule in rules:
            problems += expression_problems("rule '%s'" % rule.label(), rule.filterExpression(), layer)
    if (name in LABELLED) != bool(layer.labelsEnabled()):
        problems.append("labels are %s, expected %s" % ("on" if layer.labelsEnabled() else "off", "on" if name in LABELLED else "off"))
    if layer.labelsEnabled():
        settings = layer.labeling().settings()
        if not settings.isExpression:
            problems.append("the label is not an expression")
        problems += expression_problems("label", settings.fieldName, layer)
    return problems


def render(layers, extent, size=IMAGE_SIZE):
    settings = QgsMapSettings()
    settings.setLayers(layers)
    settings.setDestinationCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
    settings.setExtent(extent)
    settings.setOutputSize(size)
    settings.setBackgroundColor(QColor("white"))
    job = QgsMapRendererParallelJob(settings)
    job.start()
    job.waitForFinished()
    return job.renderedImage()


def painted_pixels(image):
    white = QColor("white").rgb()
    return sum(1 for y in range(0, image.height(), 2) for x in range(0, image.width(), 2) if image.pixel(x, y) != white)


def main(path, styles, output):
    app = QgsApplication([], False)
    QgsApplication.initQgis()
    print("QGIS %s" % Qgis.version())
    failures = 0
    checked = []
    for qml in sorted(glob.glob(os.path.join(styles, "*.qml"))):
        name = os.path.splitext(os.path.basename(qml))[0]
        if name not in RENDERER_TYPES:
            print("FAIL %s: no check is defined for this style" % name)
            failures += 1
            continue
        layer = open_layer(path, name)
        if layer is None:
            print("skip %s (not a layer of this file)" % name)
            continue
        problems = style_problems(layer, name, qml)
        if not problems:
            extent = layer.extent()
            if extent.isNull() or layer.featureCount() == 0:
                problems.append("the layer has no features to draw")
            elif painted_pixels(render([layer], extent.scaled(1.05) if extent.width() > 0 else QgsRectangle(-180, -90, 180, 90), QSize(800, 440))) == 0:
                problems.append("the layer drawn with the style is blank")
        print("%-4s %s (%d features)" % ("FAIL" if problems else "ok", name, layer.featureCount()))
        for problem in problems:
            print("       " + problem)
        failures += 1 if problems else 0
        if not problems:
            checked.append(name)
    if not checked:
        print("FAIL no style was applied: none of the views of the styles directory is in the file")
        failures += 1
    else:
        failures += chart(path, styles, output, checked)
    print("%d styles applied, %d problems" % (len(checked), failures))
    QgsApplication.exitQgis()
    return 1 if failures else 0


def chart(path, styles, output, names):
    """Draws the checked layers for one chart; returns the number of problems."""
    ordered = [n for n in CHART_ORDER if n in names]
    layers = []
    start = os.environ.get("CHART_START")
    earliest = None
    for name in reversed(ordered):  # QGIS draws the first layer of the list on top
        layer = open_layer(path, name)
        layer.loadNamedStyle(os.path.join(styles, name + ".qml"))
        column = layer.fields().indexOf("valid_from_utc")
        value = layer.minimumValue(column) if column >= 0 else None
        # The earliest valid_from_utc of all the layers that have one.
        if isinstance(value, QDateTime) and value.isValid() and (earliest is None or value < earliest):
            earliest = value
        layers.append(layer)
    if start is None and earliest is not None:
        start = earliest.toString("yyyy-MM-ddTHH:mm:ss")
    if not start:
        print("FAIL chart: no valid_from_utc to choose a chart")
        return 1
    end = one_second_later(start)
    total = 0
    for layer in layers:
        layer.setSubsetString("valid_from_utc >= '%s' AND valid_from_utc < '%s'" % (start, end))
        total += sum(1 for _ in layer.getFeatures())
    image = render(layers, QgsRectangle(-180, -90, 180, 90))
    target = os.path.join(output, "chart.png")
    image.save(target)
    pixels = painted_pixels(image)
    print("chart %s: %d features drawn, %d painted pixels (sampled), written to %s" % (start, total, pixels, target))
    if total == 0 or pixels == 0:
        print("FAIL chart: nothing was drawn")
        return 1
    return 0


def one_second_later(start):
    """start plus one second, as text (start is yyyy-MM-ddTHH:mm:ss)."""
    moment = QDateTime.fromString(start, Qt.DateFormat.ISODate).addSecs(1)
    return moment.toString("yyyy-MM-ddTHH:mm:ss")


if __name__ == "__main__":
    sys.exit(main(sys.argv[1], sys.argv[2], sys.argv[3]))
