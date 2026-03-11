#!/usr/bin/env bash
set -euo pipefail

SOLUTION_NAME="CloudCrm"
OUTPUT_DIR="$(pwd)/generated"

# Requires ABP CLI (https://abp.io) and .NET SDK.
# This command uses ABP's official microservice template as the baseline.
abp new "$SOLUTION_NAME" \
  -t microservice \
  --database-provider ef \
  --ui blazor-server \
  --separate-auth-server true \
  --output-folder "$OUTPUT_DIR"

echo "ABP microservice solution generated at: $OUTPUT_DIR/$SOLUTION_NAME"
