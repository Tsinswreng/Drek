#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

readonly sln_name="Drek"
readonly sln_path="${sln_name}.sln"

rm -f "$sln_path"
dotnet new sln -n "$sln_name" >/dev/null

# Keep the workspace-root solution focused on game projects only.
dotnet sln "$sln_path" add "Drek/Drek.csproj"
