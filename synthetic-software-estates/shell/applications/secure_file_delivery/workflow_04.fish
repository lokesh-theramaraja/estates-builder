#!/usr/bin/env fish
set -l source_file $argv[1]
if test -z "$source_file"; or not test -s "$source_file"
    echo "Rejecting empty or missing Secure File Delivery payload" >&2
    exit 2
end
sha256sum "$source_file"
