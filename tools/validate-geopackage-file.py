"""Reads the GeoPackage files the writer produced with GDAL and with its OGC validator.

Runs inside the GDAL container started by validate-geopackage-file.sh (python3 -I). Input: a directory with the .gpkg files,
expected.tsv (file, table, row count, extent) and views.tsv (file, view, base table, geometry type, feature types, row count,
extent, typed columns as name:kind:key), written by the GeoPackageFilesExport test. The file name says what the file was written
with: *.plain.gpkg has neither the gpkg_schema extension nor views (GeoPackageContent.None), *.schema.gpkg has the extension and
no views, *.views.gpkg has the views and no extension, every other file has both. For every file:

1. SQLite's own checks: integrity_check, foreign_key_check, application_id "GPKG" and the user_version of the file
   (10400, or 10300 for a file named *.v13.gpkg); for a file with the gpkg_schema extension: exactly the two gpkg_schema rows
   in gpkg_extensions (gpkg_data_columns and gpkg_data_column_constraints, read-write), both tables present, an empty constraints
   table, and one gpkg_data_columns row for every column of every data table and every view; for a file without it: none of the
   three tables; for a file with views: exactly the views of views.tsv, each registered in gpkg_contents (features, WGS 84, the extent
   of its own rows) and in gpkg_geometry_columns (the geometry type of its base table), its first column an INTEGER with unique values,
   and its rows the rows of the base table for its feature types; for a file without views: no view and no row for one;
2. `ogrinfo -al -so`: it opens the file with the GPKG driver and lists exactly the expected layers (tables and views) with their
   feature counts;
3. the GDAL Python bindings: the same layers, the feature count GDAL reports and the number of features it iterates, the
   layer extent (exactly the plain min/max of the written coordinates), the geometry type of each layer, a geometry on every
   feature of a geometry layer, a JSON object in the `properties` field, a date-time type for `issue_time_utc`, `valid_from_utc` and `valid_until_utc`, and
   a validity column that is set exactly when the `properties` JSON of the row has the matching key; for a file with the
   gpkg_schema extension also the JSON subtype of the `properties` field and, on every GDAL field, a non-empty alias (name) and
   a non-empty comment (description); the exact alias is compared only for the three time columns (issue_time_utc,
   valid_from_utc, valid_until_utc). `fid` and the geometry column are not GDAL fields: their rows in gpkg_data_columns are
   checked only through the SQLite checks above. For a view also: the FID column is fid, the fields are the fixed columns, the typed
   columns of views.tsv and properties, in that order, each with the OGR type of its kind (real, integer, string, date-time), the FIDs are
   those of the base table, and every typed value is the one read again from the properties JSON of the row (a value as reported, or
   a speed in knots, a flight level only from FL, metres from a length unit: computed here a third time);
4. the views, through SQL on a view (`ogrinfo -sql` and an attribute filter of the bindings) on the jet stream symbol view: a filter on
   wind_kt and level_fl selects the same number of features as the json_extract expression on the base table (for a file whose symbols
   are all in [kn_i] and FL; the numbers are printed);
5. GDAL's own conformance validator, validate_gpkg.py, with --extra --warning-as-error.

Exit status 0 only when every check of every file passes, there is at least one file with the schema extension and views, and the
files that the export test writes with other content (REQUIRED_PLAIN_FILES, REQUIRED_SCHEMA_ONLY_FILES, REQUIRED_VIEWS_ONLY_FILES) are
listed in expected.tsv and present: a run that lost them would otherwise check the extension and the views on every file and never
the files without them. Nothing here is part of the unit tests or a dependency of the projects.
"""
import collections
import datetime
import json
import os
import re
import sqlite3
import subprocess
import sys

from osgeo import ogr

ogr.UseExceptions()

