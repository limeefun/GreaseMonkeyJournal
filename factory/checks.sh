#!/usr/bin/env bash
# The repo's checks. Exit 0 only when the branch is fit to review.
#
# The gate runs this script from the main checkout with the job's worktree as
# the working directory. Keep it fast, deterministic and non-interactive: no
# watch modes, no prompts, nothing that rewrites files.
#
# Mirrors .github/workflows/build-and-test.yml. Tests use in-memory/mocked
# dependencies, so no MariaDB is needed.
set -euo pipefail

export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1

dotnet restore GreaseMonkeyJournal.sln
dotnet build GreaseMonkeyJournal.sln --no-restore --configuration Release
dotnet test GreaseMonkeyJournal.sln --no-build --configuration Release --verbosity minimal
