#!/usr/bin/env bash
# Compiles the UPM package outside Unity with the Roslyn compiler bundled in the Unity editor,
# against the editor's own UnityEngine/UnityEditor assemblies. Catches API and syntax errors without
# opening a project. Usage: UNITY_EDITOR_DATA="<Unity>/Editor/Data" bash tests/compile-check.sh
set -e
cd "$(dirname "$0")/.."
D="${UNITY_EDITOR_DATA:-C:/Program Files/Unity/Hub/Editor/6000.3.23f1/Editor/Data}"
[ -d "$D" ] || { echo "Unity editor Data folder not found: $D (set UNITY_EDITOR_DATA)"; exit 1; }
DOTNET="$D/NetCoreRuntime/dotnet"; [ -x "$DOTNET.exe" ] && DOTNET="$DOTNET.exe"
CSC="$D/DotNetSdkRoslyn/csc.dll"
PKG=packages/com.agentic-studio.unity-tools
OUT=build; mkdir -p "$OUT"

# Module assemblies only: Managed/UnityEngine.dll is a facade that duplicates their types.
REFS=(-r:"$D/NetStandard/ref/2.1.0/netstandard.dll")
for m in "$D"/Managed/UnityEngine/UnityEngine.*Module.dll; do REFS+=(-r:"$m"); done
EDREFS=()
for m in "$D"/Managed/UnityEngine/UnityEditor.*Module.dll; do EDREFS+=(-r:"$m"); done

echo "== Runtime"
"$DOTNET" "$CSC" -nologo -noconfig -nostdlib -target:library -langversion:9 -nowarn:1701,1702 \
  -out:"$OUT/AgenticStudio.Runtime.dll" "${REFS[@]}" $(find "$PKG/Runtime" -name '*.cs')
echo "== Editor"
"$DOTNET" "$CSC" -nologo -noconfig -nostdlib -target:library -langversion:9 -nowarn:1701,1702 \
  -out:"$OUT/AgenticStudio.Editor.dll" "${REFS[@]}" "${EDREFS[@]}" -r:"$OUT/AgenticStudio.Runtime.dll" \
  $(find "$PKG/Editor" -name '*.cs')
echo "compile-check: OK"
