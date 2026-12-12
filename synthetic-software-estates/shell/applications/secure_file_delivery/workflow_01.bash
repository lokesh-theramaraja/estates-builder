#!/usr/bin/env bash
set -eu
source_file="${1:?source file required}"
test -s "$source_file" || { printf '%s\n' 'empty payload rejected' >&2; exit 2; }
checksum=$(sha256sum "$source_file" | awk '{print $1}')
printf '%s %s\n' "$checksum" "$source_file"
