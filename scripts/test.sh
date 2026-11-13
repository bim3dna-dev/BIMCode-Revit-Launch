#!/usr/bin/env bash
set -euo pipefail
repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
cd -- "$repo_root"
export DOTNET="${DOTNET:-dotnet}"
bash "$repo_root/scripts/check-prerequisites.sh" launcher
"$DOTNET" run --project "$repo_root/tests/BIMCode.RevitLaunch.Tests/BIMCode.RevitLaunch.Tests.csproj" --configuration Release
