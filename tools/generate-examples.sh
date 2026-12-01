#!/usr/bin/env bash
# Regenerates the example outputs in docs/examples/ (GeoJSON and GeoPackage of five small sample documents) from the
# sources of this repository, with the demo application (samples/Iwxxm.Net.Demo). Not part of the unit tests and not a
# dependency of any project: it needs podman, the pinned .NET SDK image (the one of the Dockerfile) and network access
# once, to restore the NuGet packages of the demo.
#
# What it does:
#   1. copies the sources the demo needs to a scratch directory (the repository is never written to, and bin/ and obj/ are left out);
#   2. builds the demo in the SDK image (Release, network allowed for the restore) with the version of the newest released section
#      of CHANGELOG.md (the version is written to iwxxm_metadata as library_version; EXAMPLES_VERSION overrides it);
#   3. runs the demo with `--network none` for every sample: `--geojson <name>.geojson --pretty` (GeoJsonExportOptions.Pretty) and
#      `--geopackage <name>.gpkg` (the default options: GeoPackage 1.4, SchemaExtension | TypedViews);
#   4. replaces the .geojson and .gpkg files in docs/examples/ (docs/examples/README.md is not touched).
#
# Usage: tools/generate-examples.sh [work-dir]      (default: a new temporary directory)
#
# Notes:
#   - The work dir is printed first. A temporary directory made here is removed when the run succeeds and kept (and its
#     path printed) when it fails; a directory you pass is never removed. Everything the script writes is in a
#     subdirectory it owns, examples-gen/, which is deleted first.
#   - The output is deterministic for one version of the sources and one SQLite library (the SQLite file header records
#     its version): running the script twice gives identical files. It is not guaranteed to be byte-identical across versions.
#   - The Met Office bulletins under tests/Iwxxm.Net.Tests/Samples are not included on purpose (about 14 MB of output).
#   - The work dir is mounted as it is, without the `:Z` SELinux relabel; on an SELinux host pass a dedicated empty
#     directory and relabel it yourself (`chcon -Rt container_file_t DIR`).
set -euo pipefail

SDK_IMAGE='mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:de4fe90a98845d75910b9769662465c84de1a934665c431279d1382b2bddc02b'
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/.." && pwd)"
SAMPLES="$REPO/tests/Iwxxm.Net.Tests/Samples"
TARGET="$REPO/docs/examples"

