#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet run --project src/AsyncDatabaseGenerator.Cli -- \
  --input examples/CustomerDemo/ICustomer.cs \
  --name Customer \
  --output examples/CustomerDemo/Generated "$@"
