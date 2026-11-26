#!/bin/sh
# usage: cap.sh name  -> scratchpad/name.png (portrait 540x960)
S="C:/Users/LENOVO/AppData/Local/Temp/claude/c228b2434bae1101/339da66d-cb4e-471a-bdfc-1d71529c0ecf/scratchpad"
cd "$(dirname "$0")/.." && unity command capture game_view --width 540 --height 960 --output-path "$S/$1.png" 2>&1 | grep -i -E "error|warn" ; echo "$S/$1.png"