# The version of the newest released section of CHANGELOG.md, for example 1.1.0-rc.2 ([Unreleased] has no digit after the bracket).
VERSION="${EXAMPLES_VERSION:-}"
if [ -z "$VERSION" ]; then
  while IFS= read -r line; do
    if [[ "$line" =~ ^\#\#\ \[([0-9][^]]*)\] ]]; then VERSION="${BASH_REMATCH[1]}"; break; fi
  done < "$REPO/CHANGELOG.md"
fi
[ -n "$VERSION" ] || { echo "No released version found in CHANGELOG.md; set EXAMPLES_VERSION." >&2; exit 1; }
echo "version: $VERSION"

# name -> path of the source document, relative to the samples directory
NAMES=(metar-A3-1 taf-A5-1 sigmet-A6-2-TC sigwx-swh-2025-2 WAFS-Example)
declare -A SOURCE=(
  [metar-A3-1]=wmo-examples/metar-A3-1.xml
  [taf-A5-1]=wmo-examples/taf-A5-1.xml
  [sigmet-A6-2-TC]=wmo-examples/sigmet-A6-2-TC.xml
  [sigwx-swh-2025-2]=sigwx-swh-2025-2.xml
  [WAFS-Example]=wmo-examples/WAFS-Example.xml
)

OWN_WORK=0
if [ $# -ge 1 ]; then
  mkdir -p "$1"
  # Absolute, because podman reads a bind-mount source that does not start with / or . as a volume name.
  WORK="$(cd "$1" && pwd)"
else
  WORK="$(mktemp -d)"
  OWN_WORK=1
fi

on_exit() {
  local status=$?
  if [ "$status" -ne 0 ]; then
    echo "FAILED (exit status $status); the work files are kept in: $WORK" >&2
  elif [ "$OWN_WORK" -eq 1 ]; then
    rm -rf "$WORK"
  fi
}
trap on_exit EXIT

echo "work dir: $WORK"
OWNED="$WORK/examples-gen"
rm -rf "$OWNED"
mkdir -p "$OWNED/src" "$OWNED/app" "$OWNED/out" "$OWNED/nuget"

for name in "${NAMES[@]}"; do
  [ -f "$SAMPLES/${SOURCE[$name]}" ] || { echo "Missing sample: $SAMPLES/${SOURCE[$name]}" >&2; exit 1; }
done

CONTAINER_LIMITS=(--cap-drop=all --security-opt no-new-privileges --pids-limit 512)

# 1. The sources the demo needs, without build output.
tar -C "$REPO" --exclude=bin --exclude=obj -cf - \
  global.json nuget.config Directory.Build.props Directory.Build.targets Directory.Packages.props \
  README.md LICENSE CHANGELOG.md THIRD-PARTY-NOTICES.md assets src samples | tar -C "$OWNED/src" -xf -

# 2. Build (network for the restore).
if ! podman run --rm "${CONTAINER_LIMITS[@]}" \
  -v "$OWNED/src:/workspace" -v "$OWNED/app:/app" -v "$OWNED/nuget:/nuget" \
  -e NUGET_PACKAGES=/nuget -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_CLI_HOME=/tmp/dotnet-home \
  -w /workspace "$SDK_IMAGE" \
  dotnet build samples/Iwxxm.Net.Demo/Iwxxm.Net.Demo.csproj --configuration Release --output /app \
  -p:Version="$VERSION" -p:ContinuousIntegrationBuild=true > "$OWNED/build.log" 2>&1; then
  echo "The build failed; last lines of $OWNED/build.log:" >&2
  tail -n 40 "$OWNED/build.log" >&2
  exit 1
fi

# 3. Run the demo, offline, once per sample. The demo prints a report for every file; it goes to run.log.
RUN_SCRIPT='set -e
for pair in "$@"; do
  name="${pair%%=*}"; src="${pair#*=}"
  dotnet /app/Iwxxm.Net.Demo.dll "/samples/$src" --no-color --geojson "/out/$name.geojson" --pretty --geopackage "/out/$name.gpkg"
done'
ARGS=()
for name in "${NAMES[@]}"; do ARGS+=("$name=${SOURCE[$name]}"); done

if ! podman run --rm "${CONTAINER_LIMITS[@]}" --network none \
  -v "$OWNED/app:/app:ro" -v "$SAMPLES:/samples:ro" -v "$OWNED/out:/out" \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_CLI_HOME=/tmp/dotnet-home \
  "$SDK_IMAGE" bash -c "$RUN_SCRIPT" run.sh "${ARGS[@]}" > "$OWNED/run.log" 2>&1; then
  echo "The export step failed; last lines of $OWNED/run.log:" >&2
  tail -n 40 "$OWNED/run.log" >&2
  exit 1
fi

for name in "${NAMES[@]}"; do
  for ext in geojson gpkg; do
    [ -s "$OWNED/out/$name.$ext" ] || { echo "The demo wrote no $name.$ext; see $OWNED/run.log" >&2; exit 1; }
  done
done

# 4. Replace the generated files only.
mkdir -p "$TARGET"
rm -f "$TARGET"/*.geojson "$TARGET"/*.gpkg
for name in "${NAMES[@]}"; do
  cp "$OWNED/out/$name.geojson" "$OWNED/out/$name.gpkg" "$TARGET/"
done

echo "written to $TARGET:"
(cd "$TARGET" && sha256sum -- *.geojson *.gpkg)
