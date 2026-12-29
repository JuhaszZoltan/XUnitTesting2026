#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a PDF, valamint a kapott programok és a minták egy zipben.
# A PDF hivatkozásai a kiadás címkéjére mutatnak (v<verzió>).
# A zip a legutóbbi commitból készül, ezért commit után futtasd.
# használat: sh tools/release.sh 0.11.1
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
NOTES_REF="v$VERSION" sh tools/build.sh
rm -rf release && mkdir release
cp xunit-testing-notes.pdf "release/XUnitTestingNotes2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/XUnitTestingFiles2026ByJZv$VERSION.zip" HEAD given-programs samples
ls -l release
