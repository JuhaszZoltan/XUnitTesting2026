# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [0.11.2] – 2026-12-29

Apró pontosítások azoknak, akik a szövegből gépelik be a kódot; a feladatok és a várt eredmények nem változtak.

### Javítva

- 6.1: kiderül, miért kell a `using Invoice.Core;` sor az ablak és a tesztosztály fájljának elejére.
- 6.2 (`TripPlan`): a kódban látszik a `namespace Trip.Core;` sor is, enélkül a főprogram nem fordult.
- 8.2: a lépés megmondja, hogy a `7.0` értékelés a kiírt szövegben `7`.
- A jegyzet eleje, „Jelölések és szabályok”: mely sorok maradnak ki a szövegből, és hol találod meg őket.

## [0.11.1] – 2026-12-29

A teljes programok a szövegből a `samples` mappába kerültek; a feladatok, a kérdések és a várt eredmények nem változtak.

### Hozzáadva

- `samples`: a feladatok, az összefoglalások és a „Zöld vagy piros?” kérdések programjai, megjegyzésekkel, 56 megnyitható mintában. A kiadás zipjében is benne vannak.
- A szövegben a fájlnevek hivatkozások a mintákra és a kapott programokra; a PDF-ben a kiadás fájljaira mutatnak.

### Módosítva

- 1.4 (`Book`), 3.3 (`Library`), 6.3 (`CoffeeOrder`), 7.1 (`Game`), 7.3 (`OrderDesk`) és 8.4 (`RentalDb`): a tesztelt osztály kódja rövidebb, külön magyarázott darabokban áll.
- „Zöld vagy piros?” az 1., 3., 4. és 5. fejezetben, valamint a 9.4 (`CopyShop`): a hosszú osztály két részletben olvasható.
- „Kapott program” az 1–10. fejezet végén: a szövegben a szabály olvasható, a program kódja a `given-programs` mappából nyitható meg.
- A jegyzet eleje, „Jelölések és szabályok”: hogyan használd a mintákat és a kapott programokat.

## [0.11] – 2026-12-25

Az első kiadás: mind a tizenegy fejezet és a fogalomtár kész, lektorálásra vár.

### Hozzáadva

- 01–05. fejezet, a tesztírás eszközei: az első tesztek és a piros teszt olvasása; `[Theory]`, határérték, döntési tábla; szövegek, listák, objektumok összehasonlítása; kivételek; közös előkészítés, takarítás, egymástól független tesztek.
- 06–08. fejezet, tesztelhető program: a számolás kiszervezése konzolos és Windows Forms programból; idő és véletlen; fájl és SQLite adatbázis a tesztben.
- 09–11. fejezet, munkamódszer: tesztvezérelt fejlesztés; hibajavítás teszttel, kódlefedettség; záró projekt teszttervvel, hibajegyekkel és tesztjegyzőkönyvvel.
- Rövid út a jegyzet elején azoknak, akiknek kevés az idejük.
- Fogalomtár a jegyzet végén.
- `given-programs`: a fejezetvégi feladatok kapott programjai, a kiadás mellől egy zipben is letölthetők.

[0.11.2]: https://github.com/JuhaszZoltan/XUnitTesting2026/compare/v0.11.1...v0.11.2
[0.11.1]: https://github.com/JuhaszZoltan/XUnitTesting2026/compare/v0.11...v0.11.1
[0.11]: https://github.com/JuhaszZoltan/XUnitTesting2026/releases/tag/v0.11
