#!/usr/bin/env bash
set -euo pipefail
repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
DOTNET="${DOTNET:-dotnet}"
cli="$repo_root/src/BIMCode.RevitLaunch.Launcher/bin/Release/net8.0-windows/BIMCode.RevitLaunch.Launcher.dll"
[[ -f "$cli" ]] || { printf 'Build the solution in Release before deployment preview.\n' >&2; exit 1; }
"$DOTNET" "$cli" deploy "$@"
