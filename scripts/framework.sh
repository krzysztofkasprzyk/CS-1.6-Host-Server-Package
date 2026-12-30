# Use Microsoft's reference assemblies even if the build machine runs newer Mono.
set -eu
cache="${XDG_CACHE_HOME:-$HOME/.cache}/friends-net45"
archive="$cache/net45.zip"
mkdir -p "$cache"
if [ ! -f "$archive" ]; then
  curl -fsSL --retry 2 --max-time 120 'https://api.nuget.org/v3-flatcontainer/microsoft.netframework.referenceassemblies.net45/1.0.3/microsoft.netframework.referenceassemblies.net45.1.0.3.nupkg' -o "$archive.part"
  mv "$archive.part" "$archive"
fi
echo "23a9f94ea3e2cb88cd8341af75b811c6fb5cb82516fc696e95ed4620279128e3  $archive" | sha256sum --check
unzip -qo "$archive" 'build/.NETFramework/v4.5/*.dll' -d "$cache"
refs=()
for lib in mscorlib System System.Core System.Xml System.ServiceProcess System.Drawing System.Windows.Forms System.IO.Compression System.IO.Compression.FileSystem System.Web.Extensions; do
  refs+=("-r:$cache/build/.NETFramework/v4.5/$lib.dll")
done
