#!/usr/bin/env bash
# Builds BetterJoyForCemu.exe (x64, .NET Framework 4.8) without Visual Studio, e.g. on Linux with Mono:
#   apt install mono-devel ; build/build-linux.sh <folder with Crc32.NET.dll, Nefarius.ViGEm.Client.dll, WindowsInput.dll> [out]
# The three DLLs are the same ones Visual Studio restores from NuGet (packages.config). Visual Studio users: open BetterJoy.sln.
set -euo pipefail
# C# compiler: mono's csc, or the .NET SDK's Roslyn (CSC="dotnet /usr/lib/dotnet/sdk/<ver>/Roslyn/bincore/csc.dll")
here="$(cd "$(dirname "$0")/.." && pwd)"; src="$here/BetterJoyForCemu"
libs="$(cd "$1" && pwd)"; out="${2:-$here/build/out}"
api=/usr/lib/mono/4.8-api
rm -rf "$out"; mkdir -p "$out/x64" "$out/x86" "$out/obj"
for r in MainForm Reassign 3rdPartyControllers Properties/Resources; do
  resgen -usesourcepath "$src/$r.resx" "$out/obj/$(basename "$r").resources" >/dev/null
done
refs=""; for a in mscorlib System System.Core System.Configuration System.Data System.Data.DataSetExtensions System.Drawing \
  System.Net.Http System.Numerics System.ServiceProcess System.Web.Extensions System.Windows.Forms System.Xml System.Xml.Linq Microsoft.CSharp; do
  refs="$refs -r:$api/$a.dll"; done
refs="$refs -r:$api/Facades/netstandard.dll -r:$libs/Crc32.NET.dll -r:$libs/Nefarius.ViGEm.Client.dll -r:$libs/WindowsInput.dll"
mapfile -t files < <(cd "$src" && find . -name '*.cs' -not -path './obj/*' -not -path './bin/*' | sort)
(cd "$src" && ${CSC:-csc} -nologo -noconfig -nostdlib -target:winexe -platform:x64 -optimize+ -langversion:7.3 -warn:1 \
  -out:"$out/BetterJoyForCemu.exe" -win32icon:Icons/betterjoyforcemu_icon.ico -win32manifest:Properties/app.manifest \
  -resource:"$out/obj/MainForm.resources",BetterJoyForCemu.MainForm.resources \
  -resource:"$out/obj/Reassign.resources",BetterJoyForCemu.Reassign.resources \
  -resource:"$out/obj/3rdPartyControllers.resources",BetterJoyForCemu._3rdPartyControllers.resources \
  -resource:"$out/obj/Resources.resources",BetterJoyForCemu.Properties.Resources.resources \
  $refs "${files[@]}")
cp "$src/App.config" "$out/BetterJoyForCemu.exe.config"
cp "$src/x64/hidapi.dll" "$out/x64/"; cp "$src/x86/hidapi.dll" "$out/x86/"
cp "$libs"/Crc32.NET.dll "$libs"/Nefarius.ViGEm.Client.dll "$libs"/WindowsInput.dll "$out/"
cp -r "$src/Drivers" "$out/Drivers"
cp "$here/build/LIESMICH.txt" "$out/"
rm -rf "$out/obj"
echo "built $out/BetterJoyForCemu.exe"
