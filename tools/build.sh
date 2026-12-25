#!/bin/sh
# A jegyzet PDF-jének elkészítése.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh xunit-testing-notes.md \
  "Egységtesztelés xUnittal" "Jegyzet és feladatgyűjtemény C# programok automatikus teszteléséhez" "Egységtesztelés xUnittal"
echo "kész: xunit-testing-notes.pdf"
