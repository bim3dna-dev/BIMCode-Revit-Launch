#!/usr/bin/env bash
set -euo pipefail

scope="${1:-all}"
if [[ $# -gt 1 ]]; then
  printf 'Usage: bash scripts/check-prerequisites.sh [core|launcher|all]\n' >&2
  exit 2
fi
case "$scope" in
  core|launcher|all) ;;
  *) printf 'Unknown scope: %s. Expected core, launcher, or all.\n' "$scope" >&2; exit 2 ;;
esac

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
cd -- "$repo_root"
failed=0
dotnet_command="${DOTNET:-dotnet}"

if command -v "$dotnet_command" >/dev/null 2>&1; then
  printf 'dotnet executable: %s\n' "$(command -v "$dotnet_command")"
  printf 'Installed SDKs (an empty list means none):\n'
  "$dotnet_command" --list-sdks
  if sdk_version="$("$dotnet_command" --version 2>&1)" && [[ "$sdk_version" == 8.0.* ]]; then
    sdk_version="${sdk_version//$'\r'/}"
    printf 'Selected .NET SDK: %s\n' "$sdk_version"
  else
    printf '%s\n' "$sdk_version" >&2
    printf 'BLOCKED: this executable did not select a .NET 8 SDK using global.json. A runtime alone cannot build. Set DOTNET to an existing SDK executable; see README.md.\n' >&2
    failed=1
  fi
else
  printf 'BLOCKED: dotnet executable unavailable: %s. Set DOTNET to an executable path, without arguments.\n' "$dotnet_command" >&2
  failed=1
fi

if [[ "$scope" != core && "${OS:-}" != Windows_NT ]]; then
  printf 'BLOCKED: the launcher and Revit add-in target Windows. Use Git Bash on Windows.\n' >&2
  failed=1
fi

if [[ "$scope" == all ]]; then
  revit_dir="${REVIT_2025_DIR:-C:/Program Files/Autodesk/Revit 2025}"
  if command -v cygpath >/dev/null 2>&1; then
    revit_dir="$(cygpath -u -- "$revit_dir")"
  fi
  for assembly in RevitAPI.dll RevitAPIUI.dll; do
    if [[ -f "$revit_dir/$assembly" ]]; then
      printf 'Found local API: %s/%s\n' "$revit_dir" "$assembly"
    else
      printf 'BLOCKED: missing local API: %s/%s\n' "$revit_dir" "$assembly" >&2
      failed=1
    fi
  done
fi

if [[ "$failed" -ne 0 ]]; then
  printf 'Prerequisite check failed; no software was installed.\n' >&2
  exit 1
fi
printf 'SDK/API presence checks passed for %s. Restore/build must still resolve targeting packs; host acceptance is separate.\n' "$scope"