VALIDATOR = "/usr/lib/python3/dist-packages/osgeo_utils/samples/validate_gpkg.py"
VIEW_PREFIX = "iwxxm_v_"
# The tables whose rows have the issue_time_utc, valid_from_utc and valid_until_utc columns (all but the metadata table).
TABLES_WITH_ISSUE_TIME = {"iwxxm_points", "iwxxm_lines", "iwxxm_polygons", "iwxxm_attributes", "iwxxm_reports"}
# The tables whose rows have a JSON `properties` column.
TABLES_WITH_PROPERTIES = {"iwxxm_points", "iwxxm_lines", "iwxxm_polygons", "iwxxm_attributes"}
# The columns of iwxxm_reports, in table order (the fid is not a field).
REPORTS_FIELDS = [
    "report_id", "report_type", "report_status", "permissible_usage", "permissible_usage_reason",
    "permissible_usage_supplementary", "issue_time_utc", "valid_from_utc", "valid_until_utc", "bulletin_identifier",
]
# The time columns and, for the feature tables, the key of the properties JSON each one repeats.
TIME_COLUMNS = ["issue_time_utc", "valid_from_utc", "valid_until_utc"]
VALIDITY_KEYS = {"valid_from_utc": "validFromUtc", "valid_until_utc": "validUntilUtc"}
# The aliases GDAL must report (gpkg_data_columns.name) for the time columns of every table that has them.
EXPECTED_ALIASES = {"issue_time_utc": "Issue time", "valid_from_utc": "Valid from", "valid_until_utc": "Valid until"}
# The files the export test writes without the schema extension and without views (GeoPackageContent.None), with the extension
# only, and with the views only (GeoPackageFilesExport); a run without them fails.
REQUIRED_PLAIN_FILES = ("metar-NIL-collect.plain.gpkg", "sigmet-A6-2-TC.plain.gpkg", "sigwx-swh-2025-2.plain.gpkg")
REQUIRED_SCHEMA_ONLY_FILES = ("sigwx-swh-2025-2.schema.gpkg",)
REQUIRED_VIEWS_ONLY_FILES = ("sigmet-A6-2-TC.views.gpkg",)
# The file the audit counts were measured on, and the view they were measured in: a run without it fails.
CROSS_CHECK_FILE = "example-iwxxm-2025-2-sigwx-non-operational.gpkg"
CROSS_CHECK_VIEW = VIEW_PREFIX + "jetstream_symbols"
# The filters of the cross check: wind in knots at least (the first two), flight levels from 300 to 400.
CROSS_CHECK_WIND_KT = (100, 150)
SCHEMA_TABLES = {"gpkg_extensions", "gpkg_data_columns", "gpkg_data_column_constraints"}
GEOMETRY_TYPES = {
    "iwxxm_points": ogr.wkbPoint,
    "iwxxm_lines": ogr.wkbMultiLineString,
    "iwxxm_polygons": ogr.wkbMultiPolygon,
}
GEOMETRY_TYPE_NAMES = {
    "POINT": ogr.wkbPoint,
    "MULTILINESTRING": ogr.wkbMultiLineString,
    "MULTIPOLYGON": ogr.wkbMultiPolygon,
}
# The fixed columns of a view after fid and geom, with the OGR type of each; the typed columns follow, then properties.
VIEW_FIXED_FIELDS = [
    ("feature_id", ogr.OFTString), ("feature_type", ogr.OFTString), ("report_id", ogr.OFTString), ("report_type", ogr.OFTString),
    ("bulletin_identifier", ogr.OFTString), ("issue_time_utc", ogr.OFTDateTime), ("valid_from_utc", ogr.OFTDateTime),
    ("valid_until_utc", ogr.OFTDateTime),
]
# The OGR types of a typed column by its kind (the INTEGER of a view is an Integer64 in GDAL).
KIND_TYPES = {
    "text": (ogr.OFTString,), "json": (ogr.OFTString,), "instant": (ogr.OFTString,),
    "real": (ogr.OFTReal,), "kt": (ogr.OFTReal,), "fl": (ogr.OFTReal,), "m": (ogr.OFTReal,),
    "integer": (ogr.OFTInteger, ogr.OFTInteger64), "flag": (ogr.OFTInteger, ogr.OFTInteger64),
}


def read_expected(path):
    if not os.path.isfile(path):
        sys.exit("expected file not found: %s (the export step of validate-geopackage-file.sh writes it)" % path)
    files = collections.OrderedDict()
    with open(path, encoding="utf-8") as handle:
        for line in handle:
            name, table, count, extent = line.rstrip("\n").split("\t")
            extent = None if extent == "-" else tuple(float(v) for v in extent.split(" "))
            files.setdefault(name, collections.OrderedDict())[table] = (int(count), extent)
    if not files:
        sys.exit("no files in %s: nothing was validated" % path)
    return files


