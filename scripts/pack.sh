#!/usr/bin/env bash
# Builds, tests and packs the library into ./artifacts, as the release workflow does.
#
#   scripts/pack.sh            version of the project file (Plugin.Maui.AdvancedPullToRefresh.csproj)
#   scripts/pack.sh 1.1.0      a given version (the release uses the tag: v1.1.0 -> 1.1.0)
#
# On macOS with the .NET SDK of global.json, the MAUI workload and Xcode (for the iOS targets).
set -euo pipefail

cd "$(dirname "$0")/.."
VERSION_ARG=()
if [[ $# -gt 0 ]]; then
  VERSION_ARG=("-p:Version=$1")
fi

rm -rf artifacts
dotnet restore Plugin.Maui.AdvancedPullToRefresh.slnx
dotnet test tests/Plugin.Maui.AdvancedPullToRefresh.Tests -c Release --no-restore
dotnet pack src/Plugin.Maui.AdvancedPullToRefresh -c Release --no-restore -o artifacts ${VERSION_ARG[@]+"${VERSION_ARG[@]}"}

echo
echo "Packages:"
ls -1 artifacts
echo
echo "Try it in an app before publishing:"
echo "  dotnet nuget add source $(pwd)/artifacts --name ptr-local"
