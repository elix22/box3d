#!/bin/bash
# Compare a probe's output with sokol/checks/expected_hashes.txt. Usage: check_probe.sh <command that runs the probe...>
set -e
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
OUT="$("$@" | tr -d '\r' | grep ' hash=')"
echo "$OUT"
if diff <(echo "$OUT") <(tr -d '\r' < "$DIR/expected_hashes.txt"); then echo "PASS: the same three hashes"; else echo "FAIL: determinism broken"; exit 1; fi