def read_views(path):
    """file -> view -> dict(base, geometry, types, count, extent, columns=[(name, kind, key)]), from views.tsv."""
    if not os.path.isfile(path):
        sys.exit("expected file not found: %s (the export step of validate-geopackage-file.sh writes it)" % path)
    views = collections.OrderedDict()
    with open(path, encoding="utf-8") as handle:
        for line in handle:
            name, view, base, geometry, types, count, extent, columns = line.rstrip("\n").split("\t")
            parsed = []
            for column in columns.split(";") if columns else []:
                column_name, kind, key = column.split(":")
                parsed.append((column_name, kind, None if key == "-" else key))
            views.setdefault(name, collections.OrderedDict())[view] = {
                "base": base, "geometry": geometry, "types": types.split(","), "count": int(count),
                "extent": tuple(float(v) for v in extent.split(" ")), "columns": parsed,
            }
    return views


def has_schema(name):
    """A file written with the gpkg_schema extension: every file except *.plain.gpkg and *.views.gpkg."""
    return not (name.endswith(".plain.gpkg") or name.endswith(".views.gpkg"))


def has_views(name):
    """A file written with the typed views: every file except *.plain.gpkg and *.schema.gpkg."""
    return not (name.endswith(".plain.gpkg") or name.endswith(".schema.gpkg"))


def objects_of(db, kind):
    return {row[0] for row in db.execute("SELECT name FROM sqlite_master WHERE type = ?", (kind,))}


def base_filter(view):
    """The SQL that selects the rows of the base table that a view holds."""
    return "FROM \"%s\" WHERE feature_type IN (%s)" % (view["base"], ", ".join("'%s'" % t for t in view["types"]))


def schema_problems(db, name):
    """The gpkg_schema tables and rows, from SQLite's side (GDAL reads them in bindings_problems)."""
    tables = objects_of(db, "table")
    if not has_schema(name):
        return ["%s exists in a file written without the schema extension" % table for table in sorted(SCHEMA_TABLES & tables)]
    problems = ["%s is missing" % table for table in sorted(SCHEMA_TABLES - tables)]
    if problems:
        return problems
    registered = db.execute(
        "SELECT table_name, column_name, extension_name, scope FROM gpkg_extensions ORDER BY table_name").fetchall()
    expected = [
        ("gpkg_data_column_constraints", None, "gpkg_schema", "read-write"),
        ("gpkg_data_columns", None, "gpkg_schema", "read-write"),
    ]
    if registered != expected:
        problems.append("gpkg_extensions rows %r, expected %r" % (registered, expected))
    if db.execute("SELECT count(*) FROM gpkg_data_column_constraints").fetchone()[0] != 0:
        problems.append("gpkg_data_column_constraints is not empty")
    for table in sorted(t for t in tables | objects_of(db, "view") if t.startswith("iwxxm_")):
        columns = [row[0] for row in db.execute("SELECT name FROM pragma_table_info(?) ORDER BY cid", (table,))]
        described = [row[0] for row in db.execute(
            "SELECT column_name FROM gpkg_data_columns WHERE table_name = ? ORDER BY rowid", (table,))]
        if described != columns:
            problems.append("%s: gpkg_data_columns describes %r, the table has %r" % (table, described, columns))
    stray = db.execute(
        "SELECT count(*) FROM gpkg_data_columns WHERE table_name NOT IN (SELECT table_name FROM gpkg_contents)").fetchone()[0]
    if stray:
        problems.append("gpkg_data_columns has %d rows for a table that is not in gpkg_contents" % stray)
    return problems


