#!/usr/bin/env bash
# Pack-and-install smoke test.
#
# Restores the TwitchySharp.* packages from the local feed ONLY (see nuget.config),
# compiles a consumer that references all eight packages for net8.0, net10.0 and
# net11.0, and runs it on every target framework.
#
# Usage: eng/package-smoke/run.sh
#   Expects the packed .nupkg files in artifacts/packages (the local feed named in
#   nuget.config). Produce them first:
#     dotnet pack TwitchySharp.slnx -c Release -o artifacts/packages
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo="$(cd "$here/../.." && pwd)"
feed="$repo/artifacts/packages"

ids=(Core Api Api.Authentication Api.Helix EventSub EventSub.Webhooks EventSub.Webhooks.AspNetCore EventSub.Websocket)
version=""
for id in "${ids[@]}"; do
  files=("$feed"/TwitchySharp."$id".[0-9]*.nupkg)
  # Exact match: TwitchySharp.Api.<version> must not be confused with TwitchySharp.Api.Helix.<version>.
  match=()
  for f in "${files[@]}"; do
    base="$(basename "$f" .nupkg)"
    v="${base#TwitchySharp.$id.}"
    [[ "$v" =~ ^[0-9]+\.[0-9]+\.[0-9]+([-+].*)?$ ]] && match+=("$v")
  done
  if [[ ${#match[@]} -ne 1 ]]; then
    echo "error: expected exactly one TwitchySharp.$id nupkg in $feed, found ${#match[@]}" >&2
    exit 1
  fi
  if [[ -z "$version" ]]; then version="${match[0]}"; elif [[ "$version" != "${match[0]}" ]]; then
    echo "error: TwitchySharp.$id is ${match[0]} but other packages are $version" >&2
    exit 1
  fi
done
echo "Smoke testing TwitchySharp.* $version from $feed"

# Isolated package cache so a previously restored package of the same version cannot mask a bad pack.
export NUGET_PACKAGES="$repo/artifacts/package-smoke/nuget-cache"
rm -rf "$NUGET_PACKAGES" "$here/bin" "$here/obj"
mkdir -p "$NUGET_PACKAGES"

proj="$here/PackageSmoke.csproj"
dotnet restore "$proj" -p:TwitchySharpVersion="$version"
dotnet build "$proj" -c Release --no-restore -p:TwitchySharpVersion="$version"

for tfm in net8.0 net10.0 net11.0; do
  echo "::group::run $tfm"
  dotnet run --project "$proj" -c Release --no-build -f "$tfm" -p:TwitchySharpVersion="$version"
  echo "::endgroup::"
done
