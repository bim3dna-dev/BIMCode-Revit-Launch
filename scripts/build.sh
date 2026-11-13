#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
cd -- "$repo_root"
scope="${1:-all}"
configuration="${2:-Debug}"
if [[ $# -gt 2 ]]; then
  printf 'Usage: bash scripts/build.sh [core|launcher|all] [Debug|Release]\n' >&2
  exit 2
fi
case "$configuration" in
  Debug|Release) ;;
  *) printf 'Unknown configuration: %s. Expected Debug or Release.\n' "$configuration" >&2; exit 2 ;;
esac
export DOTNET="${DOTNET:-dotnet}"
bash "$repo_root/scripts/check-prerequisites.sh" "$scope"

case "$scope" in
  core)
    "$DOTNET" build "$repo_root/src/BIMCode.RevitLaunch.Core/BIMCode.RevitLaunch.Core.csproj" --configuration "$configuration"
    ;;
  launcher)
    "$DOTNET" build "$repo_root/src/BIMCode.RevitLaunch.Launcher/BIMCode.RevitLaunch.Launcher.csproj" --configuration "$configuration"
    ;;
  all)
    revit_dir="${REVIT_2025_DIR:-C:/Program Files/Autodesk/Revit 2025}"
    revit_dir="$(cygpath -am -- "$revit_dir")"
    "$DOTNET" build "$repo_root/BIMCode.RevitLaunch.sln" --configuration "$configuration" "-p:RevitApiDir=$revit_dir"
    ;;
esac
