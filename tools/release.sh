#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a PDF és a feladatok fájljai egy zipben.
# A zip a legutóbbi commitból készül, ezért commit után futtasd.
# használat: sh tools/release.sh 0.11.0
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
sh tools/build.sh
rm -rf release && mkdir release
cp xunit-testing-notes.pdf "release/XUnitTestingNotes2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/XUnitTestingFiles2026ByJZv$VERSION.zip" HEAD given-programs
ls -l release
