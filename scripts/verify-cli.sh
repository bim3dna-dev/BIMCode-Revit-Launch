#!/usr/bin/env bash
set -euo pipefail
repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
cd -- "$repo_root"
DOTNET="${DOTNET:-dotnet}"
cli="$repo_root/src/BIMCode.RevitLaunch.Launcher/bin/Release/net8.0-windows/BIMCode.RevitLaunch.Launcher.dll"
[[ -f "$cli" ]] || { printf 'Build Release before running CLI checks.\n' >&2; exit 1; }
expect_exit() {
  local expected="$1"
  shift
  local result=0
  "$DOTNET" "$cli" "$@" || result=$?
  if [[ "$result" -ne "$expected" ]]; then
    printf 'Unexpected CLI exit: %s (expected %s)\n' "$result" "$expected" >&2
    exit 1
  fi
}
expect_exit 0
expect_exit 0 --help
expect_exit 0 -h
expect_exit 0 launch --dry-run
expect_exit 2 launch --model 'never-open-this.rvt'
expect_exit 2 report '../invalid-session'
expect_exit 2 export
expect_exit 2 deploy --unsupported
printf 'CLI checks passed. Report/export and deployment preview/apply/rollback tests use temporary test directories in test.sh.\n'
