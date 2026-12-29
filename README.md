# Egységtesztelés xUnittal

Jegyzet és feladatgyűjtemény C# programok automatikus teszteléséhez, .NET 10-hez. Az első `[Fact]`-től a tesztelhető programszerkezeten át a tesztvezérelt fejlesztésig és a tesztdokumentációig vezet, konzolos és Windows Forms programokon. Annak szól, aki metódust és egyszerű osztályt már írt C#-ban; tesztelni még nem kell tudnia.

**Verzió:** [0.11.1](https://github.com/JuhaszZoltan/XUnitTesting2026/releases/tag/v0.11.1) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

**Legfrissebb verzió:** <https://github.com/JuhaszZoltan/XUnitTesting2026/releases/latest>

A kiadás oldaláról két fájl tölthető le (a név végén a verziószám áll):

- `XUnitTestingNotes2026ByJZv….pdf`: a jegyzet;
- `XUnitTestingFiles2026ByJZv….zip`: a feladatok fájljai, vagyis a `given-programs` és a `samples` mappa.

## Jegyzet

[xunit-testing-notes.md](xunit-testing-notes.md)

| Rész | Fejezet | Téma | Állapot |
|---|---|---|---|
| I. A tesztírás eszközei | 01 | Az első tesztek: `[Fact]`, `Assert.Equal`, a piros teszt olvasása | lektorálásra vár |
|  | 02 | Sok eset, egy teszt: `[Theory]`, határérték, döntési tábla | lektorálásra vár |
|  | 03 | A megfelelő `Assert`: szöveg, lista, objektum | lektorálásra vár |
|  | 04 | Kivételek tesztelése: `Assert.Throws`, változatlan állapot | lektorálásra vár |
|  | 05 | A tesztosztály felépítése: közös előkészítés, önálló tesztek | lektorálásra vár |
| II. Tesztelhető program | 06 | Kiszervezés a felületről: konzol és Windows Forms | lektorálásra vár |
|  | 07 | Idő és véletlen a tesztben | lektorálásra vár |
|  | 08 | Fájl és adatbázis a tesztben | lektorálásra vár |
| III. Munkamódszer | 09 | Előbb a teszt: tesztvezérelt fejlesztés | lektorálásra vár |
|  | 10 | Hibajavítás teszttel, kódlefedettség | lektorálásra vár |
|  | 11 | Záró projekt és tesztdokumentáció | lektorálásra vár |

A jegyzet végén fogalomtár áll. Aki kevés időt szán rá, annak a jegyzet eleje („Hogyan használd?”) rövid utat javasol.

A legtöbb feladat a [C# konzolos programozás](https://github.com/JuhaszZoltan/CSharpConsole2026) jegyzet egyik programjából indul ki. A kezdéshez elég annak első nyolc fejezete; később további részek is kellenek, például a kivételkezelés vagy a több projektből álló program. Hogy pontosan mi, azt a fejezetek **Előfeltétel** sora mondja meg. A Web API végpontjainak teszteléséről az [ASP.NET Core Web API](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) jegyzet 9. fejezete szól.

A teszt akkor jó, ha a hibás programnál elbukik. Ezért szinte minden feladat arra is kér, hogy rontsd el a programot, és nézd meg, észreveszi-e valamelyik teszt. A feladatokhoz nincs mintamegoldás: a leírás és az **Ellenőrizd** táblázat együtt megmutatja, mikor jó a munkád.

## Mintaprogramok

A [samples](samples/) mappában a jegyzetben szereplő programok teljes kódja van, megjegyzésekkel, feladatonként egy megnyitható `.slnx` fájllal. A jegyzet darabonként magyarázza őket, és fájlnévvel, sorszámmal hivatkozik rájuk. A tesztprojektben az a teszt van benne, amelyet a szöveg megmutat, vagy az első; a többi a feladat.

## Amit még nem próbáltunk ki

A mintakódok és a tesztek lefutottak, a Visual Studio néhány ablakát azonban eddig csak a Microsoft leírása alapján írtuk le: a *Generate…* menüpontokat (9.1), a *Run Tests After Build* beállítást (9.4), a teszt hibakeresését a *Test Explorer* ablakból (10.2) és a kódlefedettség ablakát (10.3). Ha nálad mást mutat, a feladat attól még megoldható.

## Mappaszerkezet

```text
XUnitTesting2026/
├── xunit-testing-notes.md    a jegyzet (a forrás, ebből készül a PDF)
├── given-programs/           a fejezetvégi „Kapott program” feladatok fájljai
│   └── README.md             melyik mappa melyik fejezethez tartozik
├── samples/                  a jegyzet mintaprogramjai, feladatonként egy mappában
│   └── README.md             melyik minta melyik feladathoz tartozik
├── img/                      az iskolák címere a borítóhoz és két képernyőkép
├── tools/
│   ├── build.sh              a PDF újraépítése
│   ├── release.sh            a kiadás két letölthető fájlja a release mappába
│   └── pdf/                  Markdown → HTML (pandoc) → PDF (Chromium): szkriptek és stíluslapok
├── CHANGELOG.md
├── LICENSE                   CC BY-NC-SA 4.0, teljes szöveg
└── README.md
```

A `<!-- pdf-… -->` megjegyzések csak a PDF-építést vezérlik, a Markdown nézetben nem látszanak.

## A feladatok kipróbálása

Kell hozzá a [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) és a Visual Studio 2026 a *.NET desktop development* munkacsomaggal. A tesztprojekt az *xUnit Test Project* sablonnal készül, az xUnit csomagjait a sablon adja a projekthez. Külön telepítendő csomag (NuGet package) csak a 8.4 feladathoz kell: a `Microsoft.Data.Sqlite`.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) betűtípus.

```sh
sh tools/build.sh
```

Az eredmény a `xunit-testing-notes.pdf`, amelyet a `.gitignore` kihagy a repóból.

## Verziószámozás

A verziószám a [Semantic Versioning](https://semver.org/lang/hu/) szerkezetét követi (MAJOR.MINOR.PATCH), egy jegyzetre alkalmazva:

- **MAJOR:** az 1.0 akkor jelenik meg, amikor mind a tizenegy fejezet lektorált. Utána akkor nő, ha a jegyzet felépítése alapjaiban változik.
- **MINOR:** az 1.0 előtt az elkészült fejezetek száma (tizenegy fejezet: 0.11); utána új fejezet vagy függelék.
- **PATCH:** javítás, pontosítás, tördelés, új fejezet nélkül.

A változások részletei a [CHANGELOG.md](CHANGELOG.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült a [BMSZC Verebélÿ László Technikum](https://www.verebelyszki.hu/) | [NMSZC Szent-Györgyi Albert Technikum](https://szentgyorgyi-nmszc.hu/) számára.

## Licenc

[Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). Szabadon felhasználható és átdolgozható nem kereskedelmi célra, a szerző megnevezésével, és az átdolgozás is csak ugyanezzel a licenccel adható tovább. A teljes szöveg a [LICENSE](LICENSE) fájlban van.
