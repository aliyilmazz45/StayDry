#!/bin/sh
# usage: run.sh Builder.cs Entry [jsonargs]
cd "$(dirname "$0")"
out=_merged.cs
{ grep -h "^using " ArtKit.cs Gear.cs $1 | sort -u; grep -hv "^using " ArtKit.cs Gear.cs $1; } > $out
cd ..
if [ -n "$3" ]; then unity command script run --file AgentScripts/$out --entry "$2" --args "$3" --timeout 300 2>&1; else unity command script run --file AgentScripts/$out --entry "$2" --timeout 300 2>&1; fi | grep -vE "^(compileMs|executeMs|assemblyName)" 
