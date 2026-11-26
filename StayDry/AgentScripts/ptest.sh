#!/bin/sh
# usage: ptest.sh [filter]  -> runs PlayMode tests async and prints summary + failures
cd "$(dirname "$0")/.."
if [ -n "$1" ]; then unity command test run --mode playmode --async-tests true --filter "$1" >/dev/null 2>&1; else unity command test run --mode playmode --async-tests true >/dev/null 2>&1; fi
timeout 5 tail -f /dev/null
for i in $(seq 1 60); do s=$(unity command test status 2>&1); echo "$s" | grep -q "status: completed" && break; timeout 10 tail -f /dev/null; done
echo "$s" | grep -oE 'summary: \{[^}]*\}'
echo "$s" | grep -oE '"fullName":"[^"]*","status":"Failed","duration":[0-9.]*,"message":"[^"]{0,300}' | sed 's/"duration":[0-9.]*,//'
