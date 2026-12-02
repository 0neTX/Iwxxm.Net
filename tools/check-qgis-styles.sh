#!/usr/bin/env bash
# Applies the QGIS styles of docs/assets/qgis to the layers of a GeoPackage with QGIS (headless, through its Python API) and renders
# one chart of it to a PNG. Not part of the unit tests and not a dependency of any project: it needs podman and a local QGIS image.
#
# What it does (see check-qgis-styles.py): for every style whose view is a layer of the file, loads the layer, checks that it has the geometry
# type the style is for, applies the QML, checks that every expression of the style (rule filters, labels) parses, only uses fields the layer has and evaluates on every feature, and
# that the layer draws something; then draws the layers together for one chart (the earliest valid_from_utc of the file, or
# CHART_START=2099-01-01T12:00:00) into chart.png. Exit status 0 only when every check passes.
#
# Usage: tools/check-qgis-styles.sh <file.gpkg> [work-dir]
#   file.gpkg  a GeoPackage written by the library with the typed views (for example the Met Office SIGWX sample, see
#              docs/QGIS.md; the small files of docs/examples have only some of the views)
#   work-dir   where chart.png is written (default: a new temporary directory, printed first; it is kept, the PNG is the result)
#
# Notes:
#   - The image is QGIS_IMAGE (default: docker.io/qgis/qgis, the digest it had when this script was written; the styles were made and
#     checked with QGIS 4.5.0). The image is never pulled: when it is not in the local podman storage the script says so and stops with status 3.
#   - The container runs with `--network none`, `--cap-drop=all`, `--security-opt no-new-privileges` and `--pids-limit 512`; the file and the
#     styles are mounted read-only, the work dir read-write. The work dir is mounted as it is, without the `:Z` SELinux relabel.
#   - It does not open the QGIS desktop application: what the styles look like on screen, and the layer panel, were not checked.
set -euo pipefail

QGIS_IMAGE="${QGIS_IMAGE:-docker.io/qgis/qgis@sha256:bac2e6bb3eedc1519f72d91932824d1e7539df6c7037ad1bc7606a929e42f60e}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
STYLES="$(cd "$HERE/../docs/assets/qgis" && pwd)"

if [ $# -lt 1 ]; then
  echo "usage: $0 <file.gpkg> [work-dir]" >&2
  exit 2
fi
GPKG="$(cd "$(dirname "$1")" && pwd)/$(basename "$1")"
[ -f "$GPKG" ] || { echo "not a file: $1" >&2; exit 2; }

if ! podman image exists "$QGIS_IMAGE"; then
  echo "The QGIS image is not in the local podman storage: $QGIS_IMAGE" >&2
  echo "It is not pulled by this script. Pull it yourself, or set QGIS_IMAGE to an image you have; the styles were not applied." >&2
  exit 3
fi

if [ $# -ge 2 ]; then
  mkdir -p "$2"
  WORK="$(cd "$2" && pwd)"
else
  WORK="$(mktemp -d)"
fi
echo "work dir: $WORK"
cp "$HERE/check-qgis-styles.py" "$WORK/check-qgis-styles.py"

# QGIS prints a line for every provider plugin it cannot load (GRASS and others are not in the image) and Qt shutdown messages to stderr:
# they are kept in qgis-stderr.log, not shown.
if ! podman run --rm --network none --cap-drop=all --security-opt no-new-privileges --pids-limit 512 \
  -e QT_QPA_PLATFORM=offscreen ${CHART_START:+-e CHART_START="$CHART_START"} \
  -v "$GPKG:/data/$(basename "$GPKG"):ro" -v "$STYLES:/styles:ro" -v "$WORK:/work" \
  "$QGIS_IMAGE" python3 /work/check-qgis-styles.py "/data/$(basename "$GPKG")" /styles /work \
  2> "$WORK/qgis-stderr.log"; then
  echo "FAILED; the standard error of QGIS is in $WORK/qgis-stderr.log" >&2
  exit 1
fi
