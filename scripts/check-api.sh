set -eu
metadata=$(monodis --memberref "$1")
if grep -A1 -F 'System.String.Split' <<<"$metadata" | grep -qF 'string[](char,'; then
  echo 'Incompatible with .NET Framework: String.Split(char, ...)' >&2
  exit 1
fi
grep -A1 -F 'System.String.Split' <<<"$metadata" | grep -F 'string[](char[])'