def view_registration_problems(db, name, views):
    """The views of the file in SQLite: present exactly when the file has views, registered like their tables, rows of their base table."""
    present = objects_of(db, "view")
    registered = {row[0] for row in db.execute("SELECT table_name FROM gpkg_contents WHERE table_name LIKE 'iwxxm\\_v\\_%' ESCAPE '\\'")}
    if not has_views(name):
        return ["%s is a view in a file written without views" % v for v in sorted(present)] + \
               ["%s is registered in a file written without views" % v for v in sorted(registered)]
    problems = []
    if present != set(views) or registered != set(views):
        problems.append("views %r, registered %r, expected %r" % (sorted(present), sorted(registered), sorted(views)))
    for view_name, view in views.items():
        if view_name not in present:
            continue
        row = db.execute(
            "SELECT data_type, identifier, srs_id, min_x, max_x, min_y, max_y FROM gpkg_contents WHERE table_name = ?", (view_name,)).fetchone()
        if row is None or row[:3] != ("features", view_name, 4326) or tuple(row[3:]) != view["extent"]:
            problems.append("%s: gpkg_contents row %r, expected features/%s/4326 with the extent %r" % (view_name, row, view_name, view["extent"]))
        geometry = db.execute(
            "SELECT column_name, geometry_type_name, srs_id, z, m FROM gpkg_geometry_columns WHERE table_name = ?", (view_name,)).fetchall()
        if geometry != [("geom", view["geometry"], 4326, 0, 0)]:
            problems.append("%s: gpkg_geometry_columns rows %r" % (view_name, geometry))
        first = db.execute("SELECT name, type FROM pragma_table_info(?) WHERE cid = 0", (view_name,)).fetchone()
        if first != ("fid", "INTEGER"):
            problems.append("%s: the first column is %r, not an INTEGER fid" % (view_name, first))
        rows = db.execute("SELECT count(*), count(DISTINCT fid) FROM \"%s\"" % view_name).fetchone()
        if rows != (view["count"], view["count"]):
            problems.append("%s: %r rows and distinct fids, expected %d" % (view_name, rows, view["count"]))
        in_base = db.execute("SELECT count(*) " + base_filter(view)).fetchone()[0]
        if in_base != view["count"]:
            problems.append("%s: %d rows in %s for its feature types, expected %d" % (view_name, in_base, view["base"], view["count"]))
        missing = db.execute(
            "SELECT count(*) FROM \"%s\" WHERE fid NOT IN (SELECT fid %s)" % (view_name, base_filter(view))).fetchone()[0]
        if missing:
            problems.append("%s: %d rows are not rows of %s for its feature types" % (view_name, missing, view["base"]))
    return problems


def sqlite_problems(path, name, views):
    problems = []
    db = sqlite3.connect(path)
    try:
        if db.execute("PRAGMA integrity_check").fetchall() != [("ok",)]:
            problems.append("integrity_check is not ok")
        if db.execute("PRAGMA foreign_key_check").fetchall():
            problems.append("foreign_key_check reports rows")
        if db.execute("PRAGMA application_id").fetchone()[0] != 0x47504B47:
            problems.append("application_id is not GPKG")
        user_version = 10300 if name.endswith(".v13.gpkg") else 10400
        if db.execute("PRAGMA user_version").fetchone()[0] != user_version:
            problems.append("user_version is not %d" % user_version)
        problems += schema_problems(db, name)
        problems += view_registration_problems(db, name, views)
    finally:
        db.close()
    return problems


def ogrinfo_problems(path, tables, views):
    """`ogrinfo -al -so` must succeed and print every expected layer (tables and views) with its feature count."""
    run = subprocess.run(["ogrinfo", "-al", "-so", path], stdout=subprocess.PIPE, stderr=subprocess.PIPE, universal_newlines=True)
    if run.returncode != 0:
        return ["ogrinfo exited with %d: %s" % (run.returncode, run.stderr.strip()[:200])]
    problems = []
    if "using driver `GPKG' successful" not in run.stdout:
        problems.append("ogrinfo did not open the file with the GPKG driver")
    counts = {}
    layer = None
    for line in run.stdout.splitlines():
        match = re.match(r"Layer name: (\S+)", line)
        if match:
            layer = match.group(1)
        match = re.match(r"Feature Count: (\d+)", line)
        if match and layer is not None:
            counts[layer] = int(match.group(1))
    expected = {table: count for table, (count, _) in tables.items()}
    expected.update({view: info["count"] for view, info in views.items()})
    if counts != expected:
        problems.append("ogrinfo layers/counts %r, expected %r" % (counts, expected))
    return problems


def schema_field_problems(table, definition):
    """What GDAL makes of gpkg_data_columns for the fields of one layer: JSON subtype, alias (name) and comment (description)."""
    problems = []
    for i in range(definition.GetFieldCount()):
        field = definition.GetFieldDefn(i)
        column = field.GetName()
        if not field.GetAlternativeName():
            problems.append("%s: %s has no alias" % (table, column))
        if not field.GetComment():
            problems.append("%s: %s has no comment" % (table, column))
        if column in EXPECTED_ALIASES and field.GetAlternativeName() != EXPECTED_ALIASES[column]:
            problems.append("%s: %s has the alias %r, expected %r" % (table, column, field.GetAlternativeName(), EXPECTED_ALIASES[column]))
        is_json = field.GetType() == ogr.OFTString and field.GetSubType() == ogr.OFSTJSON
        if (column == "properties") != is_json:
            problems.append("%s: %s has the type %s and the subtype %s" % (
                table, column, field.GetTypeName(), ogr.GetFieldSubTypeName(field.GetSubType())))
    return problems


# ---- the typed columns of a view, computed again from the properties JSON (no SQL of the registry is used) ----

def snake_iso(text):
    """The DATETIME text of the base tables for an ISO 8601 instant with an offset: UTC, milliseconds (truncated)."""
    match = re.fullmatch(r"(\d{4})-(\d\d)-(\d\d)T(\d\d):(\d\d):(\d\d)(?:\.(\d+))?(Z|[+-]\d\d:\d\d)", text)
    if match is None:
        return None
    year, month, day, hour, minute, second = (int(match.group(i)) for i in range(1, 7))
    millis = int((match.group(7) or "0").ljust(3, "0")[:3])
    zone = match.group(8)
    offset = 0 if zone == "Z" else (1 if zone[0] == "+" else -1) * (int(zone[1:3]) * 60 + int(zone[4:6]))
    moment = datetime.datetime(year, month, day, hour, minute, second, millis * 1000) - datetime.timedelta(minutes=offset)
    return moment.strftime("%Y-%m-%dT%H:%M:%S.") + "%03dZ" % (moment.microsecond // 1000)


KNOTS = {"[kn_i]": 1.0, "m/s": 3600.0 / 1852.0, "km/h": 1000.0 / 1852.0}
METRES = {"M": 1.0, "m": 1.0, "FT": 0.3048, "[ft_i]": 0.3048, "km": 1000.0, "[nmi_i]": 1852.0, "[mi_i]": 1609.344}


def expected_value(properties, kind, column, key):
    """The value a typed column must hold for the properties of a row: None for NULL."""
    if kind in ("kt", "fl", "m"):
        stem = key_stem(column, kind)
        value = properties.get(stem)
        unit = properties.get(stem + "Uom")
        if value is None or unit is None:
            return None
        if kind == "kt":
            return value * KNOTS[unit] if unit in KNOTS else None
        if kind == "fl":
            return float(value) if unit == "FL" else None
        return value * METRES[unit] if unit in METRES else None
    value = properties.get(key)
    if value is None:
        return None
    if kind == "flag":
        return 1 if value is True else 0 if value is False else value
    if kind == "json":
        return json.dumps(value, separators=(",", ":"), ensure_ascii=False)
    if kind == "instant":
        return snake_iso(value)
    return value


def key_stem(column, kind):
    """The properties key a normalised column is computed from: the value's key, from the origin column the same view lists."""
    return STEMS[(column, kind)]


STEMS = {}


def register_stems(columns):
    """A normalised column <name>_kt/_fl/_m reads the key of the column <name without the suffix> (or <name>_speed for knots)."""
    by_name = {name: key for name, kind, key in columns if key is not None}
    for name, kind, key in columns:
        if kind not in ("kt", "fl", "m"):
            continue
        base = name[: -(len(kind) + 1)]
        candidates = [base, base + "_speed"]
        stem = next((by_name[c] for c in candidates if c in by_name), None)
        if stem is None:
            raise ValueError("no source column for %s" % name)
        STEMS[(name, kind)] = stem


def same(actual, expected, kind):
    if expected is None or actual is None:
        return expected is None and actual is None
    if kind in ("kt", "m"):
        return abs(actual - expected) <= abs(expected) * 1e-12
    if kind == "json":
        return json.loads(actual) == json.loads(expected)
    return actual == expected


def view_layer_problems(source, db, name, view_name, view):
    """One view as GDAL reads it: layer, geometry type, extent, fields and their types, FIDs and every typed value."""
    problems = []
    layer = source.GetLayerByName(view_name)
    if layer is None:
        return ["%s: GDAL has no such layer" % view_name]
    register_stems(view["columns"])
    if layer.GetFIDColumn() != "fid":
        problems.append("%s: the FID column is %r" % (view_name, layer.GetFIDColumn()))
    if layer.GetGeomType() != GEOMETRY_TYPE_NAMES[view["geometry"]]:
        problems.append("%s: geometry type %s" % (view_name, ogr.GeometryTypeToName(layer.GetGeomType())))
    if layer.GetFeatureCount() != view["count"]:
        problems.append("%s: feature count %d, expected %d" % (view_name, layer.GetFeatureCount(), view["count"]))
    if layer.GetExtent() != view["extent"]:
        problems.append("%s: extent %r, expected %r" % (view_name, layer.GetExtent(), view["extent"]))

    definition = layer.GetLayerDefn()
    fields = [(definition.GetFieldDefn(i).GetName(), definition.GetFieldDefn(i).GetType()) for i in range(definition.GetFieldCount())]
    expected = [(n, (t,)) for n, t in VIEW_FIXED_FIELDS] + [(n, KIND_TYPES[k]) for n, k, _ in view["columns"]] + [("properties", (ogr.OFTString,))]
    if [n for n, _ in fields] != [n for n, _ in expected]:
        problems.append("%s: fields %r, expected %r" % (view_name, [n for n, _ in fields], [n for n, _ in expected]))
    else:
        for (n, t), (_, accepted) in zip(fields, expected):
            if t not in accepted:
                problems.append("%s: %s is %s in GDAL" % (view_name, n, ogr.GetFieldTypeName(t)))
    if has_schema(name):
        problems += schema_field_problems(view_name, definition)
    if problems:
        return problems

    base_fids = [row[0] for row in db.execute("SELECT fid " + base_filter(view) + " ORDER BY fid")]
    seen = []
    wrong = collections.Counter()
    for feature in layer:
        seen.append(feature.GetFID())
        geometry = feature.GetGeometryRef()
        if geometry is None or geometry.IsEmpty():
            problems.append("%s: feature %d has no geometry" % (view_name, feature.GetFID()))
            break
        properties = json.loads(feature.GetField("properties"))
        for column, kind, key in view["columns"]:
            actual = feature.GetField(column) if feature.IsFieldSetAndNotNull(column) else None
            if not same(actual, expected_value(properties, kind, column, key), kind):
                wrong[column] += 1
                if wrong[column] == 1:
                    problems.append("%s: feature %d: %s is %r, expected %r" % (
                        view_name, feature.GetFID(), column, actual, expected_value(properties, kind, column, key)))
    if sorted(seen) != base_fids:
        problems.append("%s: the FIDs are not the fids of the base table rows for its feature types" % view_name)
    return problems


def bindings_problems(path, name, tables, views):
    problems = []
    plain = not has_schema(name)
    source = ogr.Open(path)
    if source is None:
        return ["GDAL could not open the file"]
    if source.GetDriver().GetName() != "GPKG":
        problems.append("driver is %s" % source.GetDriver().GetName())
    names = [source.GetLayer(i).GetName() for i in range(source.GetLayerCount())]
    if sorted(names) != sorted(list(tables) + list(views)):
        problems.append("layers %r, expected %r" % (sorted(names), sorted(list(tables) + list(views))))
    for table, (count, extent) in tables.items():
        layer = source.GetLayerByName(table)
        if layer is None:
            continue
        if layer.GetFeatureCount() != count:
            problems.append("%s: feature count %d, expected %d" % (table, layer.GetFeatureCount(), count))
        has_geometry = table in GEOMETRY_TYPES
        if has_geometry:
            if layer.GetGeomType() != GEOMETRY_TYPES[table]:
                problems.append("%s: geometry type %s" % (table, ogr.GeometryTypeToName(layer.GetGeomType())))
            if layer.GetExtent() != extent:
                problems.append("%s: extent %r, expected %r" % (table, layer.GetExtent(), extent))
        elif layer.GetGeomType() != ogr.wkbNone:
            problems.append("%s: has a geometry type" % table)
        definition = layer.GetLayerDefn()
        if table in TABLES_WITH_ISSUE_TIME:
            for column in TIME_COLUMNS:
                field = definition.GetFieldIndex(column)
                if field < 0 or definition.GetFieldDefn(field).GetType() != ogr.OFTDateTime:
                    problems.append("%s: %s is not a date-time field" % (table, column))
        if not plain:
            problems += schema_field_problems(table, definition)
        if table == "iwxxm_reports":
            fields = [definition.GetFieldDefn(i).GetName() for i in range(definition.GetFieldCount())]
            if fields != REPORTS_FIELDS:
                problems.append("%s: columns %r, expected %r" % (table, fields, REPORTS_FIELDS))
        iterated = 0
        for feature in layer:
            iterated += 1
            if has_geometry and (feature.GetGeometryRef() is None or feature.GetGeometryRef().IsEmpty()):
                problems.append("%s: feature %d has no geometry" % (table, feature.GetFID()))
                break
            if table in TABLES_WITH_PROPERTIES:
                try:
                    properties = json.loads(feature.GetField("properties"))
                    if not isinstance(properties, dict):
                        raise ValueError("not an object")
                except ValueError as error:
                    problems.append("%s: feature %d has invalid properties (%s)" % (table, feature.GetFID(), error))
                    break
                for column, key in VALIDITY_KEYS.items():
                    if (key in properties) != feature.IsFieldSetAndNotNull(column):
                        problems.append("%s: feature %d: %s and the property %s disagree" % (table, feature.GetFID(), column, key))
                        break
        if iterated != count:
            problems.append("%s: iterated %d features, expected %d" % (table, iterated, count))
    if views:
        db = sqlite3.connect(path)
        try:
            for view_name, view in views.items():
                problems += view_layer_problems(source, db, name, view_name, view)
        finally:
            db.close()
    return problems


def ogrinfo_count(path, sql):
    """The number a `SELECT count(*) AS n ...` gives through `ogrinfo -sql` (GDAL's own SQL, run by SQLite)."""
    run = subprocess.run(["ogrinfo", "-q", "-sql", sql, path], stdout=subprocess.PIPE, stderr=subprocess.PIPE, universal_newlines=True)
    match = re.search(r"\bn \(Integer(?:64)?\) = (\d+)", run.stdout)
    if run.returncode != 0 or match is None:
        raise RuntimeError("ogrinfo -sql failed (%d): %s %s" % (run.returncode, sql, (run.stderr or run.stdout).strip()[:200]))
    return int(match.group(1))


def cross_check(path, name, views, report):
    """A filter on the typed columns of the jet stream symbol view selects what json_extract on the base table selects."""
    view = views.get(CROSS_CHECK_VIEW)
    if view is None:
        return []
    db = sqlite3.connect(path)
    try:
        other_units = db.execute(
            "SELECT count(*) FROM \"%s\" WHERE wind_speed_uom IS NOT '[kn_i]' OR level_uom IS NOT 'FL'" % CROSS_CHECK_VIEW).fetchone()[0]
    finally:
        db.close()
    if other_units:
        report.append("%s: %s has symbols that are not in [kn_i] and FL: no cross check" % (name, CROSS_CHECK_VIEW))
        return []
    problems = []
    source = ogr.Open(path)
    layer = source.GetLayerByName(CROSS_CHECK_VIEW)
    for knots in CROSS_CHECK_WIND_KT:
        typed = "wind_kt >= %d AND level_fl BETWEEN 300 AND 400" % knots
        sql_typed = ogrinfo_count(path, "SELECT count(*) AS n FROM %s WHERE %s" % (CROSS_CHECK_VIEW, typed))
        sql_json = ogrinfo_count(
            path,
            "SELECT count(*) AS n FROM %s WHERE feature_type = 'JETSTREAM_CORE_POINT' AND json_extract(properties, '$.windSpeed') >= %d "
            "AND json_extract(properties, '$.level') BETWEEN 300 AND 400 AND json_extract(properties, '$.windSpeedUom') = '[kn_i]' "
            "AND json_extract(properties, '$.levelUom') = 'FL'" % (view["base"], knots))
        layer.SetAttributeFilter(typed)
        bound = layer.GetFeatureCount()
        layer.SetAttributeFilter(None)
        report.append("%s: %s: %s = %d features (ogrinfo -sql), %d (attribute filter); json_extract on %s = %d" % (
            name, CROSS_CHECK_VIEW, typed, sql_typed, bound, view["base"], sql_json))
        if not (sql_typed == bound == sql_json):
            problems.append("cross check: %s selects %d (ogrinfo -sql) and %d (attribute filter), json_extract selects %d" % (
                typed, sql_typed, bound, sql_json))
    return problems


def validator_problems(path):
    run = subprocess.run(
        [sys.executable, "-I", VALIDATOR, "--extra", "--warning-as-error", path],
        stdout=subprocess.PIPE, stderr=subprocess.STDOUT, universal_newlines=True)
    return [] if run.returncode == 0 else ["validate_gpkg.py exited with %d: %s" % (run.returncode, run.stdout.strip()[:400])]


def file_problems(path, name, tables, views, report):
    """All problems of one file. A file one of the readers cannot open is a problem of that file, not the end of the run."""
    problems = []
    checks = (
        ("SQLite", lambda: sqlite_problems(path, name, views)),
        ("ogrinfo", lambda: ogrinfo_problems(path, tables, views)),
        ("GDAL bindings", lambda: bindings_problems(path, name, tables, views)),
        ("SQL on a view", lambda: cross_check(path, name, views, report)),
        ("validate_gpkg.py", lambda: validator_problems(path)),
    )
    for label, check in checks:
        try:
            problems += check()
        except (sqlite3.Error, RuntimeError, OSError, ValueError, KeyError) as error:
            # sqlite3.DatabaseError for a file that is not a database, RuntimeError from GDAL under UseExceptions.
            problems.append("%s could not read the file: %s: %s" % (label, type(error).__name__, str(error)[:200]))
    return problems


def main(directory):
    files = read_expected(os.path.join(directory, "expected.tsv"))
    all_views = read_views(os.path.join(directory, "views.tsv"))
    version = subprocess.run(["gdalinfo", "--version"], stdout=subprocess.PIPE, universal_newlines=True).stdout.strip()
    failures = 0
    features = 0
    view_count = 0
    report = []
    required = (
        ("without the schema extension and without views", REQUIRED_PLAIN_FILES),
        ("with the schema extension and without views", REQUIRED_SCHEMA_ONLY_FILES),
        ("with the views and without the schema extension", REQUIRED_VIEWS_ONLY_FILES),
    )
    for label, names in required:
        for missing in [name for name in names if name not in files]:
            print("FAIL %s" % missing)
            print("       not in expected.tsv: the files written %s must be part of every run" % label)
            failures += 1
    if not any(has_schema(name) and has_views(name) for name in files):
        print("FAIL no file with the schema extension and the views in expected.tsv")
        failures += 1
    if CROSS_CHECK_FILE not in files or CROSS_CHECK_VIEW not in all_views.get(CROSS_CHECK_FILE, {}):
        print("FAIL %s (with %s) is not in the run: the cross check of the typed filter needs it" % (CROSS_CHECK_FILE, CROSS_CHECK_VIEW))
        failures += 1
    for name, tables in files.items():
        path = os.path.join(directory, name)
        views = all_views.get(name, collections.OrderedDict())
        if not os.path.isfile(path):
            problems = ["file was not written"]
        else:
            problems = file_problems(path, name, tables, views, report)
        features += sum(count for table, (count, _) in tables.items() if table in GEOMETRY_TYPES or table == "iwxxm_attributes")
        view_count += len(views)
        print("%-4s %s%s" % ("FAIL" if problems else "ok", name, " (%d views)" % len(views) if views else ""))
        for problem in problems:
            print("       " + problem)
        failures += 1 if problems else 0
    for line in report:
        print("cross check " + line)
    print("GDAL %s: %d files, %d with problems, %d features and %d views checked" % (version, len(files), failures, features, view_count))
    return 1 if failures else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
