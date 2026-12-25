# Egységtesztelés xUnittal

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school cover-two">
<div class="cover-inst">
<img src="img/crest-verebely.png" alt="A Verebélÿ László Technikum címere">
<p>Budapesti Műszaki Szakképzési Centrum<br><strong><a href="https://www.verebelyszki.hu/">Verebélÿ László Technikum</a></strong></p>
</div>
<div class="cover-inst cover-inst-right">
<img src="img/crest-szentgyorgyi.png" alt="A Szent-Györgyi Albert Technikum címere">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
</div>
<p class="cover-title">Egységtesztelés xUnittal</p>
<p class="cover-sub">Jegyzet és feladatgyűjtemény C# programok automatikus teszteléséhez · .NET 10</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről: célok és elvek

**Mi a cél?** Aki végigdolgozza, a saját C# programjaihoz olyan teszteket ír, amelyek megtalálják a hibát, és megmutatják, hol van. Közben megtanul úgy programot írni, hogy azt tesztelni is lehessen: a számolás külön osztályba kerül, a felület (konzol, ablak) csak kérdez és kiír.

**Kinek szól?** Annak, aki a [C# konzolos programozás](https://github.com/JuhaszZoltan/CSharpConsole2026) jegyzetből (a továbbiakban: **C#-jegyzet**) legalább az első nyolc fejezetet ismeri: metódust és egyszerű osztályt már írt. A későbbi fejezetekhez több is kell belőle, például a kivételkezelés; ezt mindig a fejezet **Előfeltétel** sora mondja meg. Tesztelni még nem kell tudnia.

**Hogyan épül fel?**

- **Ismert programokat tesztelünk.** A legtöbb feladat a C#-jegyzet egyik programjából indul ki: a szökőévből, a könyvtárból, az uszodabelépőből. A program feladatát már érted, így csak a tesztelés az új. Ha a saját megoldásod nincs meg, semmi baj: a tesztelt osztály teljes kódja itt van.
- **Minden feladat egy-két új elemet hoz**, minden más már ismert.
- **A teszt akkor jó, ha a hibás programnál elbukik.** Ezért szinte minden feladatban szándékosan elrontod a programot, és megnézed, észreveszi-e valamelyik teszt.
- **Három részből áll.** Az első rész a tesztírás eszközeit adja (01–05.), a második a tesztelhető programszerkezetet, konzolos és Windows Forms programokon (06–08.), a harmadik a munkamódszert: mikor és mire írj tesztet (09–11.).
- Mintamegoldás nincs. A leírás és az **Ellenőrizd** táblázat együtt megmondja, mikor jó a munkád.

**Miért xUnit?** Benne van a Visual Studio sablonjai között (*xUnit Test Project*), ingyenes, és a .NET-es projektekben az egyik legelterjedtebb tesztkeretrendszer (test framework). Aki egy ilyen keretrendszert ismer, a másik kettőt, az NUnitot és az MSTestet is hamar megtanulja: a szavak mások, a gondolat ugyanaz.

**Milyen ipari gyakorlatra készít fel?** Arra, hogy a kódhoz teszt tartozik; hogy a javított hiba tesztet kap, és nem tér vissza észrevétlenül; hogy a tesztek neve leírja, mit tud a program; és arra, hogy egy átalakítás után nem reméled, hanem tudod, hogy minden működik.

<!-- pdf-page-break -->

## Fejezetek

| Rész | Fejezet | Téma | Állapot |
|---|---|---|---|
| I. A tesztírás eszközei | 01 | Az első tesztek: `[Fact]`, `Assert.Equal`, a piros teszt olvasása | lektorálásra&nbsp;vár |
|  | 02 | Sok eset, egy teszt: `[Theory]`, határérték, döntési tábla | lektorálásra&nbsp;vár |
|  | 03 | A megfelelő `Assert`: szöveg, lista, objektum | lektorálásra&nbsp;vár |
|  | 04 | Kivételek tesztelése: `Assert.Throws`, változatlan állapot | lektorálásra&nbsp;vár |
|  | 05 | A tesztosztály felépítése: közös előkészítés, önálló tesztek | lektorálásra&nbsp;vár |
| II. Tesztelhető program | 06 | Kiszervezés a felületről: konzol és Windows Forms | lektorálásra&nbsp;vár |
|  | 07 | Idő és véletlen a tesztben | lektorálásra&nbsp;vár |
|  | 08 | Fájl és adatbázis a tesztben | lektorálásra&nbsp;vár |
| III. Munkamódszer | 09 | Előbb a teszt: tesztvezérelt fejlesztés | lektorálásra&nbsp;vár |
|  | 10 | Hibajavítás teszttel, kódlefedettség | lektorálásra&nbsp;vár |
|  | 11 | Záró projekt és tesztdokumentáció | lektorálásra&nbsp;vár |

A Web API végpontjainak teszteléséről az [ASP.NET Core Web API jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) 9. fejezete szól.

## Hogyan használd?

A fejezetek elején a táblázat megmondja, miről szól a fejezet (**Témakör**), mit kell hozzá tudnod (**Előfeltétel**), és melyek a **törzsfeladatok**: ezeket mindenkinek meg kell oldania.

**Ha kevés az időd,** ezt az utat járd végig: 01–04. fejezet, 06. fejezet, 7.2, 8.1, 10.1 és 10.3 feladat, végül a 11. fejezet. Ennyivel már bármelyik saját programodhoz tudsz tesztet és tesztdokumentációt készíteni. A 05., a 07–08. fejezet többi része és a 09. fejezet később is pótolható.

Egy feladat felépítése:

1. **Cél**: mit fogsz tesztelni, és mire jó.
2. **A tesztelt osztály**: a program, amelyhez a tesztek készülnek.
3. **Új elem**: amit ebben a feladatban tanulsz.
4. **Működés**: lépésről lépésre, mit csinálj.
5. **Ellenőrizd**: mit kell látnod. A táblázat egy része arra kér, hogy **rontsd el** a programot. Ezeket a sorokat ne hagyd ki: ebből derül ki, ér-e valamit a teszted. A kipróbálás után mindig állítsd vissza a jó változatot (Ctrl+Z).
6. **Továbbfejlesztési lehetőségek**: ötletek, ha maradt időd.

A **„Jó tudni”** doboz gyakorlati tanács, a sárgás hátterű **„Háttér”** doboz olvasnivaló; a feladatokhoz egyik sem kell. A fejezetek végén **összefoglalás** áll egy rövid mintával, utána **„Zöld vagy piros?”** kérdések (fejben futtatod a teszteket), egy **kapott program**, amelyben hibák vannak, végül **gyakorló feladatok**.

### Jelölések és szabályok

| Jelölés | Jelentés |
|---|---|
| `C#-jegyzet 8.6` | a C# konzolos programozás jegyzet 8.6 feladata |
| zöld teszt, piros teszt | sikeres, illetve elbukott teszt (ilyen színű jelet kap a Test Explorer ablakban) |
| `Expected`, `Actual` | elvárt és tényleges érték a hibaüzenetben |
| `…` a kódban | ide a saját kódod kerül |

- **Egy osztály, egy fájl;** a fájl neve egyezik az osztály nevével.
- **Minden fájl első sora `#nullable disable`**, ahogy a C#-jegyzetben. A mintákban ezt és a tesztfájlok `namespace` sorát csak az első feladatokban írjuk ki.
- **A kapott programok** a `given-programs` mappában vannak. A [legfrissebb kiadás](https://github.com/JuhaszZoltan/XUnitTesting2026/releases/latest) oldaláról egy zipben letölthetők (`XUnitTestingFiles2026ByJZv….zip`).

> **Jó tudni: ezeket látod a mintákban**
>
> <!-- pdf-breakable -->
>
> A tesztelt osztályokban néhány olyan elem is előfordul, amelyet a C#-jegyzet a 8. fejezet után tárgyal. A teszteléshez elég ennyit tudni róluk:
>
> | Elem | Mit jelent? | C#-jegyzet |
> |---|---|---|
> | `public class` | az osztályt másik projekt, így a tesztprojekt is eléri | 25.2 |
> | `public int Year { get; }` | kívülről csak olvasható adat; a konstruktor ad neki értéket | 18. fejezet |
> | `{ get; private set; }` | kívülről csak olvasható; az osztály saját metódusai átírhatják | 18. fejezet |
> | `private readonly List<…>` | az objektum saját listája: kívülről nem látszik, és másik listára nem cserélhető | 19.2 |
> | `static class`, `static` metódus | objektum nélkül, az osztály nevével hívható: `Grader.GradeFor(50)` | 20.2 |
> | `const`, `static readonly` | az egész osztály közös, változtathatatlan értéke | 20.3 |
> | `=>` a metódus vagy a tulajdonság nevénél | rövid alak: a nyíl utáni kifejezés az eredmény | 5.1, 8.3 |
> | `TimeOnly`, `DateOnly` | időpont dátum nélkül, dátum időpont nélkül: `new TimeOnly(18, 0)` | 12.1 |
> | `() => …` | lambdakifejezés: művelet, amelyet átadsz valakinek (a 04. fejezettől) | 12.1 |

<!-- pdf-page-break -->

# 01 – Az első tesztek

| | |
|---|---|
| **Témakör** | mire jó az automatikus teszt; tesztprojekt készítése; `[Fact]`, `Assert.Equal`, `Assert.True`, `Assert.False`; a teszt három lépése és neve; a piros teszt olvasása; a semmit sem érő zöld teszt |
| **Előfeltétel** | C#-jegyzet: 2.2 (összetett feltétel), 05. fejezet (metódusok), 08. fejezet (osztály és objektum) |
| **Törzsfeladatok** | 1.2, 1.3, 1.4, 1.5 |
| **Becsült idő** | kb. 6 tanóra |

Írtál egy programot, elindítottad, beírtál két-három értéket, és jónak tűnt. Másnap átírtál benne egy feltételt. Újra kipróbálod mind a három értéket? És egy hét múlva, a tizedik módosítás után is?

Itt fárad el az ember, és itt nem fárad el a gép. Ebben a fejezetben a próbálgatást programmá alakítod: egyszer leírod, mit vársz, és onnantól a gép minden módosítás után, másodpercek alatt ellenőrzi.

**Olvasnivaló a fejezethez:** [Unit testing C# with xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit) (Microsoft Learn).

---

## 1.1 Szökőév kézzel és géppel

**Cél:** a C#-jegyzet 2.2 feladatának szökőévszabályát négy évszámmal próbálod ki, de nem te nézed meg az eredményt, hanem a program. Ehhez még semmilyen tesztkeretrendszer nem kell.

**A tesztelt osztály:**

```csharp
#nullable disable
public static class YearCalculator
{
    public static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
    }

    public static int FebruaryDays(int year)
    {
        return IsLeapYear(year) ? 29 : 28;
    }
}
```

**Minta kimenet:**

```text
rendben  2024: néggyel osztható
rendben  2026: néggyel nem osztható
rendben  1900: százzal is osztható
rendben  2000: 400-zal is osztható
```

> **Új elem: elvárt és tényleges érték**
>
> Kézi próbánál a fejedben van, hogy 2024 februárja 29 napos; a képernyőn megjelenik egy szám, és összeveted a kettőt. Mindkét szerepnek neve van:
>
> - **elvárt érték (expected value):** aminek ki kell jönnie. Nem a programból tudod, hanem a szabályból, a naptárból, a feladat szövegéből.
> - **tényleges érték (actual value):** amit a program adott.
>
> Ha a kettő egyezik, a próba sikeres. Ezt az összehasonlítást egy metódus is elvégzi:
>
> ```csharp
> static void Check(string name, int expected, int actual)
> {
>     if (expected == actual)
>     {
>         Console.WriteLine($"rendben  {name}");
>     }
>     else
>     {
>         Console.WriteLine($"HIBA     {name}: elvárt {expected}, tényleges {actual}");
>     }
> }
> ```

**Működés:**

1. Készíts `LeapYear` nevű konzolos projektet, benne a `YearCalculator` osztállyal. Az osztály legyen `public`.
2. Írd meg a `Program.cs` fájlba a `Check` metódust, és hívd meg mind a négy évszámra. Az elvárt értéket **te** írod be: `Check("2024: néggyel osztható", 29, YearCalculator.FebruaryDays(2024));`.
3. Futtasd a programot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Elindítod a programot | négy `rendben` sor |
| A `YearCalculator` osztályban kitörlöd a feltétel végéről a 400-as szabályt (a „vagy” jellel együtt) | az utolsó sor: `HIBA     2000: 400-zal is osztható: elvárt 29, tényleges 28`; a többi `rendben` |
| Elvárt értéknek ezt írod: `YearCalculator.FebruaryDays(2000)` | mindig `rendben`, hibás programnál is: a programot önmagával hasonlítottad össze |

**Továbbfejlesztési lehetőségek:**

- A program végén jelenjen meg az összesítés: hány próba volt, és hány hibás.
- Mi történik, ha az egyik próba közben kivétel keletkezik? Lefut a többi?

---

## 1.2 Az első xUnit-teszt

**Cél:** ugyanaz a négy próba, most az xUnit tesztkeretrendszerrel. A tesztek külön projektbe kerülnek, így a kész programban nem lesz nyomuk.

**A tesztelt osztály:** az 1.1 feladat `YearCalculator` osztálya, változtatás nélkül.

> **Új elem: egységteszt, `[Fact]`, `Assert.Equal`**
>
> <!-- pdf-breakable -->
>
> Az **egységteszt (unit test)** egy kis metódus, amely a program egy darabját (többnyire egyetlen metódusát) kipróbálja, és maga dönti el, jó-e az eredmény.
>
> ```csharp
> #nullable disable
> namespace LeapYear.Tests;
>
> public class YearCalculatorTests
> {
>     [Fact]
>     public void FebruaryDays_DivisibleBy4_Returns29()
>     {
>         Assert.Equal(29, YearCalculator.FebruaryDays(2024));
>     }
> }
> ```
>
> - **`[Fact]`** jelzi, hogy a metódus teszt. A szögletes zárójeles jelölés neve attribútum (attribute): címke a kódon, amelyet a tesztfuttató program keres. A *fact* szó tényt jelent: valamit, aminek mindig igaznak kell lennie.
> - **`Assert.Equal(elvárt, tényleges)`** az 1.1 feladat `Check` metódusának párja. Ha a két érték egyezik, nem történik semmi. Ha nem, a teszt megáll és elbukik.
> - **A tesztosztály és a tesztmetódus `public`.** A metódus `void`, és nincs paramétere.
> - **A tesztosztály neve** a tesztelt osztályé, a végén `Tests`.
> - **A teszt neve** három részből áll: *metódus_helyzet_elvárás*. A fenti név azt mondja: a `FebruaryDays` metódus néggyel osztható évre 29-et ad.
> - **Főprogram nincs.** A teszteket nem te hívod meg, hanem a keretrendszer: megkeresi az összes `[Fact]` jelű metódust, és mindet lefuttatja.
>
> Bővebben: [egységtesztelés xUnittal](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit)

**Működés:**

1. Nyisd meg a `LeapYear` megoldást. A *Solution Explorer* ablakban jobb klikk a megoldáson (a legfelső soron) → *Add → New Project…* → **xUnit Test Project**. A neve a programé és a `.Tests` végződés: `LeapYear.Tests`.
2. A tesztprojektnek látnia kell a programot: jobb klikk a `LeapYear.Tests` projekten → *Add → Project Reference…*, és pipáld ki a `LeapYear` projektet.
3. A sablon `UnitTest1.cs` fájlját nevezd át `YearCalculatorTests.cs` névre, és nézd meg, hogy az osztály neve is `YearCalculatorTests` lett-e. Az első sor itt is `#nullable disable`; a `namespace` sort hagyd meg.
4. Írd meg a négy tesztet. A nevük: `FebruaryDays_DivisibleBy4_Returns29`, `FebruaryDays_NotDivisibleBy4_Returns28`, `FebruaryDays_DivisibleBy100_Returns28`, `FebruaryDays_DivisibleBy400_Returns29`.
5. Futtasd őket: *Test → Run All Tests*. Az eredményt a *Test Explorer* ablak mutatja.
6. A `Program.cs` fájlból törölheted a `Check` metódust és a hívásait: a munkáját átvették a tesztek.

> **Jó tudni: a tesztprojekt a Visual Studióban**
>
> <!-- pdf-breakable -->
>
> ![Az Add a new project ablak. A szűrőkben a nyelv C#, a projekttípus Test (1); a sablon az xUnit Test Project (2).](img/shot-12-xunit-template.jpg)
>
> - A sablont a keresőben is megtalálod: `xunit`. A listában van más nyelvű változat is: a C# jelűt válaszd. Az *MSTest Test Project* és az *NUnit Test Project* másik két tesztkeretrendszer.
> - A tesztprojekt nem önálló program: a *Start* gombbal továbbra is a `LeapYear` indul.
>
> ![A Test Explorer a C#-jegyzet 25.3 feladatának tesztjeivel. Fent a számlálók: 9 teszt, 9 sikeres, 0 elbukott. Alatta a fa: tesztprojekt, névtér, tesztosztály, teszt.](img/shot-13-test-explorer.jpg)
>
> - A *Test Explorer* fájában a tesztprojekt, a névtér, a tesztosztály és a teszt neve áll. A zöld pipa sikeres, a piros kereszt elbukott tesztet jelöl.
> - Parancssorból a megoldás mappájában a `dotnet test` parancs futtatja ugyanezeket. Az összesítő sora így kezdődik (utána a tesztprojekt neve áll, az idő gépenként más):
>
> ```text
> Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 155 ms
> ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 4 sikeres teszt |
| Az egyik teszt elől kitörlöd a `[Fact]` sort | csak 3 teszt fut le, és mind zöld. A fordító figyelmeztet (`xUnit1013`), de hibát nem jelez: mindig nézd meg a darabszámot is! |
| Kiveszed a `public` szót a `YearCalculatorTests` elől | fordítási hiba (`xUnit1000`): a tesztosztálynak nyilvánosnak kell lennie |
| Kiveszed a `public` szót a `YearCalculator` elől | fordítási hiba (`CS0122`): a tesztprojekt nem éri el az osztályt |

**Továbbfejlesztési lehetőségek:**

- Írj tesztet az `IsLeapYear` metódusra is. Mit írsz elvárt értéknek?
- Futtass egyetlen tesztet: jobb klikk a nevén a *Test Explorer* ablakban → *Run*.

> **Jó tudni: xUnit v2 és v3**
>
> A Visual Studio .NET 10-es sablonja az xUnit 2-es változatát teszi a projektbe (`xunit` 2.9.3). A NuGet csomagkezelőben ez a csomag „legacy” (régi) jelölést kap, és az újabb, `xunit.v3` nevű csomagot ajánlja helyette: a 2-es változat már csak biztonsági javítást kap. A tananyag a sablont követi. A jegyzet tesztjei a 3-as változattal is lefutnak (egyetlen `using` sor különbözik, az 5.4 feladatban), így amit itt megtanulsz, az új projektben is használható.

---

## 1.3 Piros teszt

**Cél:** a tesztek akkor érnek valamit, ha szólnak. Szándékosan elrontod a programot, és megtanulod kiolvasni a hibaüzenetből, mi romlott el.

**A tesztelt osztály:** az 1.2 feladat megoldása.

> **Új elem: az elbukott teszt üzenete**
>
> <!-- pdf-breakable -->
>
> Ha a szökőévszabályból kimarad a 400-as rész, ezt látod a *Test Explorer* alsó részében (vagy a `dotnet test` kimenetében):
>
> ```text
> LeapYear.Tests.YearCalculatorTests.FebruaryDays_DivisibleBy400_Returns29
>   Error Message:
>    Assert.Equal() Failure: Values differ
> Expected: 29
> Actual:   28
>   Stack Trace:
>      at LeapYear.Tests.YearCalculatorTests.FebruaryDays_DivisibleBy400_Returns29()
>         in …\LeapYear.Tests\YearCalculatorTests.cs:line 27
> ```
>
> Ebben a sorrendben olvasd:
>
> 1. **A teszt neve:** a 400-zal osztható évnél van baj. Ha a név jó, sokszor ennyi elég.
> 2. **`Expected` és `Actual`:** 29-et vártunk, 28 jött.
> 3. **A veremnyom (stack trace):** melyik fájl hányadik sorában állt meg a teszt. A Visual Studióban rákattintva odaugrik a szerkesztő.
>
> Egy piros teszt háromfélét jelenthet:
>
> | Mi a hibás? | Miből látod? | Mit javítasz? |
> |---|---|---|
> | a program | az elvárt érték a szabály szerint jó | a programot |
> | a teszt | az elvárt értéket te írtad el | a tesztet |
> | a szabály változott | régen jó volt, de most más kell | mindkettőt, ebben a sorrendben: előbb a tesztet, aztán a programot |
>
> Egy dolgot **sose tegyél**: ne írd át az elvárt értéket csak azért, hogy a teszt zöld legyen. Előbb számold ki kézzel, mi a jó eredmény.

**Működés:**

1. Az `IsLeapYear` metódusból töröld ki: `|| year % 400 == 0`. Mielőtt futtatnád a teszteket, **tippeld meg**, melyik lesz piros.
2. Futtasd a teszteket, és keresd meg az üzenetben a három részt.
3. Állítsd vissza a szabályt, és futtasd újra: megint négy zöld.
4. Végezd el az **Ellenőrizd** táblázat többi próbáját is. Mindig egyszerre csak egy dolgot ronts el.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A 400-as szabály nélkül | 1 piros, 3 zöld: `Expected: 29`, `Actual: 28` |
| Ugyanez, de a tesztben fordított sorrend: `Assert.Equal(YearCalculator.FebruaryDays(2000), 29)` | `Expected: 28`, `Actual: 29`: az üzenet félrevezet. A fordító figyelmeztet is rá (`xUnit2000`) |
| Jó programnál az 1900-as tesztben 29-et írsz elvárt értéknek | 1 piros: `Expected: 29`, `Actual: 28`. Az üzenet ugyanolyan, mint az első sorban, de most a **teszt** hibás |
| A `FebruaryDays` törzse: `return DateTime.DaysInMonth(year, 2);`, a 2000-es tesztben pedig 0-t adsz át évnek | piros teszt, `Expected` és `Actual` nélkül: `System.ArgumentOutOfRangeException : Year must be between 1 and 9999. (Parameter 'year')` A metódus kivételt dobott, összehasonlításig el sem jutott |
| Lehagysz egy pontosvesszőt | fordítási hiba: egyetlen teszt sem indul el |

**Továbbfejlesztési lehetőségek:**

- A `DateTime.DaysInMonth` a .NET saját metódusa. Cseréld ki rá a `FebruaryDays` törzsét, és futtasd az eredeti négy tesztet. Mit bizonyít, ha mind zöld?
- Rontsd el a szabályt úgy, hogy két teszt legyen piros.

> **Háttér: honnan jön a „bug” szó?**
>
> A programhibát angolul *bug*-nak (bogárnak) hívják. A szó régebbi a számítógépnél: Thomas Edison már 1878-ban ezt írta a találmányaiban felbukkanó apró bajokra, éppen egy Puskás Tivadarnak küldött levélben. A leghíresebb bogár azonban valódi volt: 1947-ben a Harvard Egyetem Mark II számítógépének kezelői egy molylepkét találtak a gép egyik kapcsolójában. Beragasztották a naplóba, és ezt írták mellé: „First actual case of bug being found”, vagyis: az első eset, hogy tényleg bogarat találtunk. A tréfa csak azért működött, mert a szót már mindenki ismerte. A történetet Grace Hopper, a programozás egyik úttörője tette híressé. A hibakeresés angol neve azóta is *debugging*: bogártalanítás.

---

## 1.4 Könyvtári könyv

**Cél:** eddig egy számoló metódust teszteltél. Most egy olyan osztály jön, amelynek **állapota** van: a C#-jegyzet 8.6 feladatának könyve, amelyet ki lehet kölcsönözni és vissza lehet hozni. Hat teszt írja le, hogyan kell viselkednie.

**A tesztelt osztály:**

```csharp
#nullable disable
public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public bool IsBorrowed { get; private set; }
    public int BorrowCount { get; private set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public bool Borrow()
    {
        if (IsBorrowed)
        {
            return false;
        }
        IsBorrowed = true;
        BorrowCount++;
        return true;
    }

    public bool Return()
    {
        if (!IsBorrowed)
        {
            return false;
        }
        IsBorrowed = false;
        return true;
    }

    public override string ToString()
    {
        string state = IsBorrowed ? " – kölcsönözve" : "";
        return $"{Author}: {Title} ({Year}){state}";
    }
}
```

> **Új elem: előkészítés, végrehajtás, ellenőrzés; `Assert.True`, `Assert.False`**
>
> <!-- pdf-breakable -->
>
> Egy objektum teszteléséhez először létre kell hozni, és a kívánt állapotba kell vinni. A teszt ezért három lépésből áll. Angol nevük kezdőbetűiről ez az AAA-minta:
>
> ```csharp
> [Fact]
> public void Borrow_AlreadyBorrowed_IsRefused()
> {
>     // Arrange
>     Book book = new("Tüskevár", "Fekete István", 1957);
>     book.Borrow();
>
>     // Act
>     bool success = book.Borrow();
>
>     // Assert
>     Assert.False(success);
>     Assert.Equal(1, book.BorrowCount);
> }
> ```
>
> - **Előkészítés (arrange):** legyen egy könyv, amelyet már kikölcsönöztek. Az első `Borrow` hívás itt csak előkészület.
> - **Végrehajtás (act):** az az **egy** hívás, amelyet vizsgálsz. A nevét a teszt neve is tartalmazza.
> - **Ellenőrzés (assert):** jó-e, amit visszaadott, és jó-e az objektum állapota utána.
>
> Két új ellenőrzés: az **`Assert.True(érték)`** akkor sikeres, ha az érték igaz, az **`Assert.False(érték)`** akkor, ha hamis. Logikai értékhez ezeket használd, ne ezt: `Assert.Equal(true, success)`.
>
> Figyeld meg, hogy **minden teszt saját könyvet készít.** A tesztek sorrendjére nem számíthatsz, ezért egyik sem építhet arra, amit egy másik csinált.
>
> A lépéseket jelölő megjegyzés az elején segít; később elég egy üres sor a három rész között.
>
> Bővebben: [a jó egységteszt jellemzői](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices)

**Működés:**

1. Készíts `SchoolLibrary` nevű konzolos projektet a `Book` osztállyal, és mellé `SchoolLibrary.Tests` tesztprojektet, ahogy az 1.2 feladatban. (A projekt neve ne egyezzen egyetlen osztály nevével sem.)
2. Írd meg a hat tesztet a `BookTests` osztályba:

   | A teszt neve | Előkészítés | Végrehajtás | Ellenőrzés |
   |---|---|---|---|
   | `NewBook_IsNotBorrowed` | – | új könyv | nincs kikölcsönözve; a számláló 0 |
   | `Borrow_AvailableBook_Succeeds` | új könyv | `Borrow` | igazat ad; ki van kölcsönözve |
   | `Borrow_AlreadyBorrowed_IsRefused` | kikölcsönzött könyv | `Borrow` | hamisat ad; a számláló 1 marad |
   | `Return_BorrowedBook_Succeeds` | kikölcsönzött könyv | `Return` | igazat ad; nincs kikölcsönözve |
   | `Return_NotBorrowed_IsRefused` | új könyv | `Return` | hamisat ad |
   | `Borrow_AfterReturn_CountsBoth` | kikölcsönzött, majd visszahozott könyv | `Borrow` | a számláló 2 |

3. Futtasd a teszteket, aztán végezd el a rontásokat.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 6 sikeres |
| A `Return` metódusból kitörlöd: `IsBorrowed = false;` | 2 piros: a `Return_BorrowedBook_Succeeds` (`Expected: False`, `Actual: True`) és a `Borrow_AfterReturn_CountsBoth` (`Expected: 2`, `Actual: 1`) |
| A `Borrow` metódusban a `BorrowCount++;` sort az `if` **elé** teszed | 1 piros: a `Borrow_AlreadyBorrowed_IsRefused` (`Expected: 1`, `Actual: 2`) |
| Az `Assert.True(success);` helyére ezt írod: `Assert.Equal(true, success);` | zöld marad, de a fordító figyelmeztet (`xUnit2004`): logikai értékhez az `Assert.True` való |

**Továbbfejlesztési lehetőségek:**

- Az osztály konstruktorában cseréld fel a szerzőt és a címet. Mind a hat teszt zöld marad. Írj olyat, amelyik észreveszi.
- Kapjon a `Book` egy `Reserve` (előjegyzés) metódust. Írd le előbb a teszteseteit egy táblázatban, ahogy fent, és csak utána kódolj.

---

## 1.5 Becsapós zöld

**Cél:** ez a könyvosztály hibás, a négy tesztje mégis zöld. Kideríted, mi a baj a tesztekkel, és kijavítod őket, hogy megtalálják a hibákat.

**A tesztelt osztály:** az 1.4 feladat `Book` osztálya, két elrontott metódussal:

```csharp
public bool Borrow()
{
    BorrowCount++;
    if (IsBorrowed)
    {
        return false;
    }
    IsBorrowed = true;
    return true;
}

public bool Return()
{
    if (!IsBorrowed)
    {
        return false;
    }
    return true;
}
```

**A négy teszt:**

```csharp
public class SuspiciousTests
{
    [Fact]
    public void Test1()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Return();
    }

    [Fact]
    public void Return_BorrowedBook_Succeeds()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();

        Assert.True(book.Return());
    }

    [Fact]
    public void BorrowCount_StaysTheSame()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Borrow();

        int expected = book.BorrowCount;
        Assert.Equal(expected, book.BorrowCount);
    }

    [Fact]
    public void Borrow_Twice_CountIsTwo()
    {
        Book book = new("Tüskevár", "Fekete István", 1957);
        book.Borrow();
        book.Borrow();

        Assert.Equal(2, book.BorrowCount);
    }
}
```

> **Új elem: a semmit sem érő zöld teszt**
>
> A zöld szín csak annyit jelent, hogy **egyik ellenőrzés sem bukott el**. Négy gyakori ok, amiért egy teszt zöld, pedig a program hibás:
>
> | A hiba neve | Hogyan ismered fel? |
> |---|---|
> | önmagával hasonlít | az elvárt értéket a tesztelt program számolta ki |
> | nincs benne ellenőrzés | nincs `Assert` a tesztben: csak akkor bukna el, ha a program leállna |
> | a hibát írja elő | az elvárt érték a program kimenetéből van lemásolva, nem a szabályból |
> | keveset ellenőriz | a visszaadott értéket nézi, az objektum állapotát nem |
>
> A próba egyszerű: **rontsd el a programot.** Ha egyetlen teszt sem lesz piros, a teszted nem véd meg semmitől.

**Működés:**

1. Másold az 1.4 feladat megoldását egy új mappába, és írd át a `Borrow` és a `Return` metódust a hibás változatra. A `BookTests.cs` fájlt vedd ki a projektből, és tedd be a `SuspiciousTests` osztályt. Futtasd: 4 zöld.
2. Párosítsd össze a négy tesztet a táblázat négy sorával.
3. Írj helyettük két tesztet, amelyik a szabályt ellenőrzi: `Return_BorrowedBook_IsAvailableAgain` és `Borrow_AlreadyBorrowed_CountStaysOne`. Mindkettőnek **pirosnak** kell lennie.
4. Javítsd ki a `Book` osztályt. Most mindkettő zöld: ez a zöld már jelent valamit.
5. Tedd vissza a `BookTests.cs` fájlt is, és futtasd az összes tesztet.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A hibás osztály az eredeti négy teszttel | 4 zöld |
| A hibás osztály a két új teszttel | 2 piros: `Assert.False() Failure` (`Expected: False`, `Actual: True`) és `Assert.Equal() Failure` (`Expected: 1`, `Actual: 2`) |
| A javított osztály a két új teszttel | 2 zöld |
| A javított osztály az **eredeti** négy teszttel | a `Borrow_Twice_CountIsTwo` piros lesz: a hibát írta elő |

**Továbbfejlesztési lehetőségek:**

- Cserélj megoldást a padtársaddal: rontsd el egy helyen az ő `Book` osztályát úgy, hogy a tesztjei zöldek maradjanak. Ha sikerül, írjatok hozzá közösen egy új tesztet.

---

## Összefoglalás

- **Egységteszt:** kis metódus, amely a program egy darabját kipróbálja, és maga dönti el, jó-e az eredmény.
- **Tesztprojekt:** a program neve és `.Tests`; projekthivatkozás a programra. A tesztelt osztály, a tesztosztály és a tesztmetódus is `public`.
- **`[Fact]`** jelöli a tesztet. **`Assert.Equal(elvárt, tényleges)`**, logikai értékhez **`Assert.True`** és **`Assert.False`**.
- **Név:** *metódus_helyzet_elvárás*. **Három lépés:** előkészítés, végrehajtás (egyetlen művelet), ellenőrzés.
- **Piros teszt:** név, `Expected` és `Actual`, sor. A program, a teszt vagy a szabály változott? Döntsd el, mielőtt javítasz.
- **Zöld teszt:** csak akkor ér valamit, ha a hibás programnál piros lenne. Rontsd el, és nézd meg!

A fejezet mintái egy példában. Az osztály:

```csharp
public class WaterTank
{
    public int Capacity { get; }
    public int Liters { get; private set; }

    public WaterTank(int capacity)
    {
        Capacity = capacity;
    }

    public bool Fill(int liters)                       // csak akkor tölt, ha az egész belefér
    {
        if (Liters + liters > Capacity)
        {
            return false;
        }
        Liters += liters;
        return true;
    }
}
```

És a tesztjei:

```csharp
public class WaterTankTests                            // a tesztosztály nyilvános
{
    [Fact]                                             // ez a metódus teszt
    public void Fill_ExactlyFull_Succeeds()            // metódus_helyzet_elvárás
    {
        WaterTank tank = new(200);                     // Arrange: saját objektum
        tank.Fill(150);

        bool success = tank.Fill(50);                  // Act: egyetlen művelet

        Assert.True(success);                          // Assert: elvárt, tényleges
        Assert.Equal(200, tank.Liters);
    }

    [Fact]
    public void Fill_TooMuch_LevelStaysTheSame()
    {
        WaterTank tank = new(200);
        tank.Fill(150);

        bool success = tank.Fill(51);

        Assert.False(success);
        Assert.Equal(150, tank.Liters);
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Olvasónapló: a heti cél 100 oldal. Az `A`–`F` tesztek közül melyik zöld, melyik piros, és mit ír ki a piros? A pirosaknál a program hibás, vagy a teszt? Van-e olyan zöld teszt, amely semmit sem ér?

```csharp
public class ReadingDiary
{
    public const int WeeklyGoal = 100;

    public int Pages { get; private set; }

    public void Read(int pages)
    {
        Pages = Pages + pages;
    }

    public bool IsGoalReached()
    {
        return Pages > WeeklyGoal;
    }

    public int Missing()
    {
        return WeeklyGoal - Pages;
    }
}
```

```csharp
public class ReadingDiaryTests
{
    [Fact]
    public void A_NewDiary_IsZero()
    {
        ReadingDiary diary = new();

        Assert.Equal(0, diary.Pages);
    }

    [Fact]
    public void B_Read_Twice_AddsUp()
    {
        ReadingDiary diary = new();
        diary.Read(30);
        diary.Read(25);

        Assert.Equal(55, diary.Pages);
    }

    [Fact]
    public void C_IsGoalReached_ExactlyAtGoal()
    {
        ReadingDiary diary = new();
        diary.Read(100);

        Assert.True(diary.IsGoalReached());
    }

    [Fact]
    public void D_Missing_OverGoal_IsZero()
    {
        ReadingDiary diary = new();
        diary.Read(120);

        Assert.Equal(0, diary.Missing());
    }

    [Fact]
    public void E_Missing_NothingRead()
    {
        ReadingDiary diary = new();
        diary.Missing();
    }

    [Fact]
    public void F_Read_AfterTestB()
    {
        ReadingDiary diary = new();
        diary.Read(10);

        Assert.Equal(65, diary.Pages);
    }
}
```

## Kapott program: raktári termék

A C#-jegyzet 8.5 feladatának árukészletéből készült. A `StockItem.cs` és a `StockItemTests.cs` a jegyzet `given-programs/ch01-stock-item` mappájában van. **A tesztek jók, a program két helyen hibás.**

```csharp
// Raktári termék. A szabály:
//   - rendelni kell, ha a készlet 5 db alatt van;
//   - annyit kell rendelni, hogy a készlet 15 db legyen;
//   - amiből nem kell rendelni, annál a rendelendő mennyiség 0.
public class StockItem
{
    public const int MinStock = 5;
    public const int TargetStock = 15;

    public string Name { get; }
    public int Stock { get; }

    public StockItem(string name, int stock)
    {
        Name = name;
        Stock = stock;
    }

    public bool NeedsOrder()
    {
        return Stock <= MinStock;
    }

    public int OrderAmount()
    {
        return TargetStock - Stock;
    }
}
```

**Előbb értsd meg:**

1. Nézd meg a `StockItemTests.cs` fájlban az öt teszt **nevét**, a törzsüket még ne. Melyik szabályhoz melyik teszt tartozik?
2. Hány darabot kell rendelni abból, amiből 4, 5, illetve 17 darab van? A szabályból számold ki, ne a kódból.
3. Futtatás nélkül: melyik két teszt lesz piros?

**Módosítsd:**

1. Készíts `StockRoom` projektet és `StockRoom.Tests` tesztprojektet a két fájllal, és futtasd a teszteket.
2. Javítsd ki a két hibát, egyszerre csak egyet. Mindkét javítás után futtasd az összes tesztet.
3. Új szabály: a cél ezután 20 darab. Melyik teszteket kell átírnod? Írd át előbb azokat, nézd meg, hogy pirosak, és csak utána módosítsd a programot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott program | 3 zöld, 2 piros: `NeedsOrder_ExactlyMinimum_IsFalse` (`Expected: False`, `Actual: True`) és `OrderAmount_EnoughStock_IsZero` (`Expected: 0`, `Actual: -2`) |
| Az első javítás után | 4 zöld, 1 piros |
| A második javítás után | 5 zöld |

## Gyakorló feladatok

1. **Páros.** `NumberInfo.IsEven(int number)`: igaz, ha a szám páros. Írj négy tesztet: 4, 7, 0 és −3. Írd meg kétféleképpen a metódust (`number % 2 == 0`, illetve `number % 2 != 1`). Melyiknél lesz piros teszt, és miért?
2. **Leeresztés.** Az összefoglalás `WaterTank` osztálya kapjon `Drain(int liters)` metódust: ha nincs annyi víz a tartályban, hamisat ad, és a szint nem változik. Három teszt: kevesebbet, pontosan az összeset, többet engedsz le.
3. **Olvasónapló, javítva.** Javítsd ki a „Zöld vagy piros?” `ReadingDiary` osztályát, és azt a tesztet is, amelyik hibás. Mind a hat legyen zöld, és mindegyik érjen valamit.
4. **Nevek.** Adj *metódus_helyzet_elvárás* alakú nevet ezeknek a teszteknek: (a) üres kosár végösszege nulla; (b) a lezárt ajtó nem nyílik ki; (c) a lejátszó az utolsó szám után megáll; (d) a 0 osztóval hívott osztás hibát jelez.
5. **Telefonegyenleg.** `PhoneBalance` osztály: `Balance` (csak olvasható), `TopUp(int amount)` feltölt, `Call(int minutes)` percenként 35 forintot von le. Ha nincs elég pénz, a hívás hamisat ad, és az egyenleg nem változik. Írj legalább öt tesztet, köztük azt, amelyik **pontosan** elkölti az egyenleget.
6. **Hány hibát fog meg?** Az 1.4 feladat `Book` osztályát rontsd el öt különböző helyen, egyszerre mindig csak egyen. Készíts táblázatot: mit rontottál el, és melyik teszt lett piros. Volt olyan hiba, amelyet egyik sem vett észre?
7. **Saját program.** Válassz egy osztályt a C#-jegyzet 08. fejezetéhez írt megoldásaid közül, és írj hozzá négy tesztet.
8. **Keresd meg!** A Microsoft Learn [Unit testing best practices](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices) oldala is három részből álló tesztnevet ajánl. Melyik ez a három rész? Egyezik a jegyzet szabályával?

> **Vizsgaszemmel.**
>
> - A képzési és kimeneti követelmények szerint a szoftverfejlesztő ismeri az egységtesztelés alapelveit és alapvető eszközeit; a vizsgaremek bemutatásakor a tesztelés külön értékelt szempont.
> - **Néhány jó teszt többet ér sok semmitmondónál.** Egy tesztről tudd elmondani, melyik szabályt ellenőrzi, és milyen hibánál lenne piros.
> - **A teszt neve magáért beszéljen.** A `Test1` névből senki sem tudja meg, mit vizsgáltál.
> - **A futtatás eredményét is mutasd meg:** hány teszt van, és mind zöld-e.

<!-- pdf-page-break -->

# 02 – Sok eset, egy teszt

| | |
|---|---|
| **Témakör** | `[Theory]` és `[InlineData]`; ekvivalenciaosztály; határérték; érvénytelen bemenet; döntési tábla; tört számok és pénzösszegek összehasonlítása |
| **Előfeltétel** | 01. fejezet; C#-jegyzet: 2.1 (`switch`, sávok), 5.1 (metódus), 11.4 (felsorolás) |
| **Törzsfeladatok** | 2.1, 2.2, 2.3 |
| **Becsült idő** | kb. 5 tanóra |

A szökőévhez négy majdnem egyforma tesztet írtál: csak az évszám és az elvárt nap volt más. Egy osztályozónál, ahol öt jegy és tizenkét határérték van, ez már kibírhatatlan lenne. Ebben a fejezetben megtanulod egyetlen tesztbe tenni az összes esetet, és azt is, **melyik** eseteket érdemes kiválasztani. Az összes lehetséges bemenetet nem próbálhatod ki, de nem is kell.

---

## 2.1 Témazáró osztályzása

**Cél:** a C#-jegyzet 2.1 feladatának osztályozója öt tesztesettel, egyetlen tesztmetódusban.

**A tesztelt osztály:** 0–42 pont elégtelen, 43–57 elégséges, 58–72 közepes, 73–87 jó, 88–100 jeles. Érvénytelen pontszámra a metódus 0-t ad.

```csharp
public static class Grader
{
    public static int GradeFor(int points)          // 0: érvénytelen pontszám, nincs jegy
    {
        if (points < 0 || points > 100)
        {
            return 0;
        }
        if (points >= 88)
        {
            return 5;
        }
        if (points >= 73)
        {
            return 4;
        }
        if (points >= 58)
        {
            return 3;
        }
        if (points >= 43)
        {
            return 2;
        }
        return 1;
    }
}
```

> **Új elem: `[Theory]`, `[InlineData]`, ekvivalenciaosztály**
>
> <!-- pdf-breakable -->
>
> ```csharp
> [Theory]
> [InlineData(20, 1)]
> [InlineData(50, 2)]
> public void GradeFor_TypicalPoints_ReturnsGrade(int points, int expected)
> {
>     Assert.Equal(expected, Grader.GradeFor(points));
> }
> ```
>
> - **`[Theory]`** olyan teszt, amely több adattal fut le. A *theory* szó elméletet jelent: állítást, amelyet példákkal igazolsz.
> - **`[InlineData(…)]`** egy adatsor. Az értékek sorban a metódus paraméterei lesznek: itt a `points` 20, az `expected` 1.
> - **Minden adatsor külön teszt.** A *Test Explorer* külön sorban mutatja őket, és ha az egyik elbukik, a többi attól még lefut.
> - **Az utolsó paraméter az elvárt érték** legyen, `expected` néven. Az adatsor így ugyanúgy olvasható, mint az „Ellenőrizd” táblázat egy sora: mit adsz be, és mi az elvárt eredmény.
>
> Miért pont ez az öt szám? A 44 és az 50 pontot a program ugyanazon az ágon kezeli: ha az egyikre jó, a másikra is az. Az ilyen, egyformán viselkedő bemenetek csoportja az **ekvivalenciaosztály (equivalence class)**. Itt öt van, jegyenként egy, és mindegyikből elég **egy** képviselő.
>
> Bővebben: [paraméteres tesztek a Microsoft Learn oldalán](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit)

**Működés:**

1. Készíts `TestGrades` nevű konzolos projektet a `Grader` osztállyal, és mellé `TestGrades.Tests` tesztprojektet.
2. Rajzold fel egy számegyenesre 0-tól 100-ig az öt sávot, és válassz mindegyik **közepéből** egy számot.
3. Írd meg a `GradeFor_TypicalPoints_ReturnsGrade` tesztet az öt adatsorral.
4. Futtasd, és nyisd le a teszt nevét a *Test Explorer* fájában: alatta látod az öt adatsort.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 5 sikeres: minden adatsor külön tesztnek számít |
| Az első adatsorban felcseréled a két számot: `[InlineData(1, 20)]` | 1 piros, a nevében az adatokkal: `GradeFor_TypicalPoints_ReturnsGrade(points: 1, expected: 20)` |
| `[InlineData(20)]` | fordítási hiba (`xUnit1009`): két paraméterhez két érték kell |
| `[InlineData("20", 1)]` | fordítási hiba (`xUnit1010`): a szöveg nem alakítható egész számmá |
| `[Theory]` helyett `[Fact]` | fordítási hiba (`xUnit1001`): a `[Fact]` metódusnak nem lehet paramétere |
| Az elégséges határát elrontod: `points >= 43` helyett `points > 43` | **mind az 5 zöld marad.** A program hibás, és a tesztek nem veszik észre |

**Továbbfejlesztési lehetőségek:**

- Írd át az 1.2 feladat négy szökőévtesztjét egyetlen `[Theory]` tesztre. Mit nyertél vele, és mit veszítettél? (Nézd meg a tesztek nevét!)

---

## 2.2 Ahol a hibák laknak: a határok

**Cél:** az előző feladat utolsó próbája megmutatta, hogy a sávok közepéből vett számok nem elegek. Most a sávok két szélét is kipróbálod.

**A tesztelt osztály:** a 2.1 feladat `Grader` osztálya.

> **Új elem: határérték (boundary value)**
>
> A leggyakoribb elírások egyike a `>` és a `>=` felcserélése, vagy eggyel eltévesztett szám. Ez csak **egyetlen** bemenetnél látszik: pontosan a határon. Ezért minden határnál két értéket próbálj ki: az utolsót, amelyik még az egyik oldalon van, és az elsőt, amelyik már a másikon.
>
> | Határ | Alatta | Rajta vagy fölötte |
> |---|---|---|
> | érvénytelen – elégtelen | −1 → 0 | 0 → 1 |
> | elégtelen – elégséges | 42 → 1 | 43 → 2 |
> | elégséges – közepes | 57 → 2 | 58 → 3 |
> | közepes – jó | 72 → 3 | 73 → 4 |
> | jó – jeles | 87 → 4 | 88 → 5 |
> | jeles – érvénytelen | 100 → 5 | 101 → 0 |
>
> A táblázat két szélső sora az **érvénytelen bemenet** próbája. A programnak arra is van szabálya, amit nem lenne szabad megkapnia, tehát azt is tesztelni kell.

**Működés:**

1. Írj egy második tesztet, a neve legyen `GradeFor_Boundaries_ReturnsGrade`. Adatsorai az **érvényes** határértékek: 0, 42, 43, 57, 58, 72, 73, 87, 88 és 100.
2. Írj egy harmadikat `GradeFor_InvalidPoints_ReturnsZero` néven, két adatsorral: −1 és 101. Itt az elvárt érték mindig 0, ezért elég egyetlen paraméter.
3. A 2.1 feladat tesztje maradjon meg.
4. Végezd el a rontásokat. Minden próba előtt tippeld meg, **melyik adatsor** lesz piros.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 17 sikeres: 5 + 10 + 2 |
| `points >= 43` helyett `points > 43` | 1 piros: `(points: 43, expected: 2)`, `Expected: 2`, `Actual: 1` |
| `points >= 88` helyett `points >= 87` | 1 piros: `(points: 87, expected: 4)`, `Actual: 5` |
| `points > 100` helyett `points >= 100` | 1 piros: `(points: 100, expected: 5)`, `Actual: 0` |
| Kétszer írod be ugyanazt az adatsort | figyelmeztetés (`xUnit1025`), és a teszt csak egyszer fut le |

**Továbbfejlesztési lehetőségek:**

- A `GradeFor` törzsét írd át `switch` kifejezésre (C#-jegyzet 2.1), és futtasd a teszteket. Ha mind a 17 zöld, az átalakítás közben semmi sem romlott el.
- A tanár más ponthatárokat szeretne: 40, 50, 60 és 80 a négy alsó határ. Előbb a teszteket írd át!

> **Háttér: az Ariane 5 és a túl nagy szám**
>
> Az Ariane 5 hordozórakéta az első útján, 1996. június 4-én, alig 40 másodperccel a start után megsemmisült. Egy programrész egy tört számot 16 bites egész számmá alakított; ebben 32 767 a legnagyobb tárolható érték. A szám ennél nagyobb lett, az átalakítás hibát okozott, a rakéta irányítása pedig összezavarodott. A programrész az elődből, az Ariane 4-ből származott, és ott éveken át jól működött, mert a lassabban gyorsuló rakétánál ez az érték sosem nőtt ekkorára. A kód tehát nem romlott el: a bemenetei lépték át a határt. Ráadásul arra a számításra a felszállás után már nem is volt szükség. Aki egy kipróbált osztályt új helyen használ, annak érdemes megnéznie, hogy a régi tesztek lefedik-e az új bemeneteket.

---

## 2.3 Uszodabelépő

**Cél:** a C#-jegyzet 20.3 feladatának jegyára két dologtól függ: ki veszi, és mikor. Megnézed, hogyan sorolhatod fel az összes esetet úgy, hogy egy se maradjon ki.

**A tesztelt osztályok:** felnőtt 2 400 Ft, diák 1 500 Ft; 18 órától mindkettő 30% kedvezményt kap.

```csharp
public enum TicketKind
{
    Adult,
    Student,
}
```

```csharp
public class PoolTicket
{
    public const int AdultPrice = 2400;
    public const int StudentPrice = 1500;
    public const int EveningDiscountPercent = 30;

    public static readonly TimeOnly EveningFrom = new(18, 0);

    public TicketKind Kind { get; }
    public TimeOnly EnteredAt { get; }

    public PoolTicket(TicketKind kind, TimeOnly enteredAt)
    {
        Kind = kind;
        EnteredAt = enteredAt;
    }

    public bool IsEvening => EnteredAt >= EveningFrom;

    public int Price
    {
        get
        {
            int full = Kind == TicketKind.Adult ? AdultPrice : StudentPrice;
            return IsEvening ? full * (100 - EveningDiscountPercent) / 100 : full;
        }
    }
}
```

> **Új elem: döntési tábla (decision table)**
>
> <!-- pdf-breakable -->
>
> Ha az eredmény több feltételtől függ, írd fel az összes párosításukat. Két feltétel, mindkettőnek két értéke van: 2 · 2 = 4 eset.
>
> | Ki? | Mikor? | Ár |
> |---|---|---|
> | felnőtt | 18 óra előtt | 2 400 Ft |
> | felnőtt | 18 órától | 1 680 Ft |
> | diák | 18 óra előtt | 1 500 Ft |
> | diák | 18 órától | 1 050 Ft |
>
> A tábla minden sora egy adatsor lesz. Az időnél rögtön a határ két oldalát használd: 17:59 és 18:00.
>
> Mit tehetsz az `[InlineData]` zárójelébe? Csak olyan értéket, amelyet a fordító már fordításkor ismer:
>
> | Típus | Beírható? | Példa |
> |---|---|---|
> | szám, szöveg, karakter, logikai érték, `null` | igen | `[InlineData(12, "alma", 'x', true)]` |
> | felsorolás (enum) értéke | igen | `[InlineData(TicketKind.Adult)]` |
> | `TimeOnly`, `DateOnly`, saját objektum, lista | nem | helyette az alkotórészei: óra és perc két egész szám |
>
> A `new` szóval készülő értéket ezért a **tesztben** állítod össze az egyszerű paraméterekből: `new TimeOnly(hour, minute)`.

**Működés:**

1. Készíts `SwimmingPool` és `SwimmingPool.Tests` projektet a két fájllal. A `TicketKind` is legyen `public`.
2. Írd meg a `Price_KindAndTime_ReturnsPrice(TicketKind kind, int hour, int minute, int expected)` tesztet a döntési tábla négy sorával.
3. A tesztben készíts jegyet: `PoolTicket ticket = new(kind, new TimeOnly(hour, minute));`, és ellenőrizd az árát.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 4 sikeres |
| `EnteredAt >= EveningFrom` helyett `EnteredAt > EveningFrom` | 2 piros, mindkettő a 18:00-s adatsor: `Expected: 1680`, `Actual: 2400`, illetve `Expected: 1050`, `Actual: 1500` |
| Az adatsorba ezt írod: `new TimeOnly(17, 59)` | fordítási hiba (`CS0182`): az attribútumba csak állandó érték kerülhet |
| Kiveszed a `public` szót a `TicketKind` elől | fordítási hiba (`CS0051` és `CS0053`): nyilvános osztály nyilvános tagja nem használhat nála kevésbé látható típust |

**Továbbfejlesztési lehetőségek:**

- Jöjjön egy harmadik jegyfajta: nyugdíjas, 1 200 Ft. Hány sora lesz a döntési táblának?
- Hétvégén nincs esti kedvezmény. Három feltétel: hány eset? Van köztük olyan, amelyet ki lehet hagyni?

---

## 2.4 Átváltó: tört számok és pénz

**Cél:** a C#-jegyzet 20.2 feladatának átváltója tört számokkal dolgozik. Ezeket ritkán lehet az utolsó tizedesjegyig összehasonlítani; pénznél viszont pontosan kell.

**A tesztelt osztályok:**

```csharp
public static class UnitConverter
{
    private const double KmPerMile = 1.609344;

    public static double KmToMiles(double km)
    {
        return km / KmPerMile;
    }

    public static double CelsiusToFahrenheit(double celsius)
    {
        return celsius * 1.8 + 32;
    }
}
```

```csharp
public static class CurrencyExchange
{
    public static decimal ToForint(decimal amount, decimal rate)
    {
        return Math.Round(amount * rate, MidpointRounding.AwayFromZero);
    }
}
```

> **Új elem: `Assert.Equal` pontossággal; `decimal` paraméter**
>
> <!-- pdf-breakable -->
>
> 100 km az 62,137119223733393 mérföld. Ezt senki sem írja be elvárt értéknek. Az `Assert.Equal` harmadik paramétere megadja, **hány tizedesjegyre kerekítve** kell egyezniük:
>
> ```csharp
> Assert.Equal(62.14, UnitConverter.KmToMiles(100), 2);
> ```
>
> Pénzhez a `decimal` típus való, mert a tízes számrendszerbeli törteket pontosan tárolja (C#-jegyzet 1.3). Itt van egy csapda: `m` végű szám **nem** állhat az `[InlineData]` zárójelében. Ha viszont a paraméter típusa `decimal`, az `m` nélkül beírt számot a keretrendszer átalakítja:
>
> ```csharp
> [Theory]
> [InlineData(100, 402.50, 40250)]
> public void ToForint_ReturnsRoundedForint(decimal amount, decimal rate, decimal expected)
> ```
>
> A `MidpointRounding.AwayFromZero` az iskolában tanult kerekítés: 402,5-ből 403 lesz. E nélkül a `Math.Round` a felet a **páros** szomszédhoz kerekíti: 402,5-ből 402.
>
> Bővebben: [a kerekítés módjai](https://learn.microsoft.com/dotnet/api/system.midpointrounding)

**Működés:**

1. Készíts `Converters` és `Converters.Tests` projektet.
2. `UnitConverterTests`: 100 km → 62,14; 42,195 km (a maratoni táv) → 26,22; 0 km → 0, két tizedesjegyig. Fahrenheit: 36,6 °C → 97,9; −40 °C → −40; 0 °C → 32; 100 °C → 212, egy tizedesjegyig.
3. `CurrencyExchangeTests`: 100 euró 402,50 forintos árfolyamon 40 250 Ft; 1 euró ugyanennyiért 403 Ft; 50 dollár 358,40 forintos árfolyamon 17 920 Ft; 20 font 468,90 forintos árfolyamon 9 378 Ft.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 11 sikeres: 3 + 4 + 4 |
| A mérföldes tesztből elhagyod a harmadik paramétert | 2 piros: `Expected: 62,140000000000001`, `Actual: 62,137119223733393`; a 0 km-es zöld marad. Figyeld meg az elvárt értéket: a 62,14-et a `double` nem tudja pontosan tárolni |
| `[InlineData(1, 402.50m, 403)]` | fordítási hiba (`CS0182`) |
| Elhagyod a `MidpointRounding.AwayFromZero` paramétert | 1 piros, az 1 eurós adatsor: `Expected: 403`, `Actual: 402` |

**Továbbfejlesztési lehetőségek:**

- Írj visszafelé átváltó metódusokat (`MilesToKm`, `FahrenheitToCelsius`), és egy tesztet arra, hogy oda-vissza váltva a kiinduló számot kapod.

---

## Összefoglalás

- **`[Theory]`**: egy teszt több adattal; **`[InlineData]`**: egy adatsor. Minden adatsor külön teszt.
- **Ekvivalenciaosztály:** egyformán viselkedő bemenetek csoportja; mindegyikből elég egy.
- **Határérték:** minden határ mindkét oldalát próbáld ki. A `>` és a `>=` felcserélése csak itt látszik.
- **Érvénytelen bemenet:** arra is van szabály, tehát arra is kell teszt.
- **Döntési tábla:** ha több feltétel van, sorold fel az összes párosításukat.
- **`[InlineData]`-ba csak állandó érték kerülhet.** `TimeOnly` helyett óra és perc, `decimal` paraméterhez `m` nélküli szám.
- **Tört számnál** add meg, hány tizedesjegyig kell egyezniük: `Assert.Equal(elvárt, tényleges, 2)`.

A fejezet mintái egy példában. Az osztály:

```csharp
public static class Thermometer
{
    // -273 °C alatt nincs hőmérséklet; 0 °C-ig jég, 1–99 °C között víz, 100 °C-tól gőz
    public static string StateOfWater(int celsius)
    {
        if (celsius < -273)
        {
            return "nincs ilyen";
        }
        if (celsius <= 0)
        {
            return "jég";
        }
        return celsius < 100 ? "víz" : "gőz";
    }

    public static double Average(double morning, double noon, double evening)
    {
        return (morning + noon + evening) / 3;
    }
}
```

És a tesztjei:

```csharp
public class ThermometerTests
{
    [Theory]                                             // egy teszt, több adatsor
    [InlineData(-274, "nincs ilyen")]                    // minden határ mindkét oldala
    [InlineData(-273, "jég")]
    [InlineData(0, "jég")]
    [InlineData(1, "víz")]
    [InlineData(99, "víz")]
    [InlineData(100, "gőz")]
    public void StateOfWater_Boundaries(int celsius, string expected)
    {
        Assert.Equal(expected, Thermometer.StateOfWater(celsius));
    }

    [Fact]
    public void Average_ThreeValues()
    {
        Assert.Equal(4.67, Thermometer.Average(2, 7, 5), 2);   // tört szám: két tizedesjegyig
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Lift: legfeljebb hat ember **és** legfeljebb 450 kg. Az `A`–`F` adatsorok közül melyik zöld, és melyik piros? A pirosnál a program hibás, vagy a teszt?

```csharp
public static class Lift
{
    // legfeljebb 6 fő ÉS legfeljebb 450 kg
    public static bool CanStart(int people, int totalKg)
    {
        return people > 0 && people < 6 && totalKg <= 450;
    }
}
```

```csharp
public class LiftTests
{
    [Theory]
    [InlineData(3, 210, true)]      // A
    [InlineData(6, 420, true)]      // B
    [InlineData(7, 440, false)]     // C
    [InlineData(5, 450, true)]      // D
    [InlineData(5, 451, false)]     // E
    [InlineData(0, 0, false)]       // F
    public void CanStart_ReturnsExpected(int people, int totalKg, bool expected)
    {
        Assert.Equal(expected, Lift.CanStart(people, totalKg));
    }
}
```

**2.** Valaki így javította ki az előző programot. Most melyik adatsor zöld, és melyik piros?

```csharp
return people > 0 && people <= 6 && totalKg < 450;
```

## Kapott program: könyvtári tagdíj

A `MembershipFee.cs` és a `MembershipFeeTests.cs` a jegyzet `given-programs/ch02-membership-fee` mappájában van. A négy teszt zöld, a program mégis **két helyen hibás**.

```csharp
// Könyvtári beiratkozási díj egy évre. A szabály:
//   - 15 éves korig ingyenes (a 15 évesnek is);
//   - 16-tól 25 éves korig 1 500 Ft;
//   - 26-tól 69 éves korig 3 000 Ft;
//   - 70 éves kortól ingyenes.
public static class MembershipFee
{
    public static int ForAge(int age)
    {
        if (age < 15 || age > 70)
        {
            return 0;
        }
        if (age <= 25)
        {
            return 1500;
        }
        return 3000;
    }
}
```

```csharp
public class MembershipFeeTests
{
    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 1500)]
    [InlineData(40, 3000)]
    [InlineData(80, 0)]
    public void ForAge_TypicalAges(int age, int expected)
    {
        Assert.Equal(expected, MembershipFee.ForAge(age));
    }
}
```

**Előbb értsd meg:**

1. Hány ekvivalenciaosztály van? Melyik osztályból származik a négy adatsor?
2. Hány határ van, és melyik életkorok állnak a két oldalukon?
3. Miért zöld mind a négy teszt?

**Módosítsd:**

1. Készíts `LibraryFees` és `LibraryFees.Tests` projektet a két fájllal.
2. Írj `ForAge_Boundaries` tesztet minden határ mindkét oldalára. **Még ne javítsd a programot!**
3. Futtasd a teszteket, olvasd le, melyik két életkornál hibás a program, és javítsd ki.
4. A szabály nem mondja meg, mi legyen a negatív életkorral. Dönts róla, írd le egy megjegyzésben, és írj rá tesztet.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott program a kapott tesztekkel | 4 zöld |
| A kapott program a hat új adatsorral | 8 zöld, 2 piros: 15 évesnél `Expected: 0`, `Actual: 1500`; 70 évesnél `Expected: 0`, `Actual: 3000` |
| A javított program | 10 zöld |

## Gyakorló feladatok

1. **Köszönés.** `Greeting.For(int hour)`: 5–9 óra „Jó reggelt!”, 10–17 óra „Jó napot!”, 18–21 óra „Jó estét!”, a többi „Jó éjszakát!”; 0–23-on kívül üres szöveg. Rajzold fel a számegyenest, majd írd meg a teszteket. Hány adatsor kell a határokhoz? (Vigyázz: az éjszaka két darabból áll.)
2. **Jelszó hossza.** `PasswordRules.IsLengthOk(string password)`: 8–64 karakter jó. A 64 karakteres szöveget nem kell begépelned: a tesztben `new string('a', length)`, az adatsorban csak a hossz.
3. **Készpénz.** Készpénzes fizetésnél a végösszeget 5 forintra kerekítjük: az 1, 2, 6 és 7 végű összeget lefelé, a 3, 4, 8 és 9 végűt felfelé. `Cash.Round(int amount)`: melyik tíz szám elég a teszteléshez?
4. **Kölcsönözhet?** Csak tag kölcsönözhet, akinek nincs 2 000 forintnál nagyobb tartozása, és hatnál kevesebb könyv van nála. Készíts döntési táblát a három feltételhez, aztán `[Theory]` tesztet a határértékekkel.
5. **Háromszög.** `Triangle.IsValid(int a, int b, int c)`: háromszöget három olyan szakasz alkot, amelyek közül bármelyik kettő összege nagyobb a harmadiknál. Mi a határeset? Miért kell a 2, 3, 5 mellett a 3, 5, 2 és az 5, 2, 3 is?
6. **Termosztát.** A `Thermostat` osztály `Update(int celsius)` metódusa 19 fok alatt bekapcsolja a fűtést, 22 fok fölött kikapcsolja, a kettő között úgy hagyja, ahogy volt. Az eredmény most az **előző állapottól** is függ. Hogyan kerül ez az adatsorba?
7. **Hány teszt elég?** Egy állatkert belépője három korosztály és két napszak szerint változik. Hány ekvivalenciaosztály van, hány sora van a döntési táblának, és hány adatsor kell, ha a korhatárok (14 és 65 év) mindkét oldalát is kipróbálod?
8. **Keresd meg!** Mit jelent a hibaüzenetekben szereplő `xUnit1025`? A szabály leírását a kódjára keresve találod meg az xunit.net oldalán. Miért baj, ha ugyanaz az adatsor kétszer szerepel?

> **Vizsgaszemmel.**
>
> - **A feladat szövegében a határt a szavak jelölik:** „legalább”, „legfeljebb”, „fölött”, „alatt”, „-tól”, „-ig”. Húzd alá őket, és mindegyikhez írj fel két számot.
> - **Kézi próbánál is ez a módszer:** ha nincs idő tesztprojektre, akkor is a határ két oldalát írd be, ne három tetszőleges számot.
> - **A döntési tábla jól mutat a dokumentációban:** egy pillantással látszik belőle, hogy minden esetre gondoltál.

<!-- pdf-page-break -->

# 03 – A megfelelő Assert

| | |
|---|---|
| **Témakör** | szövegek összehasonlítása; listák: elemek, sorrend, darabszám; `null`; ugyanaz az objektum vagy egyforma objektum; melyik `Assert` ad használható hibaüzenetet; több ellenőrzés egy tesztben |
| **Előfeltétel** | 02. fejezet; C#-jegyzet: 04. fejezet (szövegek), 5.6 (listát visszaadó metódus), 11.2 (egyenlőség) |
| **Törzsfeladatok** | 3.1, 3.2, 3.3 |
| **Becsült idő** | kb. 5 tanóra |

Eddig négy ellenőrzéssel boldogultál, és szigorúan véve egy is elég lenne: bármit be lehet írni az `Assert.True` zárójelébe. Csakhogy egy elbukott `Assert.True` ennyit mond: `Expected: True`, `Actual: False`. Ebből nem derül ki, mi volt a listában, vagy hányadik betű tért el. A megfelelő `Assert` a piros tesztnél fizeti vissza a fáradságot: a hibaüzenetből gyakran hibakeresés nélkül is látszik, mi romlott el.

---

## 3.1 Szövegek

**Cél:** a C#-jegyzet három szöveget készítő metódusát teszteled: az időtartam kiírását (20.2), a felhasználónevet (4.3) és a könyv adatait (8.6).

**A tesztelt osztályok:** az 1.4 feladat `Book` osztálya, és ez a kettő:

```csharp
public static class UnitConverter
{
    public static string FormatMinutes(int minutes)
    {
        return $"{minutes / 60} óra {minutes % 60} perc";
    }
}
```

```csharp
public static class UserNames
{
    private const string Accented = "áéíóöőúüű";
    private const string Plain = "aeiooouuu";

    public static string RemoveAccents(string text)
    {
        string plain = "";
        foreach (char c in text.ToLower())
        {
            int index = Accented.IndexOf(c);
            plain += index >= 0 ? Plain[index] : c;
        }
        return plain;
    }

    public static string Suggest(string lastName, string firstName)
    {
        return RemoveAccents(lastName)[..2] + RemoveAccents(firstName)[..2];
    }
}
```

> **Új elem: szövegek ellenőrzése**
>
> <!-- pdf-breakable -->
>
> Két szöveg akkor egyenlő, ha **minden** karakterük egyezik: a szóköz, az ékezet, a kis- és nagybetű is számít. Ha nem egyeznek, az `Assert.Equal` megmutatja az első eltérés helyét:
>
> ```text
> Assert.Equal() Failure: Strings differ
>                 ↓ (pos 5)
> Expected: "2 óra 15 perc"
> Actual:   "2 óra15 perc"
>                 ↑ (pos 5)
> ```
>
> A `pos 5` az ötös sorszámú karakter (a számozás nullától indul): itt hiányzik egy szóköz.
>
> Nem mindig az egész szöveg érdekel:
>
> | Ellenőrzés | Mikor sikeres? |
> |---|---|
> | `Assert.Equal("szad", name)` | a két szöveg betűre egyezik |
> | `Assert.StartsWith("Fekete", text)` | a szöveg ezzel kezdődik |
> | `Assert.EndsWith("kölcsönözve", text)` | a szöveg erre végződik |
> | `Assert.Contains("1957", text)` | a szövegben valahol szerepel |
> | `Assert.DoesNotContain("kölcsönözve", text)` | a szövegben sehol sem szerepel |
>
> Mindegyiknél **elöl áll, amit keresel**, és utána az, amit a program adott.
>
> Mikor melyiket válaszd? Ha a szöveg pontos alakja a feladat része, `Assert.Equal`. Ha csak egy darabja a lényeg (itt: ott van-e, hogy ki van kölcsönözve), akkor elég azt vizsgálni, és a teszt nem bukik el attól, hogy valaki a cím köré idézőjelet tesz.

**Működés:**

1. Készíts `Texts` és `Texts.Tests` projektet. A `Book.cs` fájlt másold át az 1.4 feladatból.
2. `FormatMinutes_ReturnsHoursAndMinutes`: 135 perc → `2 óra 15 perc`; és a határok: 59 → `0 óra 59 perc`, 60 → `1 óra 0 perc`, 0 → `0 óra 0 perc`.
3. `Suggest_ReturnsFourPlainLetters`: Szőke Ádám → `szad`, Kiss Ádám → `kiad`, Őri Éva → `orev`.
4. Két `[Fact]` a könyv `ToString` metódusához: `ToString_BorrowedBook_EndsWithState` (a vége: ` – kölcsönözve`) és `ToString_AvailableBook_HasNoState` (nem szerepel benne a `kölcsönözve`).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 9 sikeres: 4 + 3 + 2 |
| A `FormatMinutes` szövegéből kitörlöd az „óra” utáni szóközt | 4 piros, mindegyik üzenete megmutatja a helyet: `(pos 5)` |
| Az `Accented` és a `Plain` szövegből kiveszed az `ő` betűt és a párját | 1 piros, az Őri Éva: `Expected: "orev"`, `Actual: "őrev"`. A Szőke Ádám zöld marad: a nevéből csak az első két betű kell |
| A könyv `ToString` metódusában a gondolatjel (`–`) helyére kötőjelet (`-`) írsz | 1 piros: `Assert.EndsWith() Failure: String end does not match`. Szemre alig látszik a különbség, a gépnek két különböző karakter |

**Továbbfejlesztési lehetőségek:**

- A `FormatMinutes` ne írja ki a 0 órát, illetve a 0 percet: 59 → `59 perc`, 60 → `1 óra`. Előbb írd át a teszteket. Mi legyen 0 percnél?
- Az `Assert.Equal` kaphat egy `ignoreCase: true` paramétert is. Mikor hasznos, és mikor takarna el egy hibát?

---

## 3.2 Listák

**Cél:** a C#-jegyzet 5.6 feladatának metódusai listát adnak vissza. Megvizsgálod a tartalmukat, a sorrendjüket és a darabszámukat.

**A tesztelt osztály:**

```csharp
public static class NumberTools
{
    public static List<int> Divisors(int n)
    {
        List<int> result = [];
        for (int d = 1; d <= n; d++)
        {
            if (n % d == 0)
            {
                result.Add(d);
            }
        }
        return result;
    }

    public static List<int> PrimesUpTo(int limit)
    {
        List<int> result = [];
        for (int n = 2; n <= limit; n++)
        {
            if (Divisors(n).Count == 2)
            {
                result.Add(n);
            }
        }
        return result;
    }
}
```

> **Új elem: listák ellenőrzése**
>
> <!-- pdf-breakable -->
>
> Két listánál az `Assert.Equal` az **elemeket** hasonlítja össze, sorban. Akkor sikeres, ha ugyanannyi elem van, ugyanazok, ugyanabban a sorrendben:
>
> ```csharp
> List<int> expected = [1, 2, 3, 4, 6, 12];
>
> Assert.Equal(expected, NumberTools.Divisors(12));
> ```
>
> Ez más, mint a `==`: az két listánál azt nézi, hogy ugyanaz az egy lista-e (C#-jegyzet 11.2).
>
> Ha a két lista eltér, az üzenet megmutatja az első különbség helyét. Itt a metódusból kimaradt maga a szám:
>
> ```text
> Assert.Equal() Failure: Collections differ
>                             ↓ (pos 5)
> Expected: [···, 2, 3, 4, 6, 12]
> Actual:   [···, 2, 3, 4, 6]
> ```
>
> A `···` azt jelöli, hogy a lista hosszabb, csak nem fért ki. További ellenőrzések:
>
> | Ellenőrzés | Mikor sikeres? |
> |---|---|
> | `Assert.Empty(list)` | nincs eleme |
> | `Assert.NotEmpty(list)` | van legalább egy eleme |
> | `Assert.Single(list)` | pontosan egy eleme van; **vissza is adja** ezt az elemet |
> | `Assert.Contains(45, list)` | az elem benne van, bárhol |
> | `Assert.DoesNotContain(7, list)` | az elem nincs benne |
> | `Assert.Equal(24, list.Count)` | pontosan 24 eleme van |

**Működés:**

1. Készíts `Numbers` és `Numbers.Tests` projektet.
2. Írd meg az öt tesztet:

   | A teszt neve | Mit ellenőrzöl? |
   |---|---|
   | `Divisors_Of12_InIncreasingOrder` | a teljes lista: 1, 2, 3, 4, 6, 12 |
   | `Divisors_Of360_Has24Items` | 24 elem; a 45 benne van, a 7 nincs |
   | `Divisors_Of1_IsOnlyItself` | egyetlen elem, és az az 1 |
   | `PrimesUpTo_LimitIsPrime_IsIncluded` | 13-ig: 2, 3, 5, 7, 11, 13 |
   | `PrimesUpTo_1_IsEmpty` | üres lista |

3. A harmadiknál használd ki, hogy az `Assert.Single` visszaadja az elemet: `int onlyDivisor = Assert.Single(NumberTools.Divisors(1));`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 5 sikeres |
| A `Divisors` ciklusában `d <= n` helyett `d < n` | 4 piros. Csak a `PrimesUpTo_1_IsEmpty` marad zöld |
| `result.Add(d);` helyett `result.Insert(0, d);` | 1 piros, a 12 osztóié: az elemek jók, a sorrend fordított. A többi teszt a sorrendet nem vizsgálja |
| `Assert.Empty(…)` helyett `Assert.Equal(0, NumberTools.PrimesUpTo(1).Count);` | zöld marad, de a fordító figyelmeztet (`xUnit2013`): üres listához az `Assert.Empty` való |

**Továbbfejlesztési lehetőségek:**

- A 360 huszonnégy osztóját is felsorolhattad volna. Mikor jobb a teljes lista, és mikor elég a darabszám és egy-két jellemző elem?

---

## 3.3 Objektumok és a semmi

**Cél:** a könyvtár megkeres egy könyvet a címe alapján, és kilistázza a szabad könyveket. Ha nincs találat, `null` az eredmény. A találatról azt is ellenőrzöd, hogy tényleg **az** a könyv-e, amelyiket betettél.

**A tesztelt osztály:** az 1.4 feladat `Book` osztálya mellé készül:

```csharp
public class Library
{
    private readonly List<Book> books = [];

    public int Count => books.Count;

    public void Add(Book book)
    {
        books.Add(book);
    }

    public Book FindByTitle(string title)            // null, ha nincs ilyen című könyv
    {
        foreach (Book book in books)
        {
            if (book.Title == title)
            {
                return book;
            }
        }
        return null;
    }

    public List<Book> AvailableBooks()
    {
        List<Book> available = [];
        foreach (Book book in books)
        {
            if (!book.IsBorrowed)
            {
                available.Add(book);
            }
        }
        return available;
    }
}
```

> **Új elem: `Assert.Null`, `Assert.Same`**
>
> <!-- pdf-breakable -->
>
> - **`Assert.Null(érték)`** akkor sikeres, ha az érték `null`; a párja az `Assert.NotNull`.
> - **`Assert.Same(elvárt, tényleges)`** akkor sikeres, ha a két változó **ugyanarra az egy objektumra** hivatkozik.
> - **`Assert.Equal(elvárt, tényleges)`** azt kérdezi, hogy a kettő **egyenlő-e**.
>
> Mi a különbség? Két ugyanolyan adatú könyv:
>
> ```csharp
> Book first = new("Tüskevár", "Fekete István", 1957);
> Book second = new("Tüskevár", "Fekete István", 1957);
> ```
>
> | Mit hasonlítasz? | `Assert.Same` | `Assert.Equal` |
> |---|---|---|
> | `first` és `first` | zöld | zöld |
> | `first` és `second`, ha a `Book` osztály (class) | piros | **piros** |
> | `first` és `second`, ha a `Book` rekord (record) | piros | zöld |
>
> Az osztály alapértelmezés szerint csak önmagával egyenlő; a rekord az adatait hasonlítja össze (C#-jegyzet 11.2, 11.3). A piros `Assert.Equal` üzenete ilyenkor furcsa:
>
> ```text
> Expected: Fekete István: Tüskevár (1957)
> Actual:   Fekete István: Tüskevár (1957)
> ```
>
> A két sor betűre egyforma, a teszt mégis elbukott: két különböző objektumról van szó, csak a `ToString` ír ki ugyanolyat. Ha ilyet látsz, vagy `Assert.Same` kell, vagy az adatokat egyenként ellenőrizd (`Title`, `Year`).

**Működés:**

1. Folytasd az 1.4 feladat megoldását: tedd mellé a `Library` osztályt, a tesztprojektbe pedig a `LibraryTests` osztályt.
2. `FindByTitle_ExistingTitle_ReturnsTheBook`: két könyv van a könyvtárban, a találat **ugyanaz az objektum**, amelyiket betetted (`Assert.Same`).
3. `FindByTitle_UnknownTitle_ReturnsNull`: van könyv a könyvtárban, de nem ez.
4. `AvailableBooks_OneBorrowed_ReturnsTheOther`: két könyvből az egyik ki van kölcsönözve. Az eredmény egyetlen könyv, és az a másik.
5. `AvailableBooks_EmptyLibrary_IsEmpty`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 10 sikeres: a könyv 6 tesztje és a 4 új |
| Az első tesztben ezt írod: `Assert.Equal(new Book("Tüskevár", "Fekete István", 1957), found);` | piros, két egyforma sorral |
| Az első tesztben kisbetűvel keresel: `FindByTitle("tüskevár")` | piros: `Assert.Same() Failure: Values are not the same instance`, `Actual: null` |
| Az `AvailableBooks` feltételéből kitörlöd a `!` jelet | piros: a `Tüskevár` jön vissza a másik helyett. Ha csak a darabszámot néznéd, ez a hiba rejtve maradna |

**Továbbfejlesztési lehetőségek:**

- A keresés ne különböztesse meg a kis- és nagybetűt. Melyik új teszt kell hozzá, és melyik régi marad meg?
- Írj `Library.Borrow(string title)` metódust: hamisat ad, ha nincs ilyen könyv, vagy már ki van kölcsönözve. Hány teszteset van?

---

## 3.4 Mit mond a piros?

**Cél:** ugyanazt a hibát négy különböző ellenőrzéssel kapod el, és összehasonlítod, melyik üzenet segít a javításban.

**A tesztelt osztály:** a 3.3 feladat `Library` osztálya, elrontva: az `AvailableBooks` feltétele `!book.IsBorrowed` helyett `book.Year > 0`. A könyvtárban két könyv van, a `Tüskevár` ki van kölcsönözve; az elvárt eredmény egyedül az `Egri csillagok`.

> **Új elem: az üzenet is számít**
>
> <!-- pdf-breakable -->
>
> | Ellenőrzés | A piros teszt üzenete |
> |---|---|
> | `Assert.True(available.Count == 1)` | `Expected: True`, `Actual: False` |
> | `Assert.Equal(1, count)` | `Expected: 1`, `Actual: 2` |
> | `Assert.Single(available)` | `The collection contained 2 items`, és alatta a két könyv, az egyik végén: `– kölcsönözve` |
> | `Assert.Equal(["Egri csillagok"], titles)` | `Expected: ["Egri csillagok"]`, `Actual: ["Tüskevár", "Egri csillagok"]` |
>
> Az első csak annyit mond: baj van. A második megmondja, mekkora. A harmadik és a negyedik már azt is, **melyik** könyv nem oda való, és ebből a hiba oka is kitalálható.
>
> Lehet több ellenőrzés egy tesztben? Igen, ha ugyanannak a műveletnek az eredményét vizsgálják. Egyet tudnod kell: **a teszt az első elbukott ellenőrzésnél megáll**, a többi sorra nem kerül. Ezért a legtöbbet mondó ellenőrzés álljon elöl. Ha a tesztben két művelet is van, az két teszt.

**Működés:**

1. Rontsd el a `Library` osztályt a fent leírt módon.
2. Írd meg a négy ellenőrzést négy külön tesztben. Az előkészítés mindegyikben ugyanaz: tedd egy `private static List<Book> AvailableFromTwo()` segédmetódusba, amely visszaadja az `AvailableBooks` eredményét. (Erre nem kerül `[Fact]`: nem teszt, csak segít nekik.)
3. A negyedikhez a könyvek címét gyűjtsd ki egy `List<string>` listába.
4. Futtasd, olvasd el mind a négy üzenetet, aztán javítsd ki a `Library` osztályt.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A négy teszt a hibás osztállyal | 4 piros, a táblázat üzeneteivel |
| A négy teszt a javított osztállyal | 4 zöld |

**Továbbfejlesztési lehetőségek:**

- Nézd át az első két fejezethez írt tesztjeidet: van köztük olyan `Assert.True`, amelyet beszédesebbre cserélhetsz?

> **Háttér: Turing és az állítások**
>
> Az *assert* angolul annyi: állít, kijelent. A gondolat, hogy a programot állításokkal ellenőrizzük, majdnem egyidős a számítógéppel. 1949 júniusában Cambridge-ben konferenciát tartottak az EDSAC, az egyik első tárolt programú számítógép elindulása alkalmából. Itt adott elő Alan Turing *Checking a Large Routine* („Egy nagy programrész ellenőrzése”) címmel. A kérdése az volt: hogyan győződhet meg valaki egy hosszú programról, hogy jó? A válasza: a programozó írjon le határozott állításokat, amelyeket **egyenként** ellenőrizni lehet, és ha mind igaz, abból következik, hogy az egész program helyes. Példája egy faktoriálist számoló program volt, amely szorzás helyett ismételt összeadással dolgozott. A te tesztjeid ennél szerényebbek: nem bizonyítják, hogy a program minden esetben jó, csak azt, hogy a kipróbált esetekben az.

---

## Összefoglalás

| Mit ellenőrzöl? | Mivel? |
|---|---|
| egyetlen érték, szöveg, lista elemei és sorrendje | `Assert.Equal(elvárt, tényleges)` |
| tört szám | `Assert.Equal(elvárt, tényleges, 2)` |
| logikai érték | `Assert.True(érték)`, `Assert.False(érték)` |
| szövegrészlet | `Assert.Contains`, `Assert.DoesNotContain`, `Assert.StartsWith`, `Assert.EndsWith` |
| egy elem benne van-e a listában | `Assert.Contains`, `Assert.DoesNotContain` |
| a lista elemszáma | `Assert.Empty`, `Assert.NotEmpty`, `Assert.Single`; másnál `Assert.Equal(24, list.Count)` |
| van-e találat | `Assert.Null`, `Assert.NotNull` |
| ugyanaz az objektum-e | `Assert.Same`, `Assert.NotSame` |
| egy érték két határ közé esik | `Assert.InRange(tényleges, alsó, felső)` (itt a tényleges érték áll elöl!) |

- **Azt az ellenőrzést válaszd, amelyik elbukva a legtöbbet mondja.**
- **A teszt az első elbukott ellenőrzésnél megáll.**
- **Két osztálypéldány nem egyenlő attól, hogy az adataik egyformák;** két rekord igen.

A fejezet mintái egy példában. Az osztály:

```csharp
public class Playlist
{
    private readonly List<string> titles = [];

    public List<string> Titles => titles;

    public void Add(string title)
    {
        titles.Add(title);
    }

    public string First()
    {
        return titles.Count > 0 ? titles[0] : null;
    }

    public string Describe()
    {
        return $"{titles.Count} szám: {string.Join(", ", titles)}";
    }
}
```

És a tesztjei:

```csharp
public class PlaylistTests
{
    [Fact]
    public void NewPlaylist_IsEmpty()
    {
        Playlist playlist = new();

        Assert.Empty(playlist.Titles);
        Assert.Null(playlist.First());
    }

    [Fact]
    public void Add_TwoTitles_KeepsOrder()
    {
        Playlist playlist = new();
        playlist.Add("Papírhajó");
        playlist.Add("Két megálló");

        List<string> expected = ["Papírhajó", "Két megálló"];
        Assert.Equal(expected, playlist.Titles);                  // lista: elemek és sorrend
        Assert.StartsWith("2 szám", playlist.Describe());         // szöveg eleje
        Assert.Contains("Két megálló", playlist.Describe());      // szövegrészlet
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** A `Book` az 1.4 feladat osztálya. Melyik teszt zöld, és melyik piros?

```csharp
public class QuizTests
{
    [Fact]
    public void A()
    {
        List<int> expected = [3, 1, 2];
        List<int> actual = [1, 2, 3];
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void B()
    {
        Assert.Equal("Tüskevár", "tüskevár");
    }

    [Fact]
    public void C()
    {
        Book first = new("Tüskevár", "Fekete István", 1957);
        Book second = new("Tüskevár", "Fekete István", 1957);
        Assert.Equal(first, second);
    }

    [Fact]
    public void D()
    {
        Book first = new("Tüskevár", "Fekete István", 1957);
        Book second = first;
        second.Borrow();
        Assert.Same(first, second);
        Assert.True(first.IsBorrowed);
    }

    [Fact]
    public void E()
    {
        List<string> names = [""];
        Assert.Empty(names);
    }

    [Fact]
    public void F()
    {
        Assert.Contains("vár", "Tüskevár");
    }
}
```

**2.** A `Book` osztályt rekorddá alakítod: `public record Book`, a törzse változatlan. Melyik teszt színe változik meg?

## Kapott program: bevásárlólista

A `ShoppingList.cs` a jegyzet `given-programs/ch03-shopping-list` mappájában van. Ehhez már **nem kapsz tesztet**, csak a szabályt és a programot. Két hiba van benne.

```csharp
// Bevásárlólista. A szabály:
//   - Add: a tétel széleiről levágja a szóközöket; üres vagy csak szóközből álló tételt nem vesz fel;
//   - Remove: törli a tételt, és igazat ad vissza; ha nincs ilyen tétel, a lista nem változik, az eredmény hamis;
//   - a tételek a felvétel sorrendjében állnak.
public class ShoppingList
{
    private readonly List<string> items = [];

    public List<string> Items => items;

    public void Add(string item)
    {
        if (item == "")
        {
            return;
        }
        items.Add(item.Trim());
    }

    public bool Remove(string item)
    {
        items.Remove(item);
        return true;
    }
}
```

**Előbb értsd meg:**

1. Írd ki a szabályból a teszteseteket: melyik metódus, milyen helyzetben, mit kell tennie?
2. Mit ad vissza a `Remove`, ha a tétel nincs a listán? Mit kellene?
3. Mi történik, ha valaki három szóközt ad hozzá a listához?

**Módosítsd:**

1. Készíts `Shopping` és `Shopping.Tests` projektet, és írd meg a teszteket **csak a szabály alapján**: új lista; két tétel sorrendje; szóközök a szélén; üres és szóközökből álló tétel; meglévő és nem létező tétel törlése. Mindegyikhez a legbeszédesebb `Assert` ellenőrzést válaszd.
2. Futtasd őket. Ha nem lett pontosan két piros, nézd át a teszteseteidet.
3. Javítsd ki a két hibát.
4. Új szabály: ugyanaz a tétel csak egyszer szerepelhet a listán, és a kis- és nagybetű nem számít. Írd meg előbb a tesztet, aztán a programot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott program a tesztjeiddel (az üres tétel egy két adatsoros `[Theory]`) | 5 zöld, 2 piros |
| A két piros | a három szóköz: `Assert.Empty() Failure: Collection was not empty`; a nem létező tétel törlése: `Expected: False`, `Actual: True` |
| A javított program | 7 zöld |

## Gyakorló feladatok

1. **Monogram.** `Names.Initials(string fullName)`: `Nagy Éva` → `N. É.`, `Kovács Anna Mária` → `K. A. M.`. Mi legyen a felesleges szóközökkel és az üres névvel? Döntsd el, és írd bele a tesztek nevébe.
2. **Szerző könyvei.** A `Library` kapjon `FindByAuthor(string author)` metódust, amely listát ad vissza. Három teszt: nulla, egy és két találat. Miért jobb itt az üres lista, mint a `null`?
3. **Beszédesebben.** Írd át ezeket úgy, hogy a piros üzenet többet mondjon: (a) `Assert.True(name == "Anna");` (b) `Assert.True(list.Count == 0);` (c) `Assert.True(text.Contains("hiba"));` (d) `Assert.False(book == null);` (e) `Assert.True(number >= 1 && number <= 90);`
4. **Szavak.** `TextTools.Words(string sentence)`: a mondat szavai listában, írásjelek nélkül, kisbetűvel. Teszteld egy rövid mondattal, két szóközzel a szavak között, és üres szöveggel.
5. **Lejátszási lista.** Az összefoglalás `Playlist` osztálya kapjon `Remove(string title)` és `MoveToTop(string title)` metódust. A tesztek a teljes listát ellenőrizzék, ne csak a darabszámot. Miért?
6. **Másolat vagy eredeti?** A `Playlist.Titles` magát a belső listát adja ki. Írj tesztet arra, hogy a `playlist.Titles.Clear()` **ne** ürítse ki a lejátszási listát. Piros lesz. Hogyan javítod ki az osztályt (C#-jegyzet 19.2)?
7. **Rekord.** Készíts `Song` rekordot (`Title`, `Performer`, `Seconds`), és egy metódust, amely egy `Cím;Előadó;Másodperc` alakú sorból ilyet készít. Miért elég itt egyetlen `Assert.Equal`?
8. **Keresd meg!** A `xUnit2013` figyelmeztetés a listák elemszámáról szól. Keresd meg a leírását az xunit.net oldalán: melyik darabszámoknál szól, és mit ajánl helyettük?

> **Vizsgaszemmel.**
>
> - **A szöveg pontos alakja a vizsgafeladatban is számít:** a szóköz, az ékezet, a gondolatjel és a kötőjel különbözik. Az `Assert.Equal` olyan helyen is megtalálja az eltérést, ahol a szem átsiklik rajta.
> - **A `null` eredményre mindig gondolj:** a „nincs találat” ugyanolyan eset, mint a többi.
> - **Ha megkérdezik, miért ezt az ellenőrzést választottad,** a jó válasz a hibaüzenet: ebből derül ki leghamarabb, mi a baj.

<!-- pdf-page-break -->

# 04 – Kivételek tesztelése

| | |
|---|---|
| **Témakör** | `Assert.Throws`; a lambdakifejezés szerepe; a kivétel típusa, paramétere és üzenete; változatlan állapot a hiba után; `Assert.Multiple`; hibás szöveges bemenet |
| **Előfeltétel** | 03. fejezet; C#-jegyzet: 10. fejezet (kivételkezelés), 25.1 és 25.2 (értelmező osztály, pénztár) |
| **Törzsfeladatok** | 4.1, 4.2, 4.3 |
| **Becsült idő** | kb. 4 tanóra |

Egy jó osztály nem engedi magát elrontani: a negatív adományt, az üres nevet, a túl nagy rendelést visszautasítja, és kivételt dob. Ez is szabály, tehát ezt is tesztelni kell. Csakhogy az eddigi tesztjeid egy kivételtől mindig pirosak lettek. Most olyan teszt kell, amely éppen akkor zöld, ha a kivétel **megérkezik**.

---

## 4.1 Adomány

**Cél:** a C#-jegyzet 10.3 feladatának `Donation` osztálya hibás adatból nem készít objektumot. A tesztek ezt írják le.

**A tesztelt osztály:**

```csharp
public class Donation
{
    public string Name { get; }
    public DateOnly Date { get; }
    public int Amount { get; }

    public Donation(string name, DateOnly date, int amount)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(name));
        }
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Az adomány csak pozitív lehet.");
        }
        Name = name;
        Date = date;
        Amount = amount;
    }
}
```

> **Új elem: `Assert.Throws`**
>
> <!-- pdf-breakable -->
>
> ```csharp
> [Theory]
> [InlineData(0)]
> [InlineData(-500)]
> public void NewDonation_NotPositiveAmount_Throws(int amount)
> {
>     DateOnly date = new(2026, 11, 5);
>
>     Assert.Throws<ArgumentOutOfRangeException>(() => new Donation("Galambos Petra", date, amount));
> }
> ```
>
> - **`Assert.Throws<Típus>(…)`** akkor sikeres, ha a zárójelben kapott művelet ilyen típusú kivételt dob. Ha nem dob semmit, a teszt piros: `No exception was thrown`.
> - **`() => …`** lambdakifejezés, paraméter nélkül. A műveletet nem te futtatod le: **átadod** a keretrendszernek, hogy ő futtassa, és elkapja a kivételt. A lambda nélkül a konstruktor még az `Assert.Throws` hívása előtt lefutna.
> - **A típusnak pontosan egyeznie kell.** Az `ArgumentOutOfRangeException` az `ArgumentException` egyik fajtája, itt mégsem cserélheted fel őket. Ha a leszármazottak is jók, `Assert.ThrowsAny<ArgumentException>(…)` kell.
> - **A lambdába csak a vizsgált művelet kerüljön.** Az előkészítés maradjon kívül: ha abban keletkezne kivétel, a teszt tévedésből zöld lenne.
>
> Bővebben: [kivételek létrehozása és dobása](https://learn.microsoft.com/dotnet/csharp/fundamentals/exceptions/creating-and-throwing-exceptions)

**Működés:**

1. Készíts `Donations` és `Donations.Tests` projektet.
2. `NewDonation_ValidData_KeepsData`: jó adatokkal létrejön az objektum, és mindhárom tulajdonsága az, amit megadtál. (A kivételes esetek mellett a jó eset se maradjon ki!)
3. `NewDonation_NotPositiveAmount_Throws`: két adatsor, 0 és −500.
4. `NewDonation_MissingName_Throws`: három adatsor: `null`, `""` és `"   "`. A kivétel típusa itt `ArgumentException`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 6 sikeres: 1 + 2 + 3 |
| `amount <= 0` helyett `amount < 0` | 1 piros, a 0 forintos: `Assert.Throws() Failure: No exception was thrown` |
| `IsNullOrWhiteSpace` helyett `IsNullOrEmpty` | 1 piros, a három szóköz |
| Az összeg tesztjében `Assert.Throws<ArgumentException>` | 2 piros: `Exception type was not an exact match` |
| Elhagyod a lambdát: `Assert.Throws<…>(new Donation(…))` | fordítási hiba (`CS1503`): az `Assert.Throws` műveletet vár, nem adományt |

**Továbbfejlesztési lehetőségek:**

- Új szabály: jövőbeli dátumú adomány nincs. Hogyan teszteled, ha a „ma” minden nap más? Gondold végig; a megoldás a 07. fejezet témája.

> **Háttér: az egymilliárd dolláros hiba**
>
> A név tesztjében a `null` külön adatsort kapott. Nem véletlenül: a semmire mutató hivatkozás a programok leállásának egyik leggyakoribb oka. Kitalálója Tony Hoare brit informatikus, aki 1965-ben az ALGOL W nyelvhez tervezte a hivatkozások típusrendszerét. Azt szerette volna, hogy a fordító minden hivatkozás használatát ellenőrizze, és az biztosan biztonságos legyen. A `null` hivatkozásnak mégsem tudott ellenállni, egyszerűen azért, mert olyan könnyű volt megvalósítani. 2009-ben egy londoni konferencián „egymilliárd dolláros hibámnak” nevezte, és bocsánatot kért érte: szerinte azóta számtalan programhiba, biztonsági rés és összeomlás eredt belőle.

---

## 4.2 Mit mond a kivétel?

**Cél:** a kivétel nemcsak jelzi a bajt, hanem meg is mondja, mi az. Ellenőrzöd, hogy a jó paramétert nevezi-e meg.

**A tesztelt osztály:** a 4.1 feladat `Donation` osztálya.

> **Új elem: a kivétel adatai**
>
> <!-- pdf-breakable -->
>
> Az `Assert.Throws` **visszaadja** az elkapott kivételt, így tovább vizsgálhatod:
>
> ```csharp
> [Fact]
> public void NewDonation_NegativeAmount_TellsWhichParameterIsWrong()
> {
>     DateOnly date = new(2026, 11, 5);
>
>     ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
>         () => new Donation("Galambos Petra", date, -500));
>
>     Assert.Equal("amount", ex.ParamName);
>     Assert.Equal(-500, ex.ActualValue);
>     Assert.StartsWith("Az adomány csak pozitív lehet.", ex.Message);
> }
> ```
>
> | Tulajdonság | Melyik kivételnél? | Mi van benne? |
> |---|---|---|
> | `Message` | mindegyiknél | a szöveges üzenet |
> | `ParamName` | `ArgumentException` és fajtái | a hibás paraméter neve |
> | `ActualValue` | `ArgumentOutOfRangeException` | a visszautasított érték |
>
> Az üzenetnek miért csak az elejét nézzük? Mert a .NET az `ArgumentException` üzenetéhez hozzáfűzi a paraméter nevét, az `ArgumentOutOfRangeException` üzenetéhez pedig, ha megadtad, új sorban a visszautasított értéket is. A teljes üzenet ezért két soros:
>
> ```text
> Az adomány csak pozitív lehet. (Parameter 'amount')
> Actual value was -500.
> ```
>
> Ha csak a paraméter neve érdekel, rövidebben is leírhatod. Az első paraméter ilyenkor a várt név:
>
> ```csharp
> Assert.Throws<ArgumentOutOfRangeException>("amount", () => new Donation("Galambos Petra", date, -500));
> ```
>
> Mit érdemes ellenőrizni? A típust mindig. A paraméter nevét akkor, ha több paraméter is hibás lehet. A teljes szöveget ritkán: egy átfogalmazott mondattól nem kellene pirosnak lennie a tesztnek.

**Működés:**

1. Folytasd a 4.1 feladat megoldását: `NewDonation_NegativeAmount_TellsWhichParameterIsWrong`, a fenti minta szerint.
2. `NewDonation_EmptyName_TellsWhichParameterIsWrong`: üres névnél a `ParamName` értéke `name`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 8 sikeres: 6 + 2 |
| Az összeg vizsgálatában `nameof(amount)` helyett `nameof(name)` | 1 piros: `Expected: "amount"`, `Actual: "name"`. A 4.1 feladat tesztjei zöldek maradnak: a típus jó, csak az üzenet vezet félre |
| `Assert.StartsWith` helyett `Assert.Equal` az üzenetnél | piros: a tényleges üzenet folytatódik a paraméter nevével és a visszautasított értékkel |

**Továbbfejlesztési lehetőségek:**

- Írd át a 4.1 feladat két kivételes tesztjét a paraméternevet is ellenőrző, rövidebb alakra. Feleslegessé válik ettől a 4.2 valamelyik tesztje?

---

## 4.3 Pénztár: ami nem sikerült, ne hagyjon nyomot

**Cél:** a C#-jegyzet 25.2 feladatának boltjában egy sikertelen eladás után sem a készlet, sem a bevétel nem változhat. A kivétel megérkezése tehát csak a teszt fele.

**A tesztelt osztályok** (a kedvezmény most kimaradt belőlük):

```csharp
public class Product
{
    public string Name { get; }
    public int UnitPrice { get; }
    public int Stock { get; private set; }

    public Product(string name, int unitPrice, int stock)
    {
        Name = name;
        UnitPrice = unitPrice;
        Stock = stock;
    }

    public void Remove(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "A mennyiség csak pozitív lehet.");
        }
        if (quantity > Stock)
        {
            throw new InvalidOperationException($"Csak {Stock} db {Name} van raktáron.");
        }
        Stock -= quantity;
    }
}
```

```csharp
public class Register
{
    public int Revenue { get; private set; }
    public int SaleCount { get; private set; }

    public void Sell(Product product, int quantity)
    {
        product.Remove(quantity);               // ha nem lehet, kivételt dob, és innen már nem fut tovább
        Revenue += product.UnitPrice * quantity;
        SaleCount++;
    }
}
```

> **Új elem: változatlan állapot, `Assert.Multiple`**
>
> <!-- pdf-breakable -->
>
> Ha egy művelet kivételt dob, az objektum maradjon olyan, amilyen előtte volt. Ezért a kivételes tesztnek két ellenőrzése van: megjött-e a kivétel, **és** érintetlen-e az objektum.
>
> ```csharp
> [Fact]
> public void Sell_NotEnoughStock_NothingChanges()
> {
>     Product bread = new("kenyér", 890, 10);
>     Register register = new();
>     register.Sell(bread, 4);
>
>     Assert.Throws<InvalidOperationException>(() => register.Sell(bread, 8));
>
>     Assert.Multiple(
>         () => Assert.Equal(3560, register.Revenue),
>         () => Assert.Equal(1, register.SaleCount),
>         () => Assert.Equal(6, bread.Stock));
> }
> ```
>
> Az **`Assert.Multiple`** több ellenőrzést kap, mindegyiket lambdában. Lefuttatja **mindet**, és egyszerre jelenti az összes hibát. Nélküle a teszt az első elbukott ellenőrzésnél megállna (3.4), és nem tudnád meg, mi van a többivel.
>
> Mikor használd? Ha az ellenőrzések egymástól függetlenek, és együtt mutatják meg, mi történt. Egy-két ellenőrzéshez nem kell.

**Működés:**

1. Készíts `Shop` és `Shop.Tests` projektet.
2. `ProductTests`: a teljes készlet elvihető (0 marad); a készletnél több kivételt dob, az üzenetben a készlettel, és a készlet nem változik; 0 és −3 darab kivételt dob, és a készlet nem változik.
3. `RegisterTests`: sikeres eladás után a bevétel és az eladások száma; sikertelen eladás után semmi sem változik. Az utóbbiban legyen **előtte egy sikeres eladás**, hogy ne nullákat hasonlíts nullákhoz.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 6 sikeres: 1 + 1 + 2 a terméknél, 2 a pénztárnál |
| A `Sell` metódusban a `product.Remove(quantity);` sort a metódus végére teszed | 1 piros, két hibával egyszerre: a bevétel `3560` helyett `10680`, az eladások száma `1` helyett `2`. A készlet jó maradt |
| A `Remove` metódusban `quantity > Stock` helyett `quantity >= Stock` | 1 piros, a teljes készlet tesztje: `System.InvalidOperationException : Csak 10 db kenyér van raktáron.` Itt a kivétel nem várt vendég |

**Továbbfejlesztési lehetőségek:**

- Egy eladás több termékből is állhat. Mi történjen, ha a második termékből már nincs elég? Írd le előbb a tesztet.

---

## 4.4 Hibás sorok

**Cél:** a C#-jegyzet 25.1 feladatának értelmezője szövegből készít albumot. A hibás sorok fajtáit adatsorokban gyűjtöd össze, fájl nélkül.

**A tesztelt osztály** (az `Album` négy csak olvasható tulajdonság és egy konstruktor):

```csharp
public static class AlbumParser
{
    // Cim;Eloado;Ev;Perc
    public static Album FromCsv(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
        {
            throw new FormatException($"négy mező kell, {parts.Length} van");
        }
        return new Album(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]));
    }
}
```

> **Új elem: a hibás bemenetek is osztályokba sorolhatók**
>
> Az ekvivalenciaosztály (2.1) a hibákra is működik. Egy pontosvesszős sorban ezek a tipikus bajok, mindegyikből elég egy példa:
>
> - üres sor;
> - kevesebb mező a kelleténél, több mező a kelleténél;
> - szöveg áll szám helyett;
> - hiányzik egy érték, de a pontosvessző megvan.
>
> Hogyan ellenőrzöd, hogy egy művelet **nem** dob kivételt? Sehogy külön: ha dob, a teszt magától piros lesz. Elég a jó eredményt ellenőrizni.

**Működés:**

1. Készíts `Music` és `Music.Tests` projektet az `Album` és az `AlbumParser` osztállyal.
2. `FromCsv_ValidLine_FillsEveryProperty`: egy jó sor, mind a négy tulajdonság ellenőrzésével.
3. `FromCsv_BadLine_ThrowsFormatException`: öt adatsor, a fenti lista szerint.
4. `FromCsv_WrongFieldCount_MessageTellsCount`: három, illetve öt mezőnél az üzenet vége `3 van`, illetve `5 van`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 8 sikeres: 1 + 5 + 2 |
| `parts.Length != 4` helyett `parts.Length < 4` | 2 piros, mindkettő az ötmezős sor |
| Az `Album` létrehozásakor felcseréled az évet és a perceket | 1 piros, a jó sor tesztje: `Expected: 2019`, `Actual: 41`. A kivételes tesztek ezt nem veszik észre |
| Új adatsor: `"Hazafelé;Borostyán;2019;99999999999"` | piros: `FormatException` helyett `OverflowException` érkezik, mert a szám nem fér el egy `int` változóban. Hiba ez? Döntsd el, mit vársz, és igazítsd hozzá a programot vagy a tesztet |

**Továbbfejlesztési lehetőségek:**

- A −5 perces album ma átjut az értelmezőn. Hová kerüljön az ellenőrzés: az `AlbumParser` vagy az `Album` osztályba? Hová kerül ettől a teszt?

---

## Összefoglalás

- **`Assert.Throws<Típus>(() => művelet)`** akkor zöld, ha pontosan ilyen típusú kivétel érkezik; a leszármazottakat az `Assert.ThrowsAny` fogadja el.
- **A lambdába csak a vizsgált művelet kerül.** Az előkészítés kívül marad.
- **Az elkapott kivételt megkapod:** `ParamName`, `Message`, `ActualValue`.
- **Kivétel után az állapot ne változzon:** ezt külön ellenőrizd.
- **`Assert.Multiple`** minden ellenőrzést lefuttat, és az összes hibát jelenti.
- **A nem várt kivételtől a teszt magától piros.**

A fejezet mintái egy példában. Az osztály:

```csharp
public class Kettle
{
    public const int CapacityMl = 1700;

    public int WaterMl { get; private set; }

    public void Fill(int ml)
    {
        if (ml <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ml), ml, "Csak pozitív mennyiség tölthető.");
        }
        if (WaterMl + ml > CapacityMl)
        {
            throw new InvalidOperationException($"Legfeljebb {CapacityMl - WaterMl} ml fér még bele.");
        }
        WaterMl += ml;
    }
}
```

És a tesztjei:

```csharp
public class KettleTests
{
    [Fact]
    public void Fill_TooMuch_ThrowsAndLevelIsUnchanged()
    {
        Kettle kettle = new();
        kettle.Fill(1000);                                        // előkészítés: a lambdán kívül

        InvalidOperationException ex =                            // a teszt megkapja a kivételt
            Assert.Throws<InvalidOperationException>(() => kettle.Fill(701));

        Assert.Contains("700 ml", ex.Message);                    // jó üzenet
        Assert.Equal(1000, kettle.WaterMl);                       // változatlan állapot
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Fill_NotPositive_Throws(int ml)
    {
        Kettle kettle = new();

        Assert.Throws<ArgumentOutOfRangeException>("ml", () => kettle.Fill(ml));   // a paraméter neve is
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Persely: melyik teszt zöld, melyik piros, és miért? A pirosaknál a program hibás, vagy a teszt?

```csharp
public class MoneyBox
{
    public int Amount { get; private set; }

    public void Put(int coin)
    {
        if (coin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(coin));
        }
        Amount += coin;
    }

    public void Take(int amount)
    {
        Amount -= amount;
        if (Amount < 0)
        {
            throw new InvalidOperationException("Nincs ennyi pénz a perselyben.");
        }
    }
}
```

```csharp
public class MoneyBoxTests
{
    [Fact]
    public void A()
    {
        MoneyBox box = new();

        Assert.Throws<ArgumentException>(() => box.Put(0));
    }

    [Fact]
    public void B()
    {
        MoneyBox box = new();

        Assert.ThrowsAny<ArgumentException>(() => box.Put(0));
    }

    [Fact]
    public void C()
    {
        MoneyBox box = new();
        box.Put(200);

        Assert.Throws<InvalidOperationException>(() => box.Take(200));
    }

    [Fact]
    public void D()
    {
        MoneyBox box = new();
        box.Put(200);

        Assert.Throws<InvalidOperationException>(() => box.Take(300));
        Assert.Equal(200, box.Amount);
    }

    [Fact]
    public void E()
    {
        MoneyBox box = new();
        box.Put(-100);

        Assert.Throws<ArgumentOutOfRangeException>(() => box.Put(0));
    }

    [Fact]
    public void F()
    {
        MoneyBox box = new();
        box.Put(200);

        box.Take(200);
    }
}
```

## Kapott program: uszodabérlet

A `SwimPass.cs` a jegyzet `given-programs/ch04-swim-pass` mappájában van. A szabály a fájl elején áll. **Három hiba** van benne; teszt nincs hozzá.

```csharp
// Uszodabérlet. A szabály:
//   - a tulajdonos neve nem lehet üres: ArgumentException;
//   - a bérlet 1–50 alkalomra szól, más számra ArgumentOutOfRangeException;
//   - Use: egy alkalom felhasználása; ha nincs több alkalom: InvalidOperationException,
//     és a hátralévő alkalmak száma nem változik;
//   - Extend: további alkalmak (felső határ nélkül); nem pozitív számra ArgumentOutOfRangeException.
public class SwimPass
{
    public const int MaxEntries = 50;

    public string Owner { get; }
    public int EntriesLeft { get; private set; }

    public SwimPass(string owner, int entries)
    {
        if (owner == "")
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(owner));
        }
        if (entries < 0 || entries > MaxEntries)
        {
            throw new ArgumentOutOfRangeException(nameof(entries), entries, "1 és 50 közötti szám kell.");
        }
        Owner = owner;
        EntriesLeft = entries;
    }

    public void Use()
    {
        EntriesLeft--;
        if (EntriesLeft < 0)
        {
            throw new InvalidOperationException("Nincs több alkalom a bérleten.");
        }
    }

    public void Extend(int entries)
    {
        if (entries <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entries), entries, "Csak pozitív szám adható hozzá.");
        }
        EntriesLeft += entries;
    }
}
```

**Előbb értsd meg:**

1. Gyűjtsd ki a szabályból: melyik metódus, milyen bemenetre, milyen kivételt dob?
2. Melyik szabályhoz tartozik határérték? Mi a két oldala?
3. Mennyi az `EntriesLeft` értéke, ha egy egyalkalmas bérletet kétszer használnak?

**Módosítsd:**

1. Készíts `Swimming` és `Swimming.Tests` projektet, és írd meg a teszteket a szabály alapján. Ne feledkezz meg a hiba utáni állapotról.
2. Futtasd: mind a három hibához legyen legalább egy piros teszted.
3. Javítsd ki a programot, hibánként futtatva a teszteket.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Új bérlet 0 alkalomra | a kapott program elfogadja; a javított `ArgumentOutOfRangeException` kivételt dob |
| Új bérlet `null` vagy csupa szóköz névvel | a kapott program elfogadja; a javított `ArgumentException` kivételt dob |
| Egyalkalmas bérlet kétszer | mindkét program kivételt dob, de a kapottban az `EntriesLeft` utána −1 |
| A javított program az összes teszteddel | mind zöld |

## Gyakorló feladatok

1. **Vízforraló.** Az összefoglalás `Kettle` osztálya kapjon `Pour(int ml)` metódust: nem pozitív mennyiségre és a bent lévőnél többre más-más kivételt dob. Írd meg előbb a teszteket.
2. **Pontosan vagy nagyjából?** Melyik zöld, ha a művelet `ArgumentNullException` kivételt dob: `Assert.Throws<ArgumentException>`, `Assert.ThrowsAny<ArgumentException>`, `Assert.ThrowsAny<Exception>`? Próbáld ki a `"alma".Contains(null)` hívással. Miért rossz ötlet mindig az utolsót használni?
3. **`bool` vagy kivétel?** Az 1.4 feladat `Borrow` metódusa hamisat ad, a 4.3 feladat `Remove` metódusa kivételt dob, ha nem sikerül. Írj egy-egy érvet mindkettő mellett, és nézd meg, mit ír erről a C#-jegyzet 10.3 feladata.
4. **Időpont.** `TimeParser.Parse(string text)`: az `8:05` alakú szövegből `TimeOnly` lesz. Hibás bemenetek: üres szöveg, `8`, `25:00`, `8:60`, `nyolc`. Mindegyikre `FormatException` kell, az üzenetben az eredeti szöveggel.
5. **Pénztár, kedvezménnyel.** Tedd vissza a `Register` osztályba a C#-jegyzet 25.2 feladatának kedvezményét (10 000 Ft fölött 5%), és írj hozzá határérték-tesztet. A meglévő hat teszt közül melyiket kell átírni?
6. **Hol keletkezett?** Írj olyan tesztet, amely rosszul van megírva: az előkészítése dob kivételt a lambdán belül, és ezért zöld, pedig a vizsgált művelet hibás. Javítsd ki.
7. **Keresd meg!** Az xUnitban van `Record.Exception` is. Mire jó, és miben más, mint az `Assert.Throws`?

> **Vizsgaszemmel.**
>
> - **A hibás bemenet minden vizsgarészben előkerülhet:** hibás űrlapmező, hiányzó adat, nem létező azonosító. Aki a teszteknél végiggondolta a hibák fajtáit, a programjából sem hagyja ki őket.
> - **A tesztdokumentációban a hibás eset is teszteset:** bemenet, elvárt hibaüzenet, tényleges eredmény.
> - **Az adatok épségére is gondolj:** a hibaüzenet kevés, ha közben az adat fele már megváltozott.

<!-- pdf-page-break -->

# 05 – A tesztosztály felépítése

| | |
|---|---|
| **Témakör** | közös előkészítés a konstruktorban; adatsorok nem állandó értékekből (`[MemberData]`); takarítás (`Dispose`); megosztott, lassú előkészítés (`IClassFixture`); kiírás tesztből; önálló tesztek |
| **Előfeltétel** | 04. fejezet; C#-jegyzet: 09. fejezet (fájlkezelés), 19.1 (konstruktorok), 20.1 (statikus tag), 24. fejezet (interfész) |
| **Törzsfeladatok** | 5.1, 5.2, 5.5 |
| **Becsült idő** | kb. 5 tanóra |

Az 1.4 feladatban hatszor írtad le ugyanazt a sort: `Book book = new("Tüskevár", …);`. Tíz tesztnél ez még belefér, ötvennél már nem. Ebben a fejezetben rendet raksz a tesztosztályban: a közös előkészítés egy helyre kerül. Közben végig egy szabályra figyelsz: **a tesztek ettől sem függhetnek egymástól.**

---

## 5.1 Közös előkészítés

**Cél:** egy bevásárlókosár négy tesztje ugyanabból a helyzetből indul: két tétel van a kosárban. Ezt csak egyszer írod le.

**A tesztelt osztály:**

```csharp
public class Basket
{
    private readonly List<int> prices = [];

    public int Count => prices.Count;
    public int Total => prices.Sum();

    public void Add(int price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }
        prices.Add(price);
    }

    public void Clear()
    {
        prices.Clear();
    }
}
```

> **Új elem: a tesztosztály konstruktora**
>
> <!-- pdf-breakable -->
>
> A közös objektum a tesztosztály mezőjébe kerül, az előkészítése a konstruktorába:
>
> ```csharp
> public class BasketTests
> {
>     private readonly Basket basket;
>
>     public BasketTests()                        // minden teszt előtt lefut
>     {
>         basket = new Basket();
>         basket.Add(500);
>         basket.Add(300);
>     }
>
>     [Fact]
>     public void Clear_RemovesEveryItem()
>     {
>         basket.Clear();
>
>         Assert.Equal(0, basket.Count);
>         Assert.Equal(0, basket.Total);
>     }
>
>     // … a többi teszt
> }
> ```
>
> Kiüríti ez a teszt a többiek kosarát? **Nem.** Az xUnit **minden teszthez új példányt készít** a tesztosztályból, tehát a konstruktor négy tesztnél négyszer fut le, és mindegyik teszt saját kosarat kap. (Egy `[Theory]` minden adatsora külön tesztnek számít.)
>
> Mi kerüljön a konstruktorba? Csak az, ami **minden** tesztnek kell. Ha egy tesztet csak úgy lehet megérteni, hogy közben a fájl elejére görgetsz, akkor túl sok mindent vittél fel oda.

**Működés:**

1. Készíts `Baskets` és `Baskets.Tests` projektet.
2. Írd meg a mezőt, a konstruktort és a négy tesztet: `Total_TwoItems_IsSum`, `Add_ThirdItem_IncreasesTotalAndCount`, `Clear_RemovesEveryItem`, `Add_Zero_ThrowsAndBasketIsUnchanged`.
3. Végezd el a `static` próbát, és olvasd el figyelmesen az eredményt.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 4 sikeres |
| A mezőt statikussá teszed, és ott hozod létre: `private static readonly Basket basket = new();`, a konstruktorban csak a két `Add` marad | több teszt piros lesz, nem várt számokkal (például `Expected: 2`, `Actual: 7`): most már **egy** közös kosár van, és minden teszt beletesz. Hogy melyik piros, az a futás sorrendjétől is függ |
| Ugyanez a statikus mezővel, de a teszteket egyesével futtatod | mind a négy zöld. Egy teszt tehát attól is elromolhat, hogy **melyik másik** futott előtte; erről szól az 5.5 feladat |

**Továbbfejlesztési lehetőségek:**

- Az üres kosár tesztje nem fér össze ezzel a konstruktorral. Hová tennéd? (Egy osztályhoz több tesztosztály is készülhet.)

---

## 5.2 Adatsor bármiből

**Cél:** két tanóra ütközését vizsgálod időpontokkal, és szünetek listájával is dolgozol. Az `[InlineData]` egyiket sem tudja (2.3), a `[MemberData]` igen.

**A tesztelt osztályok:**

```csharp
public class Lesson
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    public Lesson(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    // két óra akkor ütközik, ha van közös percük; az egyik vége lehet a másik kezdete
    public bool Overlaps(Lesson other)
    {
        return Start < other.End && other.Start < End;
    }
}
```

```csharp
public static class Timetable
{
    public static int LongestBreak(List<int> breaks)      // a leghosszabb szünet percben; 0, ha nincs szünet
    {
        int longest = 0;
        foreach (int minutes in breaks)
        {
            if (minutes > longest)
            {
                longest = minutes;
            }
        }
        return longest;
    }
}
```

> **Új elem: `[MemberData]` és `TheoryData`**
>
> <!-- pdf-breakable -->
>
> Az adatsorok a tesztosztály egy statikus tulajdonságába kerülnek:
>
> ```csharp
> public class TimetableTests
> {
>     public static TheoryData<List<int>, int> Breaks => new()
>     {
>         { [], 0 },
>         { [10], 10 },
>         { [10, 15, 20], 20 },
>         { [20, 15, 10], 20 },
>     };
>
>     [Theory]
>     [MemberData(nameof(Breaks))]
>     public void LongestBreak_ReturnsLargest(List<int> breaks, int expected)
>     {
>         Assert.Equal(expected, Timetable.LongestBreak(breaks));
>     }
> }
> ```
>
> - **`TheoryData<List<int>, int>`:** olyan gyűjtemény, amelynek minden sorában egy `List<int>` és egy `int` áll. A típusok sorban a tesztmetódus paraméterei. Minden belső kapcsos zárójelpár egy adatsor.
> - **A tulajdonság `public static`.** Nem lehet példányé: az adatsorokat még a tesztosztály létrehozása előtt be kell olvasni.
> - **`[MemberData(nameof(Breaks))]`** mondja meg a tesztnek, honnan vegye az adatait.
> - **Bármilyen érték kerülhet bele:** idő, dátum, lista, saját objektum.
>
> Ha elég az `[InlineData]`, maradj annál: ott az adat közvetlenül a teszt fölött áll.
>
> Bővebben: [paraméteres tesztek](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit)

**Működés:**

1. Készíts `Schedule` és `Schedule.Tests` projektet.
2. `TimetableTests`: a fenti négy adatsor. Miért van köztük növekvő és csökkenő sorrend is?
3. `LessonTests`: az első óra legyen mindig 8:00–8:45, egy `private static readonly Lesson First` mezőben. (Ez lehet közös, mert a `Lesson` objektum nem változtatható meg.)
4. A másik óra hat esete a határok két oldalán: 7:00–7:45, 7:15–8:00, 7:15–8:01, 8:10–8:20, 8:44–9:30 és 8:45–9:30. Melyik ütközik? Rajzold le őket egy idővonalra!

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 10 sikeres: 6 + 4. A *Test Explorer* a szünetek négy adatsorát valószínűleg egyetlen sorban mutatja, négy eredménnyel: a listát az xUnit nem tudja külön névvel felsorolni. Az időpontos sorok külön látszanak |
| Az `Overlaps` metódusban `Start < other.End` helyett `Start <= other.End` | 1 piros: a 8:00-kor végződő óra már ütközőnek számít |
| A tulajdonságból kihagyod a `static` szót | fordítási hiba (`xUnit1017`) |
| A tulajdonság `private` | fordítási hiba (`xUnit1016`) |

**Továbbfejlesztési lehetőségek:**

- Az ütközés kölcsönös: ha az egyik óra ütközik a másikkal, akkor fordítva is. Egészítsd ki a tesztet ezzel az ellenőrzéssel.

---

## 5.3 Takarítás a teszt után

**Cél:** egy napló fájlba ír. A tesztek ideiglenes fájlt használnak, és nem hagynak szemetet maguk után.

**A tesztelt osztály:**

```csharp
public class DiaryFile
{
    private readonly string path;

    public DiaryFile(string path)
    {
        this.path = path;
    }

    public void Append(string entry)
    {
        File.AppendAllLines(path, [entry]);
    }

    public List<string> ReadAll()                    // üres lista, ha még nincs fájl
    {
        return File.Exists(path) ? File.ReadAllLines(path).ToList() : [];
    }
}
```

> **Új elem: `IDisposable` a tesztosztályon**
>
> <!-- pdf-breakable -->
>
> Ami minden teszt **előtt** kell, a konstruktorba kerül. Ami minden teszt **után** kell, a `Dispose` metódusba:
>
> ```csharp
> public class DiaryFileTests : IDisposable
> {
>     private readonly string path;
>     private readonly DiaryFile diary;
>
>     public DiaryFileTests()                          // minden teszt előtt
>     {
>         path = Path.Combine(Path.GetTempPath(), $"diary-{Guid.NewGuid()}.txt");
>         diary = new DiaryFile(path);
>     }
>
>     public void Dispose()                            // minden teszt után, a piros után is
>     {
>         File.Delete(path);
>     }
>
>     // … a tesztek
> }
> ```
>
> - **`IDisposable`:** a .NET interfésze egyetlen metódussal, a `Dispose` nevűvel. Aki megvalósítja, azt ígéri: van mit eltakarítania. Az xUnit megnézi, hogy a tesztosztály ilyen-e, és ha igen, minden teszt után meghívja.
> - **`Path.GetTempPath()`:** a gép ideiglenes mappája.
> - **`Guid.NewGuid()`:** gyakorlatilag egyedi azonosító. Így két teszt sosem kap azonos fájlnevet.
> - **A `File.Delete` nem hibázik, ha nincs mit törölni.**
>
> A fájlos teszt lassabb és sérülékenyebb, mint a memóriában futó. Hogy mikor van rá szükség, arról a 08. fejezet szól.

**Működés:**

1. Készíts `Diary` és `Diary.Tests` projektet.
2. Írd meg a három tesztet: `ReadAll_NoFileYet_IsEmpty`, `Append_TwoEntries_KeepsOrder`, `Append_Accents_AreKept` (szövege: `árvíztűrő tükörfúrógép`).
3. A tesztek után nézz bele az ideiglenes mappába (az Intéző címsorába: `%TEMP%`): ne legyen benne `diary-` kezdetű fájl.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 3 sikeres |
| `AppendAllLines` helyett `WriteAllLines` | 1 piros: a második bejegyzés felülírta az elsőt |
| A fájlnév mindig `diary-fix.txt`, és a `Dispose` nem töröl | piros tesztek: egyik teszt a másik bejegyzését olvassa vissza. A következő futásnál még az előző futás szemete is ott van. (A próba után töröld a fájlt!) |

**Továbbfejlesztési lehetőségek:**

- Írj tesztet arra, hogy egy új `DiaryFile` objektum ugyanazzal az útvonallal visszaolvassa a korábbi bejegyzéseket.

---

## 5.4 Lassú előkészítés, egyszer

**Cél:** egy helyesírás-ellenőrző szótárának betöltése egy másodpercig tart. Négy teszt négyszer töltené be; megoldod, hogy egyszer is elég legyen.

**A tesztelt osztály** (a várakozás egy nagy szótár betöltését utánozza):

```csharp
public class WordList
{
    private readonly HashSet<string> words = [];

    public int Count => words.Count;

    public WordList()
    {
        Thread.Sleep(1000);                          // egy nagy szótár betöltését utánozza
        words.Add("alma");
        words.Add("körte");
        words.Add("szilva");
    }

    public bool IsKnown(string word)
    {
        return words.Contains(word.ToLower());
    }
}
```

> **Új elem: `IClassFixture<T>`, `ITestOutputHelper`**
>
> <!-- pdf-breakable -->
>
> ```csharp
> using Xunit.Abstractions;
>
> public class WordListTests : IClassFixture<WordList>
> {
>     private readonly WordList words;
>     private readonly ITestOutputHelper output;
>
>     public WordListTests(WordList words, ITestOutputHelper output)
>     {
>         this.words = words;
>         this.output = output;
>     }
>
>     // … a tesztek
> }
> ```
>
> - **`IClassFixture<WordList>`:** kérés a keretrendszernek: hozz létre **egyetlen** `WordList` objektumot, és add oda a tesztosztály minden példányának. Az ilyen közös előkészítést angolul *fixture*-nek hívják. A konstruktor paraméterként kapja meg.
> - **`ITestOutputHelper`:** a tesztből nem a `Console.WriteLine` ír, hanem az `output.WriteLine(…)`. A szöveg a *Test Explorer* ablakban, a teszt részleteinél jelenik meg.
>
> Mikor szabad megosztani? Ha az előkészítés **lassú**, és a tesztek **csak olvassák** a közös objektumot. Ha bármelyik módosítja, ugyanaz történik, mint az 5.1 feladat statikus kosarával.
>
> Az xUnit 3-as változatában a `using Xunit.Abstractions;` sor nem kell: az `ITestOutputHelper` ott az `Xunit` névtérben van.

**Működés:**

1. Készíts `SpellChecker` és `SpellChecker.Tests` projektet.
2. Írd meg a négy tesztet először közös előkészítés nélkül, `private readonly WordList words = new();` mezővel: `alma` ismert; `Alma` is ismert; `asztal` nem ismert; három szó van. Jegyezd fel az időt.
3. Alakítsd át `IClassFixture` használatára, és futtasd újra.
4. A negyedik teszt írja ki az `output` segítségével, hány szó van a szótárban.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Mezővel, közös előkészítés nélkül | 4 sikeres, kb. 4 másodperc |
| `IClassFixture` használatával | 4 sikeres, a szótár egyszer töltődik be: kb. 1 másodperc. (A kiírt idő ennél kevesebb is lehet, mert a keretrendszer a közös előkészítést nem számolja bele a tesztek idejébe) |
| A `Count_IsThree` teszt részletei | `A szótárban 3 szó van.` |

**Továbbfejlesztési lehetőségek:**

- Mi történne, ha a `WordList` kapna egy `Add(string word)` metódust, és azt az egyik teszt meghívná? Próbáld ki.

---

## 5.5 Aki egyedül zöld, együtt piros

**Cél:** két teszt külön-külön zöld, együtt futtatva az egyik piros. Megkeresed az okát, és a programot alakítod át úgy, hogy a tesztek ne zavarják egymást.

**A tesztelt osztály:** a futók rajtszámot kapnak, mint a C#-jegyzet 20.1 feladatában.

```csharp
public class Runner
{
    private static int lastNumber = 0;                // közös: az összes futóé

    public string Name { get; }
    public int Number { get; }

    public Runner(string name)
    {
        lastNumber++;
        Name = name;
        Number = lastNumber;
    }
}
```

**A két teszt:**

```csharp
public class RunnerTests
{
    [Fact]
    public void FirstRunner_GetsNumber1()
    {
        Runner anna = new("Anna");

        Assert.Equal(1, anna.Number);
    }

    [Fact]
    public void SecondRunner_GetsNumber2()
    {
        Runner anna = new("Anna");
        Runner bence = new("Bence");

        Assert.Equal(2, bence.Number);
    }
}
```

> **Új elem: önálló teszt (isolated test)**
>
> <!-- pdf-breakable -->
>
> A `lastNumber` statikus: az osztályé, nem egy objektumé, ezért a tesztek között sem indul újra. Az első teszt után már 1, így a második teszt futói a 2-es és a 3-as számot kapják. Hiába van minden tesztnek saját tesztosztály-példánya: a statikus adat közös.
>
> Egy teszt akkor **önálló**, ha az eredménye ugyanaz:
>
> - egyedül és a többivel együtt futtatva;
> - bármilyen sorrendben;
> - egyszer és tízszer futtatva.
>
> A sorrendre azért sem számíthatsz, mert az xUnit nem ígér semmilyet. Ráadásul a **különböző tesztosztályok** tesztjeit egyszerre, párhuzamosan futtatja; egy osztályon belül egymás után.
>
> | Mi köti össze a teszteket? | Mit tegyél? |
> |---|---|
> | statikus, írható adat a **tesztben** | legyen példányé (5.1) |
> | statikus, írható adat a **programban** | kerüljön egy objektumba |
> | ugyanaz a fájl | minden tesztnek saját fájlnév (5.3) |
> | a közös előkészítés objektumát valaki módosítja | ne legyen közös (5.4) |

**Működés:**

1. Készíts `Race` és `Race.Tests` projektet a fenti osztályokkal. Futtasd a két tesztet külön-külön (jobb klikk a teszten → *Run*), aztán együtt.
2. Javítsd ki a **programot**: a számozás kerüljön egy `RunningRace` (futóverseny) osztályba. A `Register(string name)` metódusa új futót vesz fel a saját listájára, és a lista hossza alapján ad neki számot. A `Runner` a számot kívülről, a konstruktorban kapja.
3. Írd meg az új osztály három tesztjét: az első futó száma 1; a másodiké 2; két külön verseny külön számoz.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A két eredeti teszt, külön futtatva | mindkettő zöld |
| A két eredeti teszt együtt | 1 zöld, 1 piros, például `Expected: 2`, `Actual: 3` |
| Az átalakított program három tesztje | 3 zöld, külön és együtt is |

A harmadik teszt többet mond, mint amiért írtuk: az eredeti programmal egy délelőtti és egy délutáni versenyt sem lehetett volna külön számozni. **Amit nehéz tesztelni, azt gyakran használni is nehéz.**

**Továbbfejlesztési lehetőségek:**

- Hogyan írnád meg a két eredeti tesztet úgy, hogy a program nem változik, mégis önállóak legyenek? (Segítség: a két szám különbsége.) Miért jobb mégis a programot átalakítani?

> **Háttér: a bizonytalan tesztek**
>
> Az olyan tesztet, amely ugyanarra a kódra hol zöld, hol piros, angolul *flaky*-nek hívják. A szó annyit tesz: megbízhatatlan, kiszámíthatatlan. A nagy cégek is küzdenek vele. A Google egyik mérnöke, John Micco 2016-ban közölte a saját számaikat: a tesztfuttatások nagyjából 1,5 százaléka adott ilyen bizonytalan eredményt, és a tesztjeik majdnem 16 százaléka volt valamennyire érintett. Amikor pedig egy addig zöld teszt pirosra váltott, az esetek 84 százalékában bizonytalan teszt is szerepet játszott benne. A baj nem csak az elvesztegetett idő: ha a piros szín gyakran vaklárma, egy idő után senki sem nézi meg, és a valódi hiba is átcsúszik.

---

## Összefoglalás

- **Konstruktor:** minden teszt előtt lefut. Az xUnit minden teszthez új példányt készít a tesztosztályból.
- **`Dispose`:** minden teszt után lefut, a piros után is; ehhez a tesztosztály megvalósítja az `IDisposable` interfészt.
- **`[MemberData(nameof(…))]` és `TheoryData<…>`:** adatsorok időpontból, dátumból, listából, objektumból.
- **`IClassFixture<T>`:** lassú, csak olvasott előkészítés, egyszer az egész tesztosztálynak.
- **`ITestOutputHelper`:** kiírás tesztből.
- **Önálló teszt:** egyedül, együtt és bármilyen sorrendben ugyanazt adja. Ellensége a közös, írható adat.

A fejezet mintái egy példában. Az osztály:

```csharp
public class Fridge
{
    private readonly Dictionary<string, DateOnly> foods = [];

    public int Count => foods.Count;

    public void Put(string name, DateOnly bestBefore)
    {
        foods[name] = bestBefore;
    }

    public bool IsExpired(string name, DateOnly today)
    {
        return today > foods[name];
    }
}
```

És a tesztjei:

```csharp
public class FridgeTests
{
    private readonly Fridge fridge = new();                  // minden tesztnek új hűtő

    public FridgeTests()                                     // közös előkészítés
    {
        fridge.Put("tej", new DateOnly(2026, 12, 24));
    }

    public static TheoryData<DateOnly, bool> Days => new()   // nem állandó értékek adatsorai
    {
        { new DateOnly(2026, 12, 23), false },
        { new DateOnly(2026, 12, 24), false },
        { new DateOnly(2026, 12, 25), true },
    };

    [Theory]
    [MemberData(nameof(Days))]
    public void IsExpired_AroundBestBefore(DateOnly today, bool expected)
    {
        Assert.Equal(expected, fridge.IsExpired("tej", today));
    }

    [Fact]
    public void Put_AnotherFood_CountIsTwo()
    {
        fridge.Put("sajt", new DateOnly(2027, 1, 10));

        Assert.Equal(2, fridge.Count);
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Eredményjelző: melyik teszt zöld, melyik piros? (A `D` két adatsora két teszt.) Melyiknek az eredménye függ attól, hogy a többi lefutott-e előtte?

```csharp
public class Scoreboard
{
    public static int Boards { get; private set; }

    public int Home { get; private set; }
    public int Away { get; private set; }

    public Scoreboard()
    {
        Boards++;
    }

    public void HomeGoal()
    {
        Home++;
    }

    public void AwayGoal()
    {
        Away++;
    }
}
```

```csharp
public class ScoreboardTests
{
    private readonly Scoreboard board = new();

    public ScoreboardTests()
    {
        board.HomeGoal();
    }

    [Fact]
    public void A()
    {
        Assert.Equal(1, board.Home);
    }

    [Fact]
    public void B()
    {
        board.HomeGoal();

        Assert.Equal(2, board.Home);
    }

    [Fact]
    public void C()
    {
        Assert.Equal(0, board.Home);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void D(int goals)
    {
        for (int i = 0; i < goals; i++)
        {
            board.AwayGoal();
        }

        Assert.Equal(goals, board.Away);
    }

    [Fact]
    public void E()
    {
        Assert.Equal(1, Scoreboard.Boards);
    }
}
```

## Kapott program: zenegép

Most a **program jó, és a tesztek rosszak**. A `Jukebox.cs` és a `JukeboxTests.cs` a jegyzet `given-programs/ch05-jukebox` mappájában van.

```csharp
// Zenegép. A szabály:
//   - Insert: a bedobott pénz hozzáadódik az egyenleghez;
//   - Play: egy szám 100 Ft; ha van rá pénz, levonja, felveszi a címet a lejátszottak közé, és igazat ad;
//     ha nincs, hamisat ad, és semmi sem változik.
public class Jukebox
{
    public const int PricePerSong = 100;

    private readonly List<string> played = [];

    public int Credit { get; private set; }
    public List<string> Played => played.ToList();

    public void Insert(int amount)
    {
        Credit += amount;
    }

    public bool Play(string title)
    {
        if (Credit < PricePerSong)
        {
            return false;
        }
        Credit -= PricePerSong;
        played.Add(title);
        return true;
    }
}
```

```csharp
public class JukeboxTests
{
    private static readonly Jukebox jukebox = new();

    [Fact]
    public void Test1_NewJukebox_HasNoCredit()
    {
        Assert.Equal(0, jukebox.Credit);
    }

    [Fact]
    public void Test2_Insert_IncreasesCredit()
    {
        jukebox.Insert(200);

        Assert.Equal(200, jukebox.Credit);
    }

    [Fact]
    public void Test3_Play_DecreasesCredit()
    {
        jukebox.Play("Papírhajó");

        Assert.Equal(100, jukebox.Credit);
    }

    [Fact]
    public void Test4_Play_TitleIsRemembered()
    {
        jukebox.Play("Két megálló");

        List<string> expected = ["Papírhajó", "Két megálló"];
        Assert.Equal(expected, jukebox.Played);
    }

    [Fact]
    public void Test5_Play_NoCredit_IsRefused()
    {
        Assert.False(jukebox.Play("Glass"));
    }
}
```

**Előbb értsd meg:**

1. Milyen sorrendben kellene lefutniuk a teszteknek ahhoz, hogy mind zöld legyen?
2. Miért nem elég, hogy a nevükben ott a sorszám?
3. Melyik teszt lenne zöld, ha egyedül futtatnád?

**Módosítsd:**

1. Készíts `Music` és `Music.Tests` projektet a két fájllal, és futtasd a teszteket.
2. Alakítsd át a tesztosztályt: minden teszt új zenegépet kapjon, és maga készítse elő, amire szüksége van. A nevekből tűnjön el a sorszám.
3. Az utolsó teszt keveset ellenőriz: a szabály szerint sikertelen lejátszásnál **semmi** sem változik. Egészítsd ki, és az egyenleg legyen 99 Ft, a határ alatt.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott tesztek együtt | több piros; hogy melyik, az a futás sorrendjétől függ |
| A `Test3_Play_DecreasesCredit` egyedül | piros: nincs, aki pénzt dobjon be előtte |
| Az átalakított tesztek együtt, és bármelyik egyedül | mind zöld |

## Gyakorló feladatok

1. **Könyvtár, rendezve.** Alakítsd át a 3.3 feladat `LibraryTests` osztályát: a két könyv és a könyvtár kerüljön a konstruktorba. Melyik tesztnek nem jó ez az előkészítés, és mit kezdesz vele?
2. **Uszoda, `TimeOnly` értékkel.** Írd át a 2.3 feladat tesztjét `[MemberData]` használatára, hogy az idő egyetlen paraméter legyen. Melyik változat olvashatóbb?
3. **Osztók, listával.** A 3.2 feladat `Divisors` metódusához készíts `TheoryData<int, List<int>>` adatsorokat: 1, 7, 12, 36.
4. **Ideiglenes mappa.** Az 5.3 feladat mintájára írj olyan tesztosztályt, amely minden tesztnek saját **mappát** készít, és a végén a tartalmával együtt törli (`Directory.Delete(path, true)`).
5. **Kettő az egyben.** Egy tesztosztály konstruktora írja ki az `output` segítségével: `előkészítés`, a `Dispose` metódusa pedig: `takarítás`. Mit látsz egy háromsoros `[Theory]` részleteinél?
6. **Mennyi a közös?** Az alábbiak közül melyiket tennéd konstruktorba, melyiket `IClassFixture` mögé, és melyiket hagynád a tesztben? (a) üres bevásárlólista; (b) egy 200 000 soros szótár beolvasása; (c) egy 99 forintos egyenleg az egyik határértékhez; (d) ideiglenes fájlnév.
7. **Keresd meg!** Hogyan lehet az xUnitban egy tesztet átmenetileg kihagyni (*skip*), és miért kell hozzá indoklást írni?

> **Vizsgaszemmel.**
>
> - **A tesztjeidet más gépen is lefuttathatják:** ne függjenek a te mappáidtól, a sorrendtől vagy egy ottfelejtett fájltól.
> - **A rövid, áttekinthető teszt a kódod minőségéről is árulkodik.** Ha ugyanaz a négy sor tízszer szerepel, vidd egy helyre.
> - **Bemutató előtt futtasd le az összes tesztet kétszer egymás után.** Ha másodszorra más az eredmény, van még egy önállósági hibád.

<!-- pdf-page-break -->

# 06 – Kiszervezés a felületről: konzol és Windows Forms

| | |
|---|---|
| **Témakör** | a számolás kiemelése a gomb és a főprogram mögül; osztálykönyvtár; a felület állapota egy objektumban; a gép területi beállításától független szöveg; `net10.0-windows` tesztprojekt |
| **Előfeltétel** | 05. fejezet; C#-jegyzet: 25. fejezet (tesztelhető kód, több projekt); a 6.1, a 6.3 és a 6.4 feladathoz a [Windows Forms feladatgyűjtemény](https://github.com/JuhaszZoltan/WinFormsTaskCollection2026) (a továbbiakban: **GUI-gyűjtemény**) 01–03. fejezete |
| **Törzsfeladatok** | 6.1, 6.2, 6.3 |
| **Becsült idő** | kb. 5 tanóra |

Az első rész osztályai készen várták a tesztet: megkaptak egy adatot, és visszaadtak egy eredményt. A te programjaid valószínűleg nem ilyenek. A számolás a gomb eseménykezelőjében van, a `ReadLine` és a `WriteLine` között. Oda a teszt nem fér be: nem tud gombot nyomni, és nem látja a képernyőt.

Ebben a fejezetben a programot alakítod át úgy, hogy tesztelni lehessen. A recept mindig ugyanaz: **ami kérdez és kiír, az marad a felületen; ami számol vagy dönt, az külön osztályba kerül.**

---

## 6.1 Áfás számla

**Cél:** a GUI-gyűjtemény 3.3 feladatában a gomb eseménykezelője számolja ki az áfát. Kiemeled onnan, és az „Ellenőrizd” táblázatot átadod a gépnek.

**A kiinduló program** (az ablak osztálya, ahogy sokan megírják):

```csharp
private void BtnCalculate_Click(object sender, EventArgs e)
{
    if (!int.TryParse(txtNet.Text, out int net) || net < 0)
    {
        MessageBox.Show("A nettó ár nemnegatív egész szám legyen!");
        return;
    }

    double rate = 0;
    if (rdbVat27.Checked)
    {
        rate = 0.27;
    }
    else if (rdbVat18.Checked)
    {
        rate = 0.18;
    }
    else if (rdbVat5.Checked)
    {
        rate = 0.05;
    }

    int vat = (int)Math.Round(net * rate, MidpointRounding.AwayFromZero);
    txtVat.Text = vat.ToString();
    txtGross.Text = (net + vat).ToString();
}
```

Négy dolog történik itt: a program **beolvas** (`txtNet.Text`), **ellenőriz** (`TryParse`), **számol** (`Math.Round`), és **kiír** (`txtVat.Text`). A számolást akarod tesztelni, de a másik három nélkül nem tudod elindítani.

> **Új elem: kiszervezés osztálykönyvtárba**
>
> <!-- pdf-breakable -->
>
> A számolás egy osztálykönyvtárba költözik (class library, C#-jegyzet 25.4). A könyvtár semmit sem tud az ablakról: nincs benne `TextBox` és `MessageBox`.
>
> | Projekt | Fajtája | Mi van benne? | Kire hivatkozik? |
> |---|---|---|---|
> | `Invoice` | Windows Forms App | az ablak: beolvas, kiír, üzen | `Invoice.Core` |
> | `Invoice.Core` | Class Library | a számolás és a szabályok | senkire |
> | `Invoice.Tests` | xUnit Test Project | a tesztek | `Invoice.Core` |
>
> ```csharp
> public static class VatCalculator
> {
>     // az áfa egész forintra kerekítve; a fél forint fölfelé
>     public static int VatOf(int net, int percent)
>     {
>         if (net < 0)
>         {
>             throw new ArgumentOutOfRangeException(nameof(net));
>         }
>         return (int)Math.Round(net * (percent / 100.0), MidpointRounding.AwayFromZero);
>     }
> }
> ```
>
> Az ablakban ennyi marad:
>
> ```csharp
> private void BtnCalculate_Click(object sender, EventArgs e)
> {
>     if (!int.TryParse(txtNet.Text, out int net) || net < 0)
>     {
>         MessageBox.Show("A nettó ár nemnegatív egész szám legyen!");
>         return;
>     }
>
>     int vat = VatCalculator.VatOf(net, SelectedPercent());
>     txtVat.Text = vat.ToString();
>     txtGross.Text = (net + vat).ToString();
> }
> ```
>
> - **A választógombokból szám lesz.** A `SelectedPercent()` az ablak saját metódusa: megnézi, melyik gomb van kiválasztva, és 27-et, 18-at, 5-öt vagy 0-t ad vissza. A könyvtárnak már csak ezt a számot kell ismernie.
> - **Az üzenetablak a felületen marad.** A könyvtár hibás adatra kivételt dob (4. fejezet). Hogy ebből piros keret vagy üzenet lesz, azt az ablak dönti el.
> - **A tesztprojekt az ablakot nem is látja**, ezért sima `net10.0` projekt lehet.

**Működés:**

1. Nyisd meg a saját Áfás számla programodat, vagy készítsd el az ablakot a GUI-gyűjtemény alapján.
2. Adj a megoldáshoz egy `Invoice.Core` nevű osztálykönyvtárat (*Class Library*), és vidd át bele a számolást a fenti minta szerint. Az ablak projektje hivatkozzon rá.
3. Adj hozzá egy `Invoice.Tests` nevű *xUnit Test Project* projektet; ez is az `Invoice.Core` projektre hivatkozzon.
4. Írj egy `[Theory]` tesztet: `VatOf_NetAndPercent_IsRoundedVat`. Az adatsorok a GUI-gyűjtemény „Ellenőrizd” táblázatából jönnek: 10 000 Ft mind a négy kulccsal, 333 Ft 27%-kal (90), 10 Ft 5%-kal (1). Vegyél hozzá egy nulla forintos sort is.
5. `VatOf_NegativeNet_Throws`: a −1 forint kivételt dob.
6. Indítsd el az ablakot is: a programnak kívülről ugyanúgy kell működnie, mint előtte.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 8 sikeres: 7 + 1 |
| A `MidpointRounding.AwayFromZero` törlése | 1 piros, a 10 forintos: `Expected: 1`, `Actual: 0`. A .NET a pontos felet a páros szomszéd felé kerekíti |
| `Math.Round` helyett csak `(int)(…)` | 2 piros: a 333 és a 10 forintos |
| „Egyszerűsítesz”: `net * percent / 100.0` | mind zöld. Biztos, hogy jó? |
| Új adatsor ugyanehhez: `[InlineData(100000000, 27, 27000000)]` | piros, `Actual: -15949673`. Százmillió forintnál a `net * percent` már nem fér el egy `int` változóban, és túlcsordul. Az eredeti zárójelezéssel ez a sor is zöld |

Az utolsó két sor a kiszervezés veszélyét mutatja: átalakítás közben is keletkezhet hiba, olyan is, ami az eredeti programban nem volt benne. **Kiszervezés után ezért mindig teszttel ellenőrizz, a szélső értékeket is.**

**Továbbfejlesztési lehetőségek:**

- A kerekítés mellett a bruttó összeadása is számolás. Írj `GrossOf` metódust, és döntsd el: külön `[Theory]` kell hozzá, vagy elég egyetlen teszt?

---

## 6.2 Évfolyamkirándulás

**Cél:** konzolos programmal ugyanez. A C#-jegyzet 1.5 feladatának főprogramja kérdez, számol és kiír; te a számolást egy osztályba viszed.

**A kiinduló program:**

```csharp
const int SeatsPerBus = 45;
const int BedsPerRoom = 4;

Console.Write("Hány diák megy? ");
int students = int.Parse(Console.ReadLine());

int buses = (int)Math.Ceiling((double)students / SeatsPerBus);
Console.WriteLine($"{buses} busz, átlagosan {(double)students / buses:F2} diák");

int rooms = (int)Math.Ceiling((double)students / BedsPerRoom);
Console.WriteLine($"Szoba: {rooms}, üres ágy: {rooms * BedsPerRoom - students}");
```

**Az átalakított program.** A `Trip.Core` könyvtárban:

```csharp
using System.Globalization;

public class TripPlan
{
    public const int SeatsPerBus = 45;
    public const int BedsPerRoom = 4;

    private static readonly CultureInfo Hungarian = new("hu-HU");

    public int Students { get; }

    public TripPlan(int students)
    {
        if (students <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(students));
        }
        Students = students;
    }

    public int Buses => (int)Math.Ceiling((double)Students / SeatsPerBus);
    public int Rooms => (int)Math.Ceiling((double)Students / BedsPerRoom);
    public int EmptyBeds => Rooms * BedsPerRoom - Students;
    public double StudentsPerBus => (double)Students / Buses;

    public string BusText => $"{Buses} busz, átlagosan {StudentsPerBus.ToString("F2", Hungarian)} diák";
}
```

A `Trip` projekt főprogramja:

```csharp
using Trip.Core;

Console.Write("Hány diák megy? ");
TripPlan plan = new(int.Parse(Console.ReadLine()));

Console.WriteLine(plan.BusText);
Console.WriteLine($"Szoba: {plan.Rooms}, üres ágy: {plan.EmptyBeds}");
```

> **Új elem: a gép területi beállítása (culture)**
>
> <!-- pdf-breakable -->
>
> A `34.333.ToString("F2")` eredménye magyar gépen `34,33`, angolon `34.33`. A szám szöveggé alakítása tehát attól is függ, **hol** fut a program. Ha a tesztben a `34,33` szöveget várod, az az otthoni gépeden zöld, egy angol nyelvű gépen piros.
>
> A biztos megoldás: megmondod, melyik nyelv szabályai szerint kéred a szöveget.
>
> ```csharp
> private static readonly CultureInfo Hungarian = new("hu-HU");
> …
> StudentsPerBus.ToString("F2", Hungarian)
> ```
>
> Ugyanez visszafelé is igaz: a `double.Parse("34,33")` és a `double.Parse("34.33")` közül mindig csak az egyik azt adja, amit vársz (C#-jegyzet 9.2).
>
> Így próbálhatod ki, mit csinál a programod egy angol gépen. A tesztosztály konstruktorába írd:
>
> ```csharp
> CultureInfo.CurrentCulture = new CultureInfo("en-US");
> ```
>
> Bővebben: [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

**Működés:**

1. Készíts `Trip` (konzolos), `Trip.Core` (osztálykönyvtár) és `Trip.Tests` projektet.
2. `Buses_EveryoneHasSeat`: 1, 45, 46, 90 és 103 diák. Miért éppen ezek? (Két határ mindkét oldala, meg a minta.)
3. `Rooms_EveryoneHasBed`: 44, 90 és 103 diák, a szobák és az üres ágyak számával.
4. `NewPlan_NoStudents_Throws`: nulla diákkal nincs terv. Az eredeti program ilyenkor `NaN` átlagot írt ki; az új osztály kivételt dob. Hogy a felhasználó erről érthető üzenetet kapjon, az a főprogram dolga: ellenőrizze a számot, mielőtt átadja, vagy kapja el a kivételt.
5. `BusText_IsHungarian`: 103 diáknál `3 busz, átlagosan 34,33 diák`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 10 sikeres: 5 + 3 + 1 + 1 |
| A `Buses` számításából kihagyod a `(double)` részt | fordítási hiba (`CS0121`): a fordító nem tudja, melyik `Math.Ceiling` kell |
| A `(double)` rossz helyen: `(double)(Students / SeatsPerBus)` | 4 piros, köztük a 103 diák: `Expected: 3`, `Actual: 2`. Az egész osztás már levágta a 13 diákot, aki így otthon maradna |
| `Buses` helyett: `Students / SeatsPerBus + 1` | 2 piros: a 45 és a 90 diák. A 103-as sor zöld marad, pedig a képlet hibás |
| A `BusText` tulajdonságból kiveszed a `, Hungarian` részt | magyar gépen minden zöld |
| Ugyanez, és a tesztosztály konstruktorában angolra állítod a nyelvet | 1 piros: `"3 busz, átlagosan 34.33 diák"` |

**Továbbfejlesztési lehetőségek:**

- Minden megkezdett 15 diák mellé kell egy kísérő tanár, és ők is buszon ülnek. Előbb számold ki kézzel három létszámra, hány busz kell, és azokból írj tesztet; a programot csak utána módosítsd.

---

## 6.3 Kávéautomata

**Cél:** a GUI-gyűjtemény 3.5 feladatában az ablak nemcsak számol, hanem **emlékszik** is: melyik ital van kiválasztva, van-e benne citrom. Ez az állapot most egy objektumba költözik, és a kényes szabályt (citrom csak teához jár) teszt védi.

**A tesztelt osztály** (`Coffee.Core`; a `Drink` felsorolás három értéke: `Coffee`, `Cocoa`, `Tea`):

```csharp
public class CoffeeOrder
{
    public const int CoffeePrice = 300;
    public const int CocoaPrice = 350;
    public const int TeaPrice = 250;
    public const int ExtraPrice = 50;

    public Drink Drink { get; private set; } = Drink.Coffee;
    public bool HasSugar { get; set; }
    public bool HasMilk { get; set; }
    public bool HasLemon { get; private set; }

    public bool CanHaveLemon => Drink == Drink.Tea;

    public void ChooseDrink(Drink drink)
    {
        Drink = drink;
        if (!CanHaveLemon)
        {
            HasLemon = false;
        }
    }

    public void SetLemon(bool wanted)
    {
        if (wanted && !CanHaveLemon)
        {
            throw new InvalidOperationException("Citrom csak teához kérhető.");
        }
        HasLemon = wanted;
    }

    public int Total
    {
        get
        {
            int total = Drink switch
            {
                Drink.Coffee => CoffeePrice,
                Drink.Cocoa => CocoaPrice,
                _ => TeaPrice,
            };
            total += HasSugar ? ExtraPrice : 0;
            total += HasMilk ? ExtraPrice : 0;
            total += HasLemon ? ExtraPrice : 0;
            return total;
        }
    }
}
```

> **Új elem: az ablak csak tükör**
>
> <!-- pdf-breakable -->
>
> Az ablak minden eseménye két dolgot tesz: **átadja** a változást a rendelésnek, aztán **megmutatja**, milyen lett.
>
> ```csharp
> private void RdbDrink_CheckedChanged(object sender, EventArgs e)
> {
>     if (rdbCoffee.Checked)
>     {
>         order.ChooseDrink(Drink.Coffee);
>     }
>     else if (rdbCocoa.Checked)
>     {
>         order.ChooseDrink(Drink.Cocoa);
>     }
>     else
>     {
>         order.ChooseDrink(Drink.Tea);
>     }
>     RefreshView();
> }
>
> private void RefreshView()                     // az ablak azt mutatja, amit a rendelés tud magáról
> {
>     chkLemon.Enabled = order.CanHaveLemon;
>     chkLemon.Checked = order.HasLemon;
>     txtTotal.Text = order.Total.ToString();
> }
> ```
>
> - **Az igazság a `CoffeeOrder` objektumban van**, nem a jelölőnégyzetekben. Az ablak semmit sem dönt el: azt sem ő tudja, mikor választható a citrom.
> - **A `RefreshView` maga is kivált eseményt:** amikor kiveszi a citrom pipáját, lefut a `ChkExtra_CheckedChanged`. Ez itt nem baj, mert az csak azt adja vissza a rendelésnek, amit az már tud.
> - **A szabály így tesztelhető.** Az „előbb tea citrommal, aztán mégis kakaó” helyzethez nem kell egérrel kattintani, elég három metódushívás.
> - **Felsorolás is lehet adatsor:** `[InlineData(Drink.Tea, 250)]`.

**Működés:**

1. Készíts `Coffee` (Windows Forms), `Coffee.Core` és `Coffee.Tests` projektet. Az ablakból elég annyi, amennyi a kipróbáláshoz kell.
2. A tesztosztály konstruktora helyett most egy mező is elég: `private readonly CoffeeOrder order = new();`. Az xUnit ezt is minden teszthez újra létrehozza (5.1).
3. Írd meg a teszteket: a három ital ára egy `[Theory]`-ban; kávé cukorral és tejjel (400); tea citrommal (300); kávéhoz citrom (kivétel, és a citrom nem kerül bele).
4. A legfontosabb: `ChooseDrink_FromTeaToCocoa_RemovesLemon`. Tea, citrom, aztán kakaó: a citrom eltűnik, az összeg 350.
5. `ChooseDrink_KeepsSugar`: italváltáskor a cukor megmarad.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 8 sikeres: 3 + 5 |
| A `ChooseDrink` metódusból törlöd a `HasLemon = false;` sort | 1 piros, a kakaós. A kattintgatós próbánál ez könnyen kimarad, mert három lépés kell hozzá |
| A `SetLemon` feltétele csak `false` | 1 piros: `No exception was thrown` |
| A `ChooseDrink` a cukrot is törli | 1 piros, a cukros |

**Továbbfejlesztési lehetőségek:**

- Új szabály: tejet és citromot nem lehet egyszerre kérni. Melyik meglévő teszt nem változhat, és milyen új tesztek kellenek?

---

## 6.4 Ha az osztály az ablak projektjében maradt

**Cél:** a GUI-gyűjtemény 2.7 feladatának (Dolgozatpontok) számolása már külön osztályban van, de ugyanabban a projektben, mint az ablak. Megoldod, hogy így is tesztelhető legyen.

**A tesztelt osztály** a `TestScores` nevű Windows Forms projektben:

```csharp
public class ScoreSheet
{
    private int sum;

    public int Count { get; private set; }
    public int Best { get; private set; }

    public void Record(int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score));
        }
        sum += score;
        Count++;
        if (score > Best)
        {
            Best = score;
        }
    }

    public double Average()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Még nincs rögzített pontszám.");
        }
        return (double)sum / Count;
    }
}
```

> **Új elem: `net10.0-windows` tesztprojekt**
>
> <!-- pdf-breakable -->
>
> Ha a tesztprojektből hivatkozol az ablak projektjére, a fordító ezt írja:
>
> ```text
> error NU1201: Project TestScores is not compatible with net10.0 (.NETCoreApp,Version=v10.0).
> Project TestScores supports: net10.0-windows7.0
> ```
>
> A Windows Forms csak Windowson létezik, ezért a projektje `net10.0-windows` célú; a tesztprojekt viszont sima `net10.0`. A tesztprojekt fájljában (duplán kattints a projekt nevére) egyetlen sort kell átírnod:
>
> ```xml
> <TargetFramework>net10.0-windows</TargetFramework>
> ```
>
> A tesztek ezután ugyanúgy futnak, mint eddig. Az osztály legyen `public`, különben a tesztprojekt nem látja.
>
> Melyiket válaszd? Új programnál az osztálykönyvtárat (6.1): a könyvtárba véletlenül sem kerülhet `MessageBox`, és egy másik felület (konzol, webes API) is használhatja. A mostani megoldás akkor jó, ha egy kész, kisebb programhoz kell gyorsan teszt.

**Működés:**

1. Vedd elő a saját Dolgozatpontok programodat, és vidd át a pontok összegét, darabszámát és a legjobb pontszámot egy `ScoreSheet` osztályba. Az ablaknak egyetlen mezője marad: `private readonly ScoreSheet sheet = new();`.
2. Adj hozzá `TestScores.Tests` projektet, hivatkozz az ablak projektjére, és fordíts: jön a fenti hiba. Javítsd ki.
3. Négy teszt: 78 és 65 pont átlaga 71,5; a legjobb pontszám megmarad, ha utána gyengébb jön; pontszám nélkül nincs átlag; −1 és 101 pont kivétel, és a darabszám 0 marad.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Fordítás `net10.0` célú tesztprojekttel | `NU1201` hiba |
| A sor átírása után | 5 sikeres: 3 + 2 |
| Az `Average` metódusból kihagyod a `(double)` részt | 1 piros: `Expected: 71.5`, `Actual: 71` |

**Továbbfejlesztési lehetőségek:**

- A *Statisztika* gomb szövege (`Átlag: 71,50 · legjobb: 78`) is lehetne a `ScoreSheet` dolga. Mi szól mellette, és mi ellene? Ha átviszed, gondolj a 6.2 feladat területi beállítására.

---

## Összefoglalás

- **Felület:** kérdez, kiír, üzen. **Osztály:** számol, dönt, emlékszik.
- **Osztálykönyvtár (`….Core`):** a felület és a tesztek is rá hivatkoznak, ő senkire.
- **Az állapot is kiszervezhető:** az ablak átadja a változást, aztán megmutatja az objektum állapotát.
- **A szám szövege a gép nyelvétől függ.** Kimenetnél és tesztnél is add meg a nyelvet: `ToString("F2", Hungarian)`.
- **Ablakos projekt teszteléséhez** a tesztprojekt is `net10.0-windows` legyen.
- **A kiszervezés után a régi program „Ellenőrizd” táblázatából tesztek lesznek.**

A fejezet mintája kicsiben: egy fotónyomtató automata rendelése, amelyet egy ablak és egy konzolos program is használhatna.

```csharp
public class PhotoOrder
{
    public const int UnitPrice = 90;
    public const int DiscountPrice = 60;
    public const int DiscountFrom = 50;                 // 50 képtől minden kép olcsóbb

    public int Count { get; private set; }

    public int Total => Count * (Count >= DiscountFrom ? DiscountPrice : UnitPrice);

    public void Add(int photos)
    {
        if (photos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(photos));
        }
        Count += photos;
    }
}
```

```csharp
public class PhotoOrderTests
{
    private readonly PhotoOrder order = new();

    [Theory]
    [InlineData(1, 90)]
    [InlineData(49, 4410)]
    [InlineData(50, 3000)]
    public void Total_OneBatch_UsesRightPrice(int photos, int expected)
    {
        order.Add(photos);

        Assert.Equal(expected, order.Total);
    }

    [Fact]
    public void Total_TwoBatches_ReachDiscountTogether()
    {
        order.Add(30);
        order.Add(20);

        Assert.Equal(3000, order.Total);
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Melyik teszt zöld egy magyar nyelvű gépen? Melyiké változik meg egy angol nyelvű gépen?

```csharp
public static class PriceLabel
{
    private static readonly CultureInfo Hungarian = new("hu-HU");

    public static string Unit(double price) => price.ToString("F1", Hungarian);

    public static string Local(double price) => price.ToString("F1");

    public static string Grouped(int price) => price.ToString("N0", Hungarian);
}
```

```csharp
public class PriceLabelTests
{
    [Fact]
    public void A() => Assert.Equal("12,5", PriceLabel.Unit(12.5));

    [Fact]
    public void B() => Assert.Equal("12,5", PriceLabel.Local(12.5));

    [Fact]
    public void C() => Assert.Equal("1 250 000", PriceLabel.Grouped(1250000));

    [Fact]
    public void D() => Assert.Equal(12.5, double.Parse("12.5"));

    [Fact]
    public void E() => Assert.Equal("90", PriceLabel.Unit(90));
}
```

**2.** Melyik kód maradjon az ablakban, és melyik kerüljön át a könyvtárba?

a) figyelmeztető üzenetablak, ha a névmező üres

b) a születési évből kiszámolt életkor

c) annak eldöntése, hogy a kölcsönző elvihet-e még egy könyvet

d) a hibás mező hátterének pirosra színezése

e) a lista rendezése pontszám szerint

## Kapott program: mosószalon

A `FrmLaundry.cs` és a `FrmLaundry.Designer.cs` a jegyzet `given-programs/ch06-laundry` mappájában van. A szabály a fájl elején áll. A program fut, de **két hiba** van a számolásában, és minden egyetlen eseménykezelőben van.

```csharp
// Mosószalon
// Egy mosás ára: 30 fokon 900 Ft, 60 fokon 1100 Ft, 90 fokon 1300 Ft; egyszerre 1-4 gép használható.
// Szárítás: minden megkezdett 10 perc 150 Ft; 0 perc is választható.
// 3000 Ft-tól (a 3000 Ft is) 10% kedvezmény jár az egész összegre.

namespace Laundry;

public partial class FrmLaundry : Form
{
    public FrmLaundry()
    {
        InitializeComponent();
    }

    private void BtnTotal_Click(object sender, EventArgs e)
    {
        int price = 900;
        if (rdb60.Checked)
        {
            price = 1100;
        }
        if (rdb90.Checked)
        {
            price = 1300;
        }

        int total = price * (int)nudMachines.Value;
        int minutes = (int)nudDrying.Value;
        total += (minutes / 10 + 1) * 150;

        if (total > 3000)
        {
            total = total * 90 / 100;
        }
        txtTotal.Text = total + " Ft";
    }
}
```

**Előbb értsd meg:**

1. Mennyit kell fizetni 30 fokon egy gépért, szárítás nélkül? Mennyit ír ki a program?
2. Melyik szabálynak van határértéke?
3. Milyen adatokkal jön ki pontosan 3000 forint?

**Módosítsd:**

1. Készíts egy `Laundry` nevű Windows Forms projektet, töröld a sablon ablakát, és add hozzá a két fájlt (*Add → Existing Item…*; a `.cs` fájlt válaszd, a Designer-fájl jön vele). A `Program.cs` a `FrmLaundry` ablakot indítsa.
2. **Előbb szervezz ki, és csak utána javíts!** Vidd át a számolást változatlanul, a hibákkal együtt egy `LaundryPrice` osztályba (`Laundry.Core`): külön metódus a mosás ára, a szárítás ára és a végösszeg.
3. Írd meg a teszteket a szabály alapján. Ha a hibákat is jól vitted át, lesz köztük piros.
4. Javítsd ki a két hibát.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| 30 fok, 1 gép, 0 perc szárítás | a kapott program 1050 Ft-ot ír ki; a jó eredmény 900 |
| 0, 1, 10 és 11 perc szárítás ára | 0, 150, 150 és 300 Ft |
| 30 fok, 3 gép, 20 perc (2700 + 300) | a jó eredmény 2700 Ft: a 3000 forintra már jár a kedvezmény |
| A javított program az összes teszteddel, és az ablakban is | mind zöld, és az ablak is a jó összeget írja ki |

## Gyakorló feladatok

1. **Sportolás.** Szervezd ki a GUI-gyűjtemény 3.4 feladatának számolását, és az „Ellenőrizd” táblázatából írj teszteket.
2. **Valutaváltó.** A GUI-gyűjtemény 3.7 feladata: melyik része kérdez, melyik dönt, melyik számol? Rajzold le, mi kerül a könyvtárba, aztán készítsd el.
3. **Taxióra.** A C#-jegyzet 25. fejezetének kapott programját (Taxióra) alakítsd át, és írj hozzá legalább hat tesztet. Melyik távolság a határérték?
4. **Kő-papír-olló.** A GUI-gyűjtemény 2.8 feladatából a „ki nyert?” döntés legyen önálló metódus: `Winner(Hand player, Hand computer)`. A kilenc párosítást egyetlen `[Theory]` ellenőrizze.
5. **Két felület, egy könyvtár.** Írj a 6.3 feladat `Coffee.Core` könyvtárához konzolos felületet is. Hány sort kellett a könyvtárban módosítani? Ha nullánál többet, mi volt az, ami az ablakhoz ragaszkodott?
6. **Nyelvi csapda.** Írj tesztet, amely magyar gépen piros, angolon zöld. Utána javítsd meg úgy, hogy mindkettőn zöld legyen.
7. **Keresd meg!** Mi az az `InternalsVisibleTo`, és mikor lenne rá szükséged?

> **Vizsgaszemmel.**
>
> - **A vizsgaremek ablakos vagy webes felülete mögött is lehet tesztelhető könyvtár.** Ha a szabályok ott vannak, a teszteléshez nem kell elindítani a programot.
> - **Az átlátható szerkezet a kód minőségéről is szól:** egy eseménykezelő, amely tíz soros, könnyebben megmagyarázható, mint egy százsoros.
> - **A bemutató gépe lehet angol nyelvű.** Próbáld ki a programodat ott is: a tizedesvessző szokott elsőként elromlani.

<!-- pdf-page-break -->

# 07 – Idő és véletlen a tesztben

| | |
|---|---|
| **Témakör** | cserélhető rész és kézzel írt helyettesítő; a „ma” mint paraméter; `TimeProvider` és próbaóra; feljegyző helyettesítő; véletlen eredmény ellenőrzése a szabályai alapján |
| **Előfeltétel** | 06. fejezet; C#-jegyzet: 12.1 (`TimeOnly`, `DateOnly`), 24.4 (cserélhető kocka) |
| **Törzsfeladatok** | 7.1, 7.2, 7.3, 7.5 |
| **Becsült idő** | kb. 5 tanóra |

Egy teszt akkor jó, ha ugyanarra a programra mindig ugyanazt mondja. De mit kezdesz a kockajátékkal, amelyik minden futásnál mást dob? Vagy az ebédrendeléssel, amelyik délelőtt még nyitva van, délután már nem? Nem ülhetsz minden reggel tízkor a gép elé, hogy lefuttasd a tesztet.

A megoldás mindig ugyanaz: a véletlent, az időt és a külvilágot a program **kívülről kapja**. Élesben az igazit, a tesztben egy olyat, amelyet te irányítasz.

---

## 7.1 Hatos után újra

**Cél:** a C#-jegyzet 24.4 feladatának kockajátéka. A szabály: aki hatost dob, újra dob, amíg el nem éri a 20 pontot. Hogyan ellenőrzöd, ha nem tudod, mikor jön hatos?

**A tesztelt osztály** (a kockáról csak annyit tud, hogy lehet vele dobni):

```csharp
public interface IDice
{
    int Roll();
}
```

```csharp
public class Game
{
    public const int Goal = 20;

    private readonly IDice dice;
    private readonly List<string> players;
    private readonly int[] scores;
    private int current;

    public string Winner { get; private set; }

    public Game(IDice dice, List<string> players)
    {
        this.dice = dice;
        this.players = players;
        scores = new int[players.Count];
    }

    public int ScoreOf(string player)
    {
        return scores[players.IndexOf(player)];
    }

    // egy játékos köre: hatos után újra dob, amíg el nem éri a célt
    public void PlayTurn()
    {
        if (Winner != null)
        {
            throw new InvalidOperationException("A játéknak már vége.");
        }

        int roll;
        do
        {
            roll = dice.Roll();
            scores[current] += roll;
        }
        while (roll == 6 && scores[current] < Goal);

        if (scores[current] >= Goal)
        {
            Winner = players[current];
        }
        current = (current + 1) % players.Count;
    }
}
```

> **Új elem: kézzel írt helyettesítő (test double)**
>
> <!-- pdf-breakable -->
>
> Élesben a játék egy `RandomDice` objektumot kap, amely a `Random` osztállyal dob. A tesztben egy olyat, amely előre megadott számokat „dob”:
>
> ```csharp
> public class ScriptedDice : IDice
> {
>     private readonly Queue<int> rolls;
>
>     public ScriptedDice(params int[] rolls)
>     {
>         this.rolls = new Queue<int>(rolls);
>     }
>
>     public int Roll()
>     {
>         return rolls.Dequeue();              // ha elfogyott, InvalidOperationException
>     }
> }
> ```
>
> - **A helyettesítő a tesztprojektben van**, nem a programban: a kész játékban nincs rá szükség.
> - **A `params int[]`** miatt a dobásokat egyszerűen felsorolhatod: `new ScriptedDice(6, 6, 3)`.
> - **A `Queue<int>`** sor: a `Dequeue` mindig a legelső elemet adja ki (C#-jegyzet 28.2). Ha a játék többször dob, mint amennyi dobást megadtál, `InvalidOperationException` keletkezik, és a teszt piros. Ez is hasznos jelzés.
>
> A helyettesítő neve angolul összefoglalóan *test double*, a filmes kaszkadőr (*stunt double*) mintájára. Aki csak előre megadott válaszokat ad, mint ez a kocka, annak *stub* a neve.
>
> Mivel minden teszt hasonló játékkal indul, érdemes egy segédmetódust írni a tesztosztályba:
>
> ```csharp
> private static Game NewGame(params int[] rolls)
> {
>     return new Game(new ScriptedDice(rolls), ["Anna", "Bence"]);
> }
> ```

**Működés:**

1. Készíts `DiceGame` és `DiceGame.Tests` projektet. A `RandomDice` osztályt is írd meg, bár tesztet most nem kap.
2. `PlayTurn_NoSix_RollsOnce`: a dobások 4, 5. Egy kör után Anna pontja 4, Bencéé 0.
3. `PlayTurn_Six_RollsAgain`: 6, 6, 3, 1. Két kör után Anna 15, Bence 1.
4. `PlayTurn_SixReachesGoal_StopsAndWins`: 6, 6, 2, 1, 6, 5. Három kör után Annának pontosan 20 pontja van, és ő nyert. Az utolsó ötöst már nem dobhatja el. Számold végig papíron!
5. `Winner_BelowGoal_IsNull`: 19 ponttal még nincs győztes.
6. `PlayTurn_AfterEnd_Throws`: a dobások 6, 6, 6, 2, 3. Az első kör után vége a játéknak, a második kör kivételt dob. Az utolsó hármasra látszólag nincs szükség; a táblázatból kiderül, miért van ott.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 5 sikeres |
| A ciklus feltételéből kimarad a `&& scores[current] < Goal` | 1 piros: `Expected: 20`, `Actual: 25`. A többi négy nem veszi észre |
| `>= Goal` helyett `> Goal` a győztesnél | 1 piros: `Expected: "Anna"`, `Actual: null` |
| A `PlayTurn` elejéről törlöd a „már vége” vizsgálatot | 1 piros: `No exception was thrown` |
| Ugyanez, de a 6. pont tesztjében csak négy dobás van (`6, 6, 6, 2`) | mind zöld, pedig a program hibás! Elfogyott a dobás, és a `Queue` **is** `InvalidOperationException` kivételt dob. A teszt rossz okból zöld |
| A 3. pont tesztjében kihagyod az utolsó dobást (`6, 6, 3`) | piros: `InvalidOperationException : Queue empty.` Bencének nem maradt dobása. Itt a **teszt** a hibás |

**Továbbfejlesztési lehetőségek:**

- Új szabály: aki 1-est dob, elveszíti az abban a körben szerzett pontjait. Milyen dobássorozat mutatja meg, hogy a szabály működik? Írd meg előbb a tesztet.

---

## 7.2 A „ma” legyen paraméter

**Cél:** a könyvtár késedelmi díja napi 50 Ft, legfeljebb 2000. A díj attól függ, milyen nap van ma, a tesztnek mégis holnap is zöldnek kell lennie.

**A tesztelt osztály:**

```csharp
public class Loan
{
    public const int FeePerDay = 50;
    public const int MaxFee = 2000;

    public string Title { get; }
    public DateOnly Due { get; }                       // eddig kell visszahozni

    public Loan(string title, DateOnly due)
    {
        Title = title;
        Due = due;
    }

    public int LateFee(DateOnly today)
    {
        int daysLate = today.DayNumber - Due.DayNumber;
        if (daysLate <= 0)
        {
            return 0;
        }
        return Math.Min(daysLate * FeePerDay, MaxFee);
    }
}
```

> **Új elem: amit kérdeznél, azt inkább kapd meg**
>
> <!-- pdf-breakable -->
>
> A díjat így is ki lehetne számolni:
>
> ```csharp
> int daysLate = DateOnly.FromDateTime(DateTime.Now).DayNumber - Due.DayNumber;      // ne így!
> ```
>
> Ezt nem lehet tesztelni: az eredmény minden nap más. A legegyszerűbb javítás, ha a mai nap **paraméter** lesz. A hívó megmondja, melyik napra kérdez:
>
> ```csharp
> int fee = loan.LateFee(DateOnly.FromDateTime(DateTime.Now));        // a főprogramban
> int fee = loan.LateFee(new DateOnly(2027, 3, 1));                   // a tesztben
> ```
>
> - **Interfész sem kell hozzá.** Ha egy metódusnak egyetlen időpont kell, a paraméter a legjobb megoldás.
> - **A program is többet tud így:** meg tudja mondani, mennyi lesz a díj holnap vagy egy hét múlva.
> - **A `DayNumber`** a napok sorszáma; két dátum különbsége így egy egyszerű kivonás.

**Működés:**

1. Készíts `LibraryFees` és `LibraryFees.Tests` projektet.
2. Az adatsorok dátumok, ezért `[MemberData]` kell (5.2). A határidő 2027. január 20.; a visszahozás napja: január 10., 20. és 21., február 28., március 1. és 2. Számold ki előre a díjakat!
3. Vegyél fel még három sort, ahol a naptár a nehéz: 2027. február 28. → március 1.; ugyanez 2028-ban, szökőévben; 2028. december 31. → 2029. január 1.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 9 sikeres |
| A `today` paraméter helyett a metódus a `DateTime.Now` értékét használja | több piros, és hogy mennyi, az a naptártól függ: 2027. január 20-ig 7, utána más |
| A napok számát kézzel számolod: `(today.Year - Due.Year) * 365 + today.DayOfYear - Due.DayOfYear` | 1 piros, az utolsó sor: `Expected: 50`, `Actual: 0`. A szökőév 366 napos. A többi nyolc dátum nem veszi észre |
| Még egyszerűbben: `(today.Month - Due.Month) * 30 + today.Day - Due.Day` | 4 piros |

Az utolsó két sor tanulsága: **dátummal ne számolj kézzel.** Használd a `DateOnly` műveleteit, és teszteld a naptár nehéz napjait.

**Továbbfejlesztési lehetőségek:**

- Hétvégén zárva van a könyvtár, ezért a hétfői visszahozás a szombati határidőhöz képest nem késés. Írd meg a tesztek adatsorait, utána a programot.

> **Háttér: az év utolsó napja**
>
> A 2008-as év utolsó napján tömegesen lefagytak a Microsoft 30 gigabájtos Zune zenelejátszói. A Microsoft közleménye szerint a belső óra kezelőprogramja hibázott, mert rosszul bánt a szökőévvel; a tanács pedig az volt, hogy mindenki merítse le a készülékét, és várja meg január elsejét. A programozói fórumokon közzétett kódrészlet egy ciklust mutatott, amely a napok számából kivonta az éveket. Szökőévben akkor vont le 366-ot, ha a napok száma **nagyobb** volt 366-nál, a ciklus viszont addig ment, amíg a szám 365 fölött volt. Pontosan 366-nál egyik sem történt meg: a ciklus sosem ért véget. Egyetlen teszt elég lett volna hozzá, a szökőév utolsó napjával.

---

## 7.3 Nyitva van még az ebédrendelés?

**Cél:** az iskolai menzán 7 és 10 óra között lehet ebédet rendelni a következő tanítási napra. Az osztály több metódusa is használja az időt, ráadásul az idő a hívások között telik. Ide már nem elég egy paraméter.

**A tesztelt osztály:**

```csharp
public class OrderDesk
{
    private static readonly TimeOnly Opening = new(7, 0);
    private static readonly TimeOnly Closing = new(10, 0);

    private readonly TimeProvider clock;
    private readonly List<string> names = [];

    public int Count => names.Count;

    public OrderDesk(TimeProvider clock)
    {
        this.clock = clock;
    }

    public bool IsOpen
    {
        get
        {
            TimeOnly time = TimeOnly.FromDateTime(clock.GetLocalNow().DateTime);
            return time >= Opening && time < Closing;
        }
    }

    // ebédet a következő tanítási napra lehet rendelni; visszaadja, melyik napra szól
    public DateOnly Order(string name)
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("Rendelni 7 és 10 óra között lehet.");
        }
        names.Add(name);

        DateOnly day = DateOnly.FromDateTime(clock.GetLocalNow().DateTime).AddDays(1);
        while (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
        {
            day = day.AddDays(1);
        }
        return day;
    }
}
```

> **Új elem: `TimeProvider`, próbaóra**
>
> <!-- pdf-breakable -->
>
> A **`TimeProvider`** a .NET cserélhető órája. A program tőle kérdezi meg az időt: `clock.GetLocalNow()`. A főprogram az igazi órát adja át, a teszt egy olyat, amelyet te állítasz be:
>
> ```csharp
> OrderDesk desk = new(TimeProvider.System);                      // élesben: a gép órája
> OrderDesk desk = new(new FakeClock(2027, 1, 14, 9, 59));        // tesztben: mindig 9:59
> ```
>
> A próbaórát a tesztprojektbe írod:
>
> ```csharp
> public class FakeClock : TimeProvider
> {
>     private DateTimeOffset now;
>
>     public FakeClock(int year, int month, int day, int hour, int minute)
>     {
>         now = new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero);
>     }
>
>     public override DateTimeOffset GetUtcNow() => now;
>     public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;      // az időzóna ne számítson
>
>     public void Advance(TimeSpan time)
>     {
>         now += time;
>     }
> }
> ```
>
> - **Öröklődés:** a `FakeClock` egy `TimeProvider`, amely két dolgot felülír: mennyi az idő, és milyen időzónában vagyunk (C#-jegyzet 22. fejezet).
> - **Az `Advance`** előretekeri az órát. A teszt így „egy percet vár” anélkül, hogy várna.
> - **A tesztben `Thread.Sleep` ne legyen.** Lassú, és attól függ, mennyire gyors a gép.
>
> A Microsoftnak is van kész próbaórája: a `Microsoft.Extensions.TimeProvider.Testing` csomag `FakeTimeProvider` osztálya. Ennyi feladathoz a saját tíz sorod is elég.
>
> Bővebben: [TimeProvider](https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview)

**Működés:**

1. Készíts `Canteen` és `Canteen.Tests` projektet.
2. `IsOpen_DependsOnTime`: 6:59, 7:00, 9:59 és 10:00.
3. `Order_Thursday_IsForFriday`: 2027. január 14. csütörtök, a rendelés 15-ére szól.
4. `Order_Friday_IsForMonday`: január 15. péntek, a rendelés 18-ára szól.
5. `Order_ClosingWhileWaiting_ThrowsAndIsNotCounted`: 9:59-kor Anna még rendel. Egy perc múlva Bence már nem tud, és a rendelések száma 1 marad.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 7 sikeres: 4 + 3 |
| `time < Closing` helyett `<=` | 2 piros: a 10:00 és a várakozós teszt |
| A `while` ciklus helyett `if` | 1 piros: `Expected: 2027. 01. 18.`, `Actual: 2027. 01. 17.` Szombatból vasárnap lett |
| Az osztály a `TimeProvider.System` óráját kérdezi a `clock` helyett | több piros; hogy melyik, attól függ, mikor futtatod |

**Továbbfejlesztési lehetőségek:**

- Tanítási szünetben sincs ebéd. A szünnapok listáját is kívülről kapja az osztály. Hány meglévő tesztet kell átírni, ha a lista a konstruktor új paramétere?

---

## 7.4 Kinek ment üzenet?

**Cél:** a könyvtár emlékeztetőt küld annak, akinek holnap jár le a könyve. A teszt nem küldhet igazi SMS-t, mégis tudnia kell, kinek ment volna.

**A tesztelt osztály** (a `BorrowedBook` rekord: cím, telefonszám, határidő):

```csharp
public interface IMessageSender
{
    void Send(string phone, string text);
}
```

```csharp
public class ReminderService
{
    private readonly IMessageSender sender;

    public ReminderService(IMessageSender sender)
    {
        this.sender = sender;
    }

    // aki holnapig hozhatja vissza a könyvet, üzenetet kap; visszaadja, hány küldés nem sikerült
    public int SendReminders(List<BorrowedBook> books, DateOnly today)
    {
        int failed = 0;
        foreach (BorrowedBook book in books)
        {
            if (book.Due == today.AddDays(1))
            {
                try
                {
                    sender.Send(book.Phone, $"Holnap jár le: {book.Title}");
                }
                catch (InvalidOperationException)
                {
                    failed++;
                }
            }
        }
        return failed;
    }
}
```

> **Új elem: feljegyző helyettesítő (spy)**
>
> <!-- pdf-breakable -->
>
> A 7.1 feladat kockája **adatot adott** a programnak. Ez a helyettesítő fordítva dolgozik: **megjegyzi**, mit kapott tőle.
>
> ```csharp
> public class RecordingSender : IMessageSender
> {
>     public List<string> Sent { get; } = [];
>     public string BadPhone { get; set; }                // erre a számra nem sikerül a küldés
>
>     public void Send(string phone, string text)
>     {
>         if (phone == BadPhone)
>         {
>             throw new InvalidOperationException("Nem létező szám.");
>         }
>         Sent.Add($"{phone}: {text}");
>     }
> }
> ```
>
> - **A teszt a listát ellenőrzi:** `Assert.Equal(["111: Holnap jár le: Tüskevár"], sender.Sent);`
> - **A hibát is te irányítod.** A `BadPhone` számra a küldés nem sikerül. Ilyen helyzetet egy igazi szolgáltatóval nehéz lenne előidézni.
>
> Az ilyen feljegyző helyettesítő angol neve *spy* (kém). Vannak csomagok, amelyek a helyettesítőket maguktól elkészítik (*mocking library*, például a NSubstitute vagy a Moq). A kézzel írt változat hosszabb, de minden sorát érted; ebben a jegyzetben ez elég.

**Működés:**

1. Készíts `Reminders` és `Reminders.Tests` projektet. A `sender` és a `service` a tesztosztály mezője, a konstruktorban kötöd össze őket.
2. `SendReminders_DueTomorrow_SendsTitle`: egy könyv, holnapi határidővel. Egy üzenet megy, a könyv címével, és nincs sikertelen küldés.
3. `SendReminders_OtherDays_SendsNothing`: a mai és a két nap múlva lejáró könyv gazdája nem kap üzenetet.
4. `SendReminders_OneFails_OthersStillGetIt`: két könyv, az elsőnél a küldés nem sikerül. A második üzenet akkor is menjen el, és a metódus 1-et adjon vissza.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 3 sikeres |
| `book.Due == today.AddDays(1)` helyett `<=` | 1 piros: `Assert.Empty() Failure: Collection was not empty` |
| A `catch` kimarad | 1 piros: `Nem létező szám.` Egyetlen rossz telefonszám miatt a többiek sem kaptak volna értesítést |

**Továbbfejlesztési lehetőségek:**

- Akinek két könyve jár le holnap, egyetlen üzenetet kapjon, benne mindkét címmel. Melyik mostani teszt marad érvényes?

---

## 7.5 Lottósorsolás

**Cél:** a lottósorsolás eredményét nem lehet megjósolni. A **szabályait** viszont ismered: öt különböző szám, 1 és 90 között, növekvő sorrendben. Ezeket ellenőrzöd, sok húzáson.

**A tesztelt osztály:**

```csharp
public static class LotteryDraw
{
    public const int Count = 5;
    public const int Max = 90;

    // öt különböző szám 1 és 90 között, növekvő sorrendben
    public static List<int> Draw(Random random)
    {
        List<int> numbers = [];
        while (numbers.Count < Count)
        {
            int number = random.Next(1, Max + 1);
            if (!numbers.Contains(number))
            {
                numbers.Add(number);
            }
        }
        numbers.Sort();
        return numbers;
    }
}
```

> **Új elem: tulajdonság ellenőrzése sok futáson**
>
> <!-- pdf-breakable -->
>
> ```csharp
> [Fact]
> public void Draw_ManyTimes_FollowsRules()
> {
>     Random random = new(1);
>     for (int i = 0; i < Runs; i++)
>     {
>         List<int> numbers = LotteryDraw.Draw(random);
>
>         Assert.Equal(5, numbers.Count);
>         Assert.All(numbers, number => Assert.InRange(number, 1, 90));
>         Assert.Distinct(numbers);
>         Assert.Equal(numbers.Order(), numbers);
>     }
> }
> ```
>
> - **`Assert.All(lista, elem => …)`** minden elemre lefuttatja az ellenőrzést; **`Assert.InRange`** a határokat nézi, mindkettőt beleértve; **`Assert.Distinct`** akkor piros, ha egy elem kétszer szerepel.
> - **`new Random(1)`:** a kezdőérték (seed) miatt a húzások sorozata minden futásnál ugyanaz. A teszt így nem lesz bizonytalan (5.5): ha ma zöld, holnap is az.
> - **A húzott számokat magukat ne írd bele a tesztbe.** A .NET nem ígéri, hogy egy kezdőérték a jövőben is ugyanazt a sorozatot adja.
> - **Az ezer futás itt nem sok:** az egész a másodperc törtrésze alatt kész.

**Működés:**

1. Készíts `Lottery` és `Lottery.Tests` projektet, és írd meg a fenti tesztet.
2. `Draw_ManyTimes_SmallestAndLargestAppear`: gyűjtsd egy `HashSet<int>` halmazba az ezer húzás minden számát. Az 1 és a 90 is legyen benne.
3. `Draw_SameSeed_SameNumbers`: két azonos kezdőértékű `Random` ugyanazt az öt számot adja.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 3 sikeres |
| `random.Next(1, Max + 1)` helyett `random.Next(1, Max)` | 1 piros: `Not found: 90`. A szabályokat ellenőrző teszt zöld marad: a húzott számok mind szabályosak, csak a 90 nem jön ki soha |
| Az `if (!numbers.Contains(number))` kimarad | 1 piros: `Assert.Distinct() Failure: Duplicate item found` |
| Ugyanez, de a `Runs` értéke 1 | a szabályokat ellenőrző teszt **zöld**: az egyetlen húzásban véletlenül nem volt ismétlődés. A szélső értékeket kereső teszt viszont piros (`Not found: 1`): öt számból nem derül ki, hogy mind a 90 kijöhet-e |

**Továbbfejlesztési lehetőségek:**

- Írj keverést: `Shuffle(List<string> cards, Random random)`. Mi az a két tulajdonság, amelynek minden keverés után igaznak kell lennie?

---

## Összefoglalás

- **A véletlent, az időt és a külvilágot kívülről kapja a program.** Élesben az igazit, tesztben a helyettesítőt.
- **Egyetlen időpont:** legyen paraméter.
- **Többször kérdezett vagy múló idő:** `TimeProvider` a programban, próbaóra a tesztben.
- **Válaszoló helyettesítő (stub):** megmondod, mit adjon. **Feljegyző helyettesítő (spy):** megnézed, mit kapott.
- **Véletlen eredmény:** a szabályait ellenőrizd sok futáson, rögzített kezdőértékkel, és nézd meg a két szélső értéket is.

A fejezet mintája kicsiben:

```csharp
public class Greeter
{
    private readonly TimeProvider clock;

    public Greeter(TimeProvider clock)
    {
        this.clock = clock;
    }

    public string Greet(string name)
    {
        int hour = clock.GetLocalNow().Hour;
        if (hour < 10)
        {
            return $"Jó reggelt, {name}!";
        }
        if (hour < 18)
        {
            return $"Jó napot, {name}!";
        }
        return $"Jó estét, {name}!";
    }
}
```

A tesztje (a `FakeClock` ugyanaz, mint a 7.3 feladatban):

```csharp
public class GreeterTests
{
    [Theory]
    [InlineData(9, 59, "Jó reggelt, Anna!")]
    [InlineData(10, 0, "Jó napot, Anna!")]
    [InlineData(17, 59, "Jó napot, Anna!")]
    [InlineData(18, 0, "Jó estét, Anna!")]
    public void Greet_DependsOnTime(int hour, int minute, string expected)
    {
        Greeter greeter = new(new FakeClock(2027, 1, 14, hour, minute));

        Assert.Equal(expected, greeter.Greet("Anna"));
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Az alábbi öt teszt ma jó eséllyel mind zöld. Melyek azok, amelyek **mindig** zöldek lesznek? Melyik lesz egyszer csak piros, és mikor?

```csharp
public class Coupon
{
    public DateTime ValidUntil { get; }

    public Coupon(DateTime validUntil)
    {
        ValidUntil = validUntil;
    }

    public bool IsValid => DateTime.Today <= ValidUntil;
}
```

```csharp
public class CouponTests
{
    [Fact]
    public void A() => Assert.True(new Coupon(new DateTime(2027, 6, 30)).IsValid);

    [Fact]
    public void B() => Assert.True(new Coupon(DateTime.Today).IsValid);

    [Fact]
    public void C() => Assert.InRange(new Random().Next(1, 7), 1, 6);

    [Fact]
    public void D() => Assert.NotEqual(new Random().Next(1, 7), new Random().Next(1, 7));

    [Fact]
    public void E() => Assert.Equal(new Random(5).Next(1, 7), new Random(5).Next(1, 7));
}
```

## Kapott program: szerencsekerék

A `LuckyWheel.cs` a jegyzet `given-programs/ch07-lucky-wheel` mappájában van. A szabály a fájl elején áll. **Három hiba** van benne, de így, ahogy van, egyiket sem tudod teszttel kimutatni.

```csharp
// Szerencsekerék egy kávézóban
//   - 8 és 20 óra között lehet pörgetni (20:00-kor már nem), máskor InvalidOperationException jár;
//   - a kerék 1 és 10 közötti számot ad: 1 = ingyen kávé, 2-4 = 20% kupon, a többi = nem nyert;
//   - pénteken 18 órától jobb az esély: 1-2 = ingyen kávé, 3-7 = 20% kupon.
public class LuckyWheel
{
    public string Spin()
    {
        DateTime now = DateTime.Now;
        if (now.Hour < 8 || now.Hour > 20)
        {
            throw new InvalidOperationException("A kerék 8 és 20 óra között forog.");
        }

        int number = new Random().Next(1, 10);
        bool isFridayEvening = now.DayOfWeek == DayOfWeek.Friday && now.Hour > 18;

        if (number <= (isFridayEvening ? 2 : 1))
        {
            return "ingyen kávé";
        }
        if (number <= (isFridayEvening ? 7 : 4))
        {
            return "20% kupon";
        }
        return "nem nyert";
    }
}
```

**Előbb értsd meg:**

1. Mi az a két dolog, amit a `Spin` a külvilágtól kérdez?
2. Hányféle számot adhat a `new Random().Next(1, 10)`?
3. Mikor kellene kipróbálnod a programot, hogy a pénteki szabály határát lásd?

**Módosítsd:**

1. Készíts `Cafe` és `Cafe.Tests` projektet. Az órát `TimeProvider`, a kereket egy `IWheel` interfész adja (`int Turn()`). A véletlen kerék a `RandomWheel` osztályba kerül, a konstruktora egy `Random` objektumot kap. **A hibákat egyelőre hagyd benne.**
2. Írj helyettesítőt: `FixedWheel`, amely mindig ugyanazt a számot adja.
3. Írd meg a teszteket: nyitás és zárás határai; a hétköznapi esélyek; a pénteki esélyek pontosan 18 órakor; a `RandomWheel` ezer forgatásból minden számot kiad 1-től 10-ig (7.5).
4. Javítsd ki a három hibát.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az átalakított, még hibás program | mindhárom hibához van piros teszt |
| Csütörtök, 20:00 | a javított program `InvalidOperationException` kivételt dob |
| Péntek 18:00, a kerék 2-t ad | `ingyen kávé` |
| Péntek 17:59, a kerék 2-t ad | `20% kupon` |
| A javított program az összes teszteddel | mind zöld, reggel, este és pénteken is |

## Gyakorló feladatok

1. **Adomány, jövőből.** A 4.1 feladat `Donation` osztálya ne fogadjon el jövőbeli dátumot. Mi kell ehhez: paraméter vagy `TimeProvider`? Döntsd el, indokold, és írj hozzá három tesztet.
2. **Hány éves?** `Age(DateOnly birth, DateOnly today)`. Tesztek: a születésnap előtti nap, maga a nap és a következő; a február 29-én született ember március 1-jén egy nem szökőévben.
3. **Stopper.** `Stopwatch` nevű osztály helyett írj sajátot: `LapTimer`, `Start`, `Stop` és `Elapsed` taggal, `TimeProvider` alapján. Az eltelt időt a `GetUtcNow` két értékének különbségéből számold, mert a mi próbaóránk csak ezt állítja. Ellenőrizd, hogy a megállítás és az újraindítás közötti idő nem számít bele.
4. **A Zune hibája.** Írj metódust, amely az 1980. január 1. óta eltelt napok számából (1 az első nap) megmondja az évet. Teszteld a 366., a 367. és a 2008. december 31-nek megfelelő nappal.
5. **Számkitaláló.** A C#-jegyzet 2.5 feladatának játéka a gondolt számot kívülről kapja. Írj hozzá legalább négy tesztet.
6. **Keverés.** Írd meg a 7.5 feladat `Shuffle` metódusát, és teszteld a két tulajdonságot száz kezdőértékkel.
7. **Keresd meg!** Miben más a *stub*, a *spy*, a *fake* és a *mock*? Írj egy-egy mondatot mindegyikről.

> **Vizsgaszemmel.**
>
> - **A vizsgaremekben szinte biztosan van dátum:** foglalás, határidő, akció vége. Írd meg úgy, hogy a „ma” megadható legyen, és a bemutató napján sem ér meglepetés.
> - **A bemutató adataiban ne legyen lejárt dátum.** Egy rögzített teszt és egy rögzített mintaadat is „megromolhat”.
> - **Kérdezhetik, mit helyettesít a teszted, és miért.** A jó válasz: azt, ami lassú, véletlen vagy a külvilágból jön.

<!-- pdf-page-break -->

# 08 – Fájl és adatbázis a tesztben

| | |
|---|---|
| **Témakör** | értelmezés fájl nélkül; `StringReader`, `StringWriter`; oda-vissza teszt; ideiglenes mappa; mintafájl a tesztprojektben; SQLite a memóriában; egységteszt és integrációs teszt |
| **Előfeltétel** | 05. és 06. fejezet; C#-jegyzet: 09. fejezet (fájlkezelés), 10.2 (hibás sorok), 11.3 (rekord); a 8.4 feladathoz a 26. fejezet (SQLite) |
| **Törzsfeladatok** | 8.1, 8.2, 8.3 |
| **Becsült idő** | kb. 5 tanóra |

Az eddigi osztályok a memóriában dolgoztak. Az igazi programok viszont fájlból olvasnak és adatbázisba írnak, és éppen itt a legtöbb a meglepetés: üres sor a fájl végén, tizedesvessző pont helyett, elfelejtett feltétel egy SQL-utasításban.

A fejezet elve: **a fájlt és az adatbázist a lehető legkésőbb vond be.** Ami nélkülük is ellenőrizhető, azt nélkülük teszteld. Ami marad, ahhoz kevés, de igazi fájllal vagy adatbázissal dolgozó teszt kell.

---

## 8.1 Értelmezés fájl nélkül

**Cél:** a C#-jegyzet 9.3 feladatában egy CSV-fájl minden sora egy társasjáték. A beolvasás tesztelt részéhez egyetlen fájlra sem lesz szükség.

**A tesztelt osztályok:**

```csharp
public record BoardGame(string Title, int MinPlayers, int MaxPlayers, int Minutes, int Price, double Rating);
```

```csharp
using System.Globalization;

public static class BoardGameParser
{
    public const string Header = "Cim,MinFo,MaxFo,Perc,Ar_Ft,Ertekeles";

    public static List<BoardGame> ParseLines(IEnumerable<string> lines)
    {
        List<BoardGame> games = [];
        int lineNumber = 0;
        foreach (string line in lines)
        {
            lineNumber++;
            if (lineNumber == 1 || line.Trim() == "")          // fejléc, illetve üres sor
            {
                continue;
            }

            string[] parts = line.Split(',');
            if (parts.Length != 6)
            {
                throw new FormatException($"{lineNumber}. sor: hat mező kell, de {parts.Length} van.");
            }
            games.Add(new BoardGame(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]),
                int.Parse(parts[4]), double.Parse(parts[5], CultureInfo.InvariantCulture)));
        }
        return games;
    }
}
```

> **Új elem: a sorok jöhetnek bárhonnan**
>
> <!-- pdf-breakable -->
>
> A `ParseLines` nem fájlnevet kap, hanem **sorokat**. Az `IEnumerable<string>` annyit jelent: bármi, aminek a szövegein végig lehet menni. Ilyen a tömb, a lista és a fájl sorainak sorozata is:
>
> ```csharp
> List<BoardGame> games = BoardGameParser.ParseLines(File.ReadLines(path));                 // a főprogramban
> List<BoardGame> games = BoardGameParser.ParseLines([BoardGameParser.Header, "…"]);        // a tesztben
> ```
>
> Két előnye van. A teszt adatai ott állnak a tesztben, nem kell fájlt nyitogatni hozzájuk. És a hibás fájlokat is könnyű előállítani: elég egy rossz sort beírni.
>
> A `BoardGame` rekord, ezért az `Assert.Equal` az adatait hasonlítja össze (3.3). Egy teljes lista egyetlen sorban ellenőrizhető.

**Működés:**

1. Készíts `BoardGames` és `BoardGames.Tests` projektet.
2. `ParseLines_TwoGames_KeepsDataAndOrder`: a fejléc után a `Betűvihar,2,8,20,4990,6.5` és a `Piaci Nap,2,4,30,6490,7.0` sor. Az eredmény a két rekord, ebben a sorrendben.
3. `ParseLines_NoLines_IsEmpty`: üres bemenetből üres lista lesz, nem kivétel.
4. `ParseLines_EmptyLastLine_IsSkipped`: sok szerkesztő üres sort hagy a fájl végén.
5. `ParseLines_MissingField_TellsLineNumber`: a hibaüzenet a sor számával kezdődik.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 4 sikeres |
| Az üres sor vizsgálata kimarad | 1 piros: `3. sor: hat mező kell, de 1 van.` |
| A `double.Parse` hívásból kimarad a `CultureInfo.InvariantCulture` | magyar gépen 3 piros: `The input string '6.5' was not in a correct format.` Angol gépen mind zöld (6.2) |

**Továbbfejlesztési lehetőségek:**

- Hibás szám esetén (`"Betűvihar,két,8,…"`) a kivétel üzenetéből nem derül ki, melyik sorban van a baj. Írj rá tesztet, és oldd meg.

---

## 8.2 Oda és vissza

**Cél:** a program most már menti is a társasjátékokat. Az a jó mentés, amelyet a saját programod vissza tud olvasni. Ezt ellenőrzöd, továbbra is fájl nélkül.

**A tesztelt osztály** (a 8.1 feladat megoldása mellé):

```csharp
using System.Globalization;

public static class BoardGameStore
{
    public static void Save(TextWriter writer, List<BoardGame> games)
    {
        writer.WriteLine(BoardGameParser.Header);
        foreach (BoardGame game in games)
        {
            if (game.Title.Contains(','))
            {
                throw new ArgumentException($"A címben nem lehet vessző: {game.Title}", nameof(games));
            }
            string rating = game.Rating.ToString(CultureInfo.InvariantCulture);
            string players = $"{game.MinPlayers},{game.MaxPlayers}";
            writer.WriteLine($"{game.Title},{players},{game.Minutes},{game.Price},{rating}");
        }
    }

    public static List<BoardGame> Load(TextReader reader)
    {
        List<string> lines = [];
        while (reader.ReadLine() is string line)
        {
            lines.Add(line);
        }
        return BoardGameParser.ParseLines(lines);
    }
}
```

> **Új elem: `StringWriter`, `StringReader`, oda-vissza teszt**
>
> <!-- pdf-breakable -->
>
> A `StreamWriter` fájlba ír, a `StringWriter` egy szövegbe. Mindkettő `TextWriter`: a `Save` metódusnak mindegy, melyiket kapja. A `TextReader`, a `StreamReader` és a `StringReader` ugyanígy tartozik össze.
>
> ```csharp
> [Fact]
> public void SaveThenLoad_ReturnsSameGames()
> {
>     StringWriter writer = new();
>     BoardGameStore.Save(writer, Games);
>
>     List<BoardGame> loaded = BoardGameStore.Load(new StringReader(writer.ToString()));
>
>     Assert.Equal(Games, loaded);
> }
> ```
>
> - **Oda-vissza teszt (round trip):** elmented, visszaolvasod, és ugyanannak kell lennie. Egyetlen teszt a mentést és a beolvasást is vizsgálja.
> - **Önmagában nem elég.** Ha a mentés és a beolvasás *ugyanúgy* hibás, a teszt zöld marad. Kell mellé egy olyan is, amely a kiírt szöveget nézi meg.
> - **Sorvégek:** a Windows és a Linux más karakterrel zárja a sort. A szöveg vizsgálatánál ezért add meg az `ignoreLineEndingDifferences: true` paramétert:
>
> ```csharp
> Assert.Equal("fejléc\nsor\n", writer.ToString(), ignoreLineEndingDifferences: true);
> ```

**Működés:**

1. Folytasd a 8.1 feladat megoldását. A két játék kerüljön a tesztosztály `private static readonly` mezőjébe.
2. `Save_TwoGames_WritesHeaderAndLines`: a kiírt szöveg pontosan a fejléc és a két sor. Az értékelésben **pont** legyen.
3. `SaveThenLoad_ReturnsSameGames`: a fenti minta.
4. `Save_CommaInTitle_Throws`: a `Kő, papír, olló` nevű játék nem menthető, mert a sora szétesne. Jobb, ha a mentés szól, mint ha később a beolvasás.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 7 sikeres: 4 + 3 |
| A mentésből kimarad a `CultureInfo.InvariantCulture` | magyar gépen 2 piros: a kiírt sorban `6,5` áll, visszaolvasáskor pedig: `2. sor: hat mező kell, de 7 van.` |
| A `Save` metódusban felcseréled a percet és az árat | 2 piros: a kiírt szöveg és az oda-vissza teszt |
| A `ParseLines` metódusban is felcseréled őket | az oda-vissza teszt **zöld**: a két hiba kiegyenlíti egymást. A másik kettő piros, ők szólnak helyette |

**Továbbfejlesztési lehetőségek:**

- A vesszős cím ne legyen hiba: a CSV-ben az ilyen mezőt idézőjelbe szokás tenni. Mekkora munka ez a beolvasásnál? Előbb írd meg az oda-vissza tesztet.

---

## 8.3 Igazi fájl, saját mappában

**Cél:** maradt még, amit csak igazi fájllal lehet ellenőrizni: mi történik, ha nincs meg a fájl; jó-e az ékezetek kódolása; tényleg felülírja-e a régit, és mi lesz a régi adattal, ha a mentés nem sikerül. Ehhez öt teszt kell.

**A tesztelt osztály:**

```csharp
public class BoardGameFile
{
    private readonly string path;

    public BoardGameFile(string path)
    {
        this.path = path;
    }

    public List<BoardGame> Load()
    {
        if (!File.Exists(path))
        {
            return [];
        }
        using StreamReader reader = new(path);
        return BoardGameStore.Load(reader);
    }

    public void Save(List<BoardGame> games)
    {
        using StreamWriter writer = new(path);
        BoardGameStore.Save(writer, games);
    }
}
```

> **Új elem: ideiglenes mappa, `[Trait]`, integrációs teszt**
>
> <!-- pdf-breakable -->
>
> ```csharp
> [Trait("Category", "Integration")]
> public class BoardGameFileTests : IDisposable
> {
>     private readonly DirectoryInfo folder;
>     private readonly BoardGameFile file;
>
>     public BoardGameFileTests()
>     {
>         folder = Directory.CreateTempSubdirectory("boardgames-");
>         file = new BoardGameFile(Path.Combine(folder.FullName, "games.csv"));
>     }
>
>     public void Dispose()
>     {
>         folder.Delete(recursive: true);
>     }
>
>     // … a tesztek
> }
> ```
>
> - **`Directory.CreateTempSubdirectory`** egyedi nevű, üres mappát készít a gép ideiglenes mappájában. Az 5.3 feladat fájlneveit ez váltja ki: egy mappában akárhány fájl lehet, és egyszerre törölhető.
> - **Egységteszt (unit test):** egy osztályt vizsgál, a memóriában. **Integrációs teszt (integration test):** azt nézi, jól működik-e együtt több rész, vagy a program és a külvilág: fájl, adatbázis, hálózat.
> - **`[Trait("Category", "Integration")]`** címkét tesz a tesztre. A *Test Explorer* a *Traits* szerint is tud csoportosítani, parancssorból pedig így futtathatod a két fajtát külön:
>
> ```text
> dotnet test --filter "Category!=Integration"
> dotnet test --filter "Category=Integration"
> ```
>
> Integrációs tesztből kevés kell: annyi, amennyi az illesztéseket megnézi. A részletek (üres sor, hibás mező) a gyors egységtesztek dolga.

> **Jó tudni: mintafájl a tesztprojektben**
>
> <!-- pdf-breakable -->
>
> Néha egy igazi adatfájlt is ki akarsz próbálni. Tedd a tesztprojekt `data` mappájába, és a *Properties* ablakban állítsd a *Copy to Output Directory* értékét *Copy if newer* értékre. A fordítás így a lefordított tesztek mellé másolja, ahonnan minden gépen megtalálod:
>
> ```csharp
> string path = Path.Combine(AppContext.BaseDirectory, "data", "games.csv");
> ```
>
> Saját meghajtódra mutató útvonal (`D:\iskola\…`) tesztbe ne kerüljön: más gépen biztosan piros lesz.

**Működés:**

1. Folytasd a 8.2 feladat megoldását.
2. `Load_NoFile_IsEmpty`: ha még nincs fájl, a lista üres.
3. `SaveThenLoad_Accents_AreKept`: az `Őszi szőlőhegy` nevű játék ékezetei megmaradnak.
4. `Save_ShorterList_OverwritesOldFile`: két játék mentése után egyet mentesz; visszaolvasva egy van.
5. `Load_SampleFile_HasThreeGames`: tegyél a tesztprojekt `data` mappájába egy háromjátékos `games.csv` fájlt, és olvasd be.
6. `Save_BadTitle_KeepsOldFile`: ments el két játékot, majd próbáld felülírni egy olyan listával, amelyben a `Kő, papír, olló` is benne van. A kivétel után olvasd vissza a fájlt: a két régi játéknak meg kell maradnia. (Ugyanaz a kérdés, mint a 4.3 feladatban: ami nem sikerült, ne hagyjon nyomot.)
7. A teszt piros: a `new StreamWriter(path)` a megnyitáskor azonnal kiüríti a fájlt, a hiba csak utána derül ki. Írd át a mentést úgy, hogy előbb a memóriában készüljön el az egész szöveg:

```csharp
public void Save(List<BoardGame> games)
{
    StringWriter writer = new();
    BoardGameStore.Save(writer, games);              // ha hiba van, itt derül ki, a fájl még érintetlen
    File.WriteAllText(path, writer.ToString());
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt az 5. lépés után | 11 sikeres; a `Category!=Integration` szűrővel 7, a `Category=Integration` szűrővel 4 |
| Az eredeti programban a mentésnél `new(path, append: true)` | 1 piros, a felülírós: a fájl közepén ott a második fejléc |
| Az eredeti `Save` metódusban elhagyod a `using` szót | 2 piros. Windowson `IOException`: a fájl nyitva maradt, ezért nem lehet beolvasni. Linuxon üres lista jön vissza, mert a fájlba még semmi sem íródott ki |
| Megírod a 6. lépés tesztjét | piros: `Expected: 2`, `Actual:   0` |
| Átírod a mentést | 12 sikeres |
| A beolvasásnál `Encoding.Latin1` a második paraméter | 1 piros: az ékezetek helyén más jelek állnak |

**Továbbfejlesztési lehetőségek:**

- A `File.WriteAllText` közben elmegy az áram, és a fájl fele hiányzik. Írd át a mentést: előbb egy `games.csv.tmp` fájlba ír, és csak a végén nevezi át. Melyik teszted mutatja meg, hogy a szokásos eset továbbra is jó?

---

## 8.4 Adatbázis a memóriában

**Cél:** a C#-jegyzet 26.6 feladatának kölcsönzőjében az SQL-utasításokat csak igazi adatbázis tudja ellenőrizni. Az SQLite szerencsére a memóriában is elfut, így minden teszt kap egy sajátot, a másodperc törtrésze alatt.

**A tesztelt osztály** (a feladat egyszerűsített változata; a projekthez a `Microsoft.Data.Sqlite` csomag kell):

```csharp
using Microsoft.Data.Sqlite;

public class RentalDb
{
    private readonly string connectionString;

    public RentalDb(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void CreateTables()
    {
        Execute("CREATE TABLE items (code TEXT PRIMARY KEY, type TEXT NOT NULL)");
        Execute(@"CREATE TABLE rentals (id INTEGER PRIMARY KEY, item_code TEXT NOT NULL,
                                        start_time TEXT NOT NULL, end_time TEXT)");
    }

    public void AddItem(string code, string type)
    {
        Execute("INSERT INTO items (code, type) VALUES ($code, $type)", ("$code", code), ("$type", type));
    }

    public void StartRental(string code, TimeOnly start)
    {
        if (!GetFreeItems().Contains(code))
        {
            throw new InvalidOperationException($"A(z) {code} nem adható ki.");
        }
        Execute("INSERT INTO rentals (item_code, start_time) VALUES ($code, $start)",
            ("$code", code), ("$start", start.ToString("HH:mm")));
    }

    public void EndRental(string code, TimeOnly end)
    {
        Execute("UPDATE rentals SET end_time = $end WHERE item_code = $code AND end_time IS NULL",
            ("$code", code), ("$end", end.ToString("HH:mm")));
    }

    public string GetItemType(string code)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT type FROM items WHERE code = $code";
        command.Parameters.AddWithValue("$code", code);
        return (string)command.ExecuteScalar();
    }

    public List<string> GetFreeItems()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT code FROM items
            WHERE code NOT IN (SELECT item_code FROM rentals WHERE end_time IS NULL)
            ORDER BY code";
        using SqliteDataReader reader = command.ExecuteReader();
        List<string> codes = [];
        while (reader.Read())
        {
            codes.Add(reader.GetString(0));
        }
        return codes;
    }

    private SqliteConnection Open()
    {
        SqliteConnection connection = new(connectionString);
        connection.Open();
        return connection;
    }

    private void Execute(string sql, params (string Name, string Value)[] parameters)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        foreach ((string name, string value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }
        command.ExecuteNonQuery();
    }
}
```

> **Új elem: SQLite a memóriában**
>
> <!-- pdf-breakable -->
>
> ```csharp
> private readonly SqliteConnection keepAlive;
> private readonly RentalDb db;
>
> public RentalDbTests()
> {
>     string connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";
>     keepAlive = new SqliteConnection(connectionString);
>     keepAlive.Open();                                  // amíg ez nyitva van, az adatbázis is megvan
>
>     db = new RentalDb(connectionString);
>     db.CreateTables();
>     db.AddItem("K1", "kajak");
>     db.AddItem("S1", "SUP");
> }
>
> public void Dispose()
> {
>     keepAlive.Dispose();
> }
> ```
>
> - **`Mode=Memory`:** az adatbázis nem fájl, csak a memóriában él. Eltűnik, amikor az utolsó kapcsolata bezárul.
> - **Itt van a csapda.** A `RentalDb` minden metódusa új kapcsolatot nyit, a végén pedig bezárja. A `CreateTables` után ezért már nem is volna adatbázis. A `keepAlive` kapcsolat dolga annyi, hogy végig nyitva legyen.
> - **`Cache=Shared`:** az azonos nevű memóriabeli adatbázist több kapcsolat is látja.
> - **A metódusok vége:** az `Execute` a paramétereket név–érték párokban kapja, és mindegyiket az `AddWithValue` adja át (C#-jegyzet 26.1).
> - **A név `Guid`:** minden teszt saját adatbázist kap, nem zavarják egymást (5.5).
>
> Ez integrációs teszt, mert az adatbázis-kezelő is részt vesz benne. Mégis gyors, ezért nyugodtan írj belőle többet.
>
> Bővebben: [memóriabeli adatbázisok](https://learn.microsoft.com/dotnet/standard/data/sqlite/in-memory-databases)

**Működés:**

1. Készíts `Rental.Core` osztálykönyvtárat és `Rental.Tests` projektet.
2. `GetFreeItems_NoRentals_AllAreFree`, `StartRental_ItemIsNotFree`, `EndRental_ItemIsFreeAgain`: a szabad eszközök listája kölcsönzés előtt, közben és után.
3. `StartRental_AlreadyOut_Throws`: ami kint van, nem adható ki újra.
4. `AddItem_ApostropheInText_IsStored`: a típus `Molokai '26 deszka`, aposztróffal. A `GetItemType` metódussal olvasd is vissza: abból, hogy az eszköz bekerült, még nem derül ki, hogy a típusa is jó.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 5 sikeres |
| A lekérdezésben `end_time IS NULL` helyett `end_time = NULL` | 2 piros: a kiadott kajak is szabadnak látszik |
| Az `AddItem` paraméterek helyett összefűzi az SQL szövegét | 1 piros, az aposztrófos: `near "26": syntax error`. Ugyanez a rés az, amin az SQL injection bejut |
| Az `AddItem` minden eszköznek a `"valami"` típust menti | 1 piros, szintén az aposztrófos. Visszaolvasás nélkül ez a hiba nem derülne ki |
| A `keepAlive.Open();` kimarad | mind az 5 piros: `no such table: items` |
| Az `EndRental` utasításából kimarad az `item_code = $code AND` feltétel | **mind zöld!** Pedig így minden kint lévő eszköz egyszerre jön vissza |

Az utolsó sor a legfontosabb. Írj egy hatodik tesztet, amely ezt is elkapja: két eszköz van kint, az egyiket visszahozzák. Mi legyen a szabad eszközök listájában?

**Továbbfejlesztési lehetőségek:**

- Ha olyan eszközt hoznak vissza, amely nincs is kint, most semmi sem történik. Dönts, mi lenne a jó viselkedés, és írd meg a tesztjével együtt.

---

## 8.5 Külön jó, együtt rossz

**Cél:** két osztály, mindkettőnek zöldek a tesztjei. Összekapcsolva mégis azt állítják, hogy egy hatkilométeres túra két hónapig tart.

**A két osztály, és ami összeköti őket:**

```csharp
public static class TrackFile
{
    // soronként egy szakasz: név;hossz
    public static int TotalLength(IEnumerable<string> lines)
    {
        return lines.Sum(line => int.Parse(line.Split(';')[1]));
    }
}
```

```csharp
public static class HikePlanner
{
    // óránként 4 kilométerrel számolva, egész percre kerekítve
    public static int MinutesFor(double distance)
    {
        return (int)Math.Round(distance / 4 * 60);
    }
}
```

```csharp
public static class HikeReport
{
    // a túra adatfájljából kiszámolja, hány percig tart az út
    public static int MinutesFromLines(IEnumerable<string> lines)
    {
        return HikePlanner.MinutesFor(TrackFile.TotalLength(lines));
    }
}
```

**A meglévő, zöld egységtesztek:**

```csharp
[Fact]
public void TotalLength_ThreeParts_IsSum()
{
    Assert.Equal(6000, TrackFile.TotalLength(["Kilátó;1500", "Forrás;2500", "Turistaház;2000"]));
}

[Theory]
[InlineData(4, 60)]
[InlineData(6, 90)]
[InlineData(0.5, 8)]
public void MinutesFor_Distance_ReturnsTime(double distance, int expected)
{
    Assert.Equal(expected, HikePlanner.MinutesFor(distance));
}
```

**Működés:**

1. Készíts `Hiking` és `Hiking.Tests` projektet a fenti osztályokkal és tesztekkel. Négy zöld.
2. Írj egy integrációs tesztet `HikeReportTests` néven, `[Trait]` címkével: a három szakasz (1500, 2500 és 2000) hat kilométer, tehát 90 perc.
3. Futtasd, és magyarázd meg az eredményt. Melyik osztály a hibás?
4. Javítsd ki. Közben nevezd át a metódusokat és a paramétereket úgy, hogy a mértékegység is benne legyen a nevükben: `TotalMeters`, `kilometers`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A négy egységteszt | zöld |
| Az integrációs teszt a kapott programmal | piros: `Expected: 90`, `Actual: 90000` |
| A javítás után | 5 sikeres |

Egyik osztály sem hibás önmagában: az egyik méterben, a másik kilométerben gondolkodik, és ezt egyik sem mondta ki. **Az egységtesztek a részeket nézik, az illesztést nem.**

**Továbbfejlesztési lehetőségek:**

- Nézd át a saját programjaidat: melyik szám mértékegysége nem derül ki a nevéből? (Perc vagy óra? Forint vagy ezer forint?)

> **Háttér: egy űrszonda és két mértékegység**
>
> A NASA 1999. szeptember 23-án elveszítette a Mars Climate Orbiter nevű űrszondát, amikor az éppen a Mars körüli pályára állt volna. A vizsgálóbizottság jelentése szerint a hiba egy földi programban volt: az egyik szoftver angolszász mértékegységben, fonterő-másodpercben adta meg a hajtóművek kis korrekcióinak hatását, a pályaszámító szoftver viszont newton-másodpercben várta. A kettő között 4,45-szörös a különbség. A bizottság a közreműködő okok közé sorolta azt is, hogy a navigációs szoftvert nem ellenőrizték végig, egyben, az elejétől a végéig. A részek működtek, csak együtt nem próbálta ki őket senki.

---

## Összefoglalás

- **Az értelmező sorokat kap, nem fájlnevet.** A teszt adatai a tesztben vannak.
- **`TextReader`, `TextWriter` paraméter:** élesben fájl, tesztben `StringReader` és `StringWriter`.
- **Oda-vissza teszt:** mentés, visszaolvasás, összehasonlítás. Mellé kell egy, amely a kiírt szöveget nézi.
- **Igazi fájl:** saját ideiglenes mappában, a `Dispose` törli. A mentés előbb a memóriában készüljön el, hogy a hiba ne vigye el a régi adatot.
- **Igazi adatbázis:** SQLite a memóriában, egy végig nyitva tartott kapcsolattal.
- **Sok gyors egységteszt, kevés integrációs teszt.** Az utóbbiakat `[Trait]` jelöli.

A fejezet mintája kicsiben:

```csharp
public static class HighScores
{
    // soronként: név;pont; az eredmény pont szerint csökkenő
    public static List<string> TopNames(TextReader reader, int count)
    {
        List<(string Name, int Points)> scores = [];
        while (reader.ReadLine() is string line)
        {
            if (line.Trim() != "")
            {
                string[] parts = line.Split(';');
                scores.Add((parts[0], int.Parse(parts[1])));
            }
        }
        return scores.OrderByDescending(score => score.Points).Take(count).Select(score => score.Name).ToList();
    }
}
```

```csharp
public class HighScoresTests
{
    [Fact]
    public void TopNames_ThreeScores_ReturnsBestTwo()
    {
        StringReader reader = new("Anna;120\nBence;310\nCsilla;250\n");

        Assert.Equal(["Bence", "Csilla"], HighScores.TopNames(reader, 2));
    }

    [Fact]
    public void TopNames_EmptyFile_IsEmpty()
    {
        Assert.Empty(HighScores.TopNames(new StringReader(""), 3));
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Teendőlista: melyik teszt zöld, melyik piros? A pirosaknál a program hibás, vagy a teszt? (Figyelj: a `TodoItem` osztály, nem rekord.)

```csharp
public class TodoItem
{
    public string Text { get; }
    public bool Done { get; }

    public TodoItem(string text, bool done)
    {
        Text = text;
        Done = done;
    }
}
```

```csharp
public static class TodoFile
{
    public static string Save(List<TodoItem> items)
    {
        return string.Join('\n', items.Select(item => $"{item.Text};{item.Done}"));
    }

    public static List<TodoItem> Load(TextReader reader)
    {
        List<TodoItem> items = [];
        while (reader.ReadLine() is string line)
        {
            string[] parts = line.Split(';');
            items.Add(new TodoItem(parts[0], bool.Parse(parts[1])));
        }
        return items;
    }
}
```

```csharp
public class TodoFileTests
{
    private static List<TodoItem> SaveThenLoad(List<TodoItem> items)
    {
        return TodoFile.Load(new StringReader(TodoFile.Save(items)));
    }

    [Fact]
    public void A() => Assert.Equal("tej;False\nkenyér;True", TodoFile.Save([new("tej", false), new("kenyér", true)]));

    [Fact]
    public void B()
    {
        List<TodoItem> items = [new("tej", false)];

        Assert.Equal(items, SaveThenLoad(items));
    }

    [Fact]
    public void C()
    {
        TodoItem item = Assert.Single(SaveThenLoad([new("tej", true)]));

        Assert.Equal("tej", item.Text);
        Assert.True(item.Done);
    }

    [Fact]
    public void D() => Assert.Single(SaveThenLoad([new("kenyér; vaj", false)]));

    [Fact]
    public void E() => Assert.Empty(SaveThenLoad([]));

    [Fact]
    public void F() => Assert.Single(TodoFile.Load(new StringReader("tej;False\n\n")));
}
```

## Kapott program: meteorológiai állomás

A `WeatherStation.cs` és a hozzá való `weather.csv` a jegyzet `given-programs/ch08-weather-station` mappájában van. A szabály a fájl elején áll. **Három hiba** van benne, és a konstruktora egy beégetett nevű fájlt olvas.

```csharp
// Meteorológiai állomás: a weather.csv fájl napi középhőmérsékleteiből készít jelentést.
//   - a fájl első sora fejléc; utána soronként: dátum;hőmérséklet (tizedesponttal), például 2027-01-14;-3.5
//   - az üres sorokat ki kell hagyni;
//   - WarmestDay: a legmelegebb nap dátuma (ha több is van, az első);
//   - FrostDayCount: a 0 fok alatti napok száma; Average: az átlag.
public class WeatherStation
{
    public string WarmestDay { get; private set; } = "";
    public int FrostDayCount { get; private set; }
    public double Average { get; private set; }

    public WeatherStation()
    {
        string[] lines = File.ReadAllLines("weather.csv");
        double sum = 0;
        double max = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            double temperature = double.Parse(parts[1]);
            sum += temperature;
            if (temperature > max)
            {
                max = temperature;
                WarmestDay = parts[0];
            }
            if (temperature < 0)
            {
                FrostDayCount++;
            }
        }
        Average = sum / (lines.Length - 1);
    }
}
```

**Előbb értsd meg:**

1. Mitől függ, hogy a program megtalálja-e a fájlt?
2. Mi lesz a `WarmestDay` egy olyan héten, amikor végig fagyott?
3. Magyar vagy angol gépen jó a hőmérséklet beolvasása?

**Módosítsd:**

1. Készíts `Weather` és `Weather.Tests` projektet. Az osztály konstruktora a sorokat kapja (`IEnumerable<string> lines`), a fájl beolvasása a főprogramba kerül. **A hibákat egyelőre hagyd benne.**
2. Írj legalább négy tesztet: vegyes napok; végig fagyos hét; üres sor a fájl végén; csak fejléc. A legutolsóra döntsd el, mi legyen az eredmény. (Tipp: a tizedesjel csak az elsőben szerepeljen, a többi tesztbe írj egész fokokat. Különben magyar gépen mind ugyanazzal a kivétellel bukik, és a másik két hiba rejtve marad.)
3. Javítsd ki a hibákat.
4. A végén futtasd a programot a kapott `weather.csv` fájllal.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az átalakított, még hibás program magyar gépen | mindhárom hibához van piros teszt, és csak fejlécnél az átlag `NaN` |
| −2, −3 és −1 fokos napok | a javított programban a −1 fokos nap a legmelegebb |
| A kapott fájl | a legmelegebb nap `2027-01-11`; 3 fagyos nap; az átlag −1 |

## Gyakorló feladatok

1. **Hívásnapló.** Szedd szét a C#-jegyzet 9.8 feladatának programját: értelmező, számoló és kiíró rész. Az értelmezőhöz írj legalább öt tesztet.
2. **Bevásárlólista mentése.** A 3. fejezet kapott programjának (javított) `ShoppingList` osztályához írj `Save(TextWriter)` és `Load(TextReader)` metódust, oda-vissza teszttel. Mi történjen a sortörést tartalmazó tétellel?
3. **Jelentés szövege.** Írj `WriteReport(TextWriter writer, List<BoardGame> games)` metódust, amely táblázatot ír ki, a főprogramban pedig a `Console.Out` legyen a `writer`. Hogyan teszteled?
4. **Pizzéria.** A C#-jegyzet 26.2 feladatának `PizzeriaDb` osztályához írj memóriabeli adatbázissal három tesztet.
5. **Régi fájl.** Írj integrációs tesztet egy Windows-1250 kódolású fájl beolvasására (C#-jegyzet 9.6). A fájlt a teszt maga készítse el.
6. **Mértékegység a névben.** Keress három metódust a jegyzet eddigi feladataiban, amelynek a paraméterénél nem egyértelmű a mértékegység, és adj nekik jobb nevet.
7. **Keresd meg!** Mi az a tesztpiramis (*test pyramid*)? Rajzold le, és írd mellé, melyik szintből hány teszted van a 8.3 feladatban.

> **Vizsgaszemmel.**
>
> - **A vizsgarészek adatfájlból indulnak.** Az értelmező a legjobban tesztelhető részük: külön metódusban könnyebb is megírni.
> - **Az üres utolsó sor és a tizedesjel** két gyakori beolvasási meglepetés. Ha mindkettőre gondoltál, sok időt megtakarítasz.
> - **A vizsgaremek adatbázisához is írhatsz tesztet,** de sose az éles adatbázison futtasd: minden teszt kapjon sajátot.

<!-- pdf-page-break -->

# 09 – Előbb a teszt: tesztvezérelt fejlesztés

| | |
|---|---|
| **Témakör** | piros, zöld, rendrakás; tesztlista; kis lépések; a követelmény kérdései; refaktorálás tesztek védelmében; rögzítő teszt |
| **Előfeltétel** | 01–04. fejezet, a kapott programhoz az 5.1 feladat; C#-jegyzet: 4.5 (jelszó), 5.1 (refaktorálás), 10. fejezet (kivételkezelés) |
| **Törzsfeladatok** | 9.1, 9.3, 9.4 |
| **Becsült idő** | kb. 5 tanóra |

Eddig kész programhoz írtál tesztet. Most megfordul a sorrend: **előbb a teszt, aztán a program.** Ez a tesztvezérelt fejlesztés (*test-driven development*, TDD).

Elsőre furcsa, hiszen mit teszteljen, ha még nincs program? Pontosan azt, amit a programtól **vársz**. Amikor leírod, hogy 75 percből „1 óra 15 perc” legyen, már el is döntötted, mi a metódus neve, mit kap, és mit ad vissza. A program írásakor pedig végig tudod, mikor vagy kész.

Nem kell mindent így írni. Számításnál, szabályoknál, szövegek átalakításánál nagyon jól működik; egy ablak elrendezéséhez nem való.

---

## 9.1 Piros, zöld, rendrakás

**Cél:** egy filmes program percben tárolja a hosszakat, de így írja ki: `1 óra 15 perc`. A metódust tesztről tesztre haladva írod meg. A lépéseket most pontosan kövesd, akkor is, ha előre látod a végét.

> **Új elem: a TDD köre és a tesztlista**
>
> <!-- pdf-breakable -->
>
> 1. **Piros:** írj **egy** új tesztet, és futtasd. Pirosnak kell lennie. Ha nem az, akkor vagy a teszt rossz, vagy ezt a program már tudja.
> 2. **Zöld:** írd meg a **legkevesebb** kódot, amelytől zöld lesz. Lehet csúnya is.
> 3. **Rendrakás** (*refactor*): a tesztek zöldek, most tedd szebbé a kódot. Futtasd újra: zöldnek kell maradnia.
>
> Utána jön a következő teszt. Egy kör néhány perc.
>
> A második eszköz a **tesztlista**: mielőtt elkezded, írd fel, milyen eseteket kell majd tudnia a programnak. Nem kell teljes legyen: ha menet közben eszedbe jut még egy, írd a végére. A lista a tesztosztály tetején megjegyzésben is jó helyen van.
>
> A sorrend is számít: a legegyszerűbbel kezdj, és mindig olyannal folytasd, amelyhez csak egy kicsit kell változtatni.

A tesztlista:

```text
45  -> 45 perc
5   -> 5 perc
60  -> 1 óra          120 -> 2 óra
75  -> 1 óra 15 perc
0   -> 0 perc
-1  -> kivétel
```

**Működés:**

**1. kör.** Készíts `Durations` és `Durations.Tests` projektet. Az első teszt:

```csharp
public class DurationTextTests
{
    [Theory]
    [InlineData(45, "45 perc")]
    public void Format_Minutes_ReturnsText(int minutes, string expected)
    {
        Assert.Equal(expected, DurationText.Format(minutes));
    }
}
```

Le sem fordul, mert nincs `DurationText` osztály. Ez is pirosnak számít. A Visual Studio segít: állj a piros aláhúzásra, **Ctrl + .**, és válaszd az osztály, majd a metódus létrehozását (*Generate…*). A létrehozott metódus `NotImplementedException` kivételt dob. Az osztályt tedd át a `Durations` projektbe, és legyen `public static`. Futtasd: piros. A legkevesebb, ami kell:

```csharp
return "45 perc";
```

Zöld. Ez nem vicc: a teszt ennyit kért. A következő teszt fogja kikényszeríteni, hogy számoljon is.

**2. kör.** Új sor: `[InlineData(5, "5 perc")]`. Piros (`Actual: "45 perc"`). A javítás:

```csharp
return $"{minutes} perc";
```

**3. kör.** Új sorok: a 60 és a 120. Piros (`Expected: "1 óra"`, `Actual: "60 perc"`). A javítás:

```csharp
public static string Format(int minutes)
{
    if (minutes % 60 == 0)
    {
        return $"{minutes / 60} óra";
    }
    return $"{minutes} perc";
}
```

**4. kör.** Új sor: a 75. Piros. A javítás egy újabb `if`:

```csharp
public static string Format(int minutes)
{
    if (minutes % 60 == 0)
    {
        return $"{minutes / 60} óra";
    }
    if (minutes > 60)
    {
        return $"{minutes / 60} óra {minutes % 60} perc";
    }
    return $"{minutes} perc";
}
```

**5. kör.** Új sor: a 0. Azt várnád, hogy ez már megy, de piros: `Expected: "0 perc"`, `Actual: "0 óra"`. A hiba a 3. körben került bele, mert a 0 is osztható 60-nal. Írhatnál rá egy negyedik `if`-et, de a kódban már így is kétszer szerepel ugyanaz az osztás és ugyanaz a maradék. A javítás és a **rendrakás** most együtt:

```csharp
public static string Format(int minutes)
{
    int hours = minutes / 60;
    int rest = minutes % 60;

    if (hours == 0)
    {
        return $"{rest} perc";
    }
    if (rest == 0)
    {
        return $"{hours} óra";
    }
    return $"{hours} óra {rest} perc";
}
```

Ezt az átírást nyugodtan megtehetted: öt korábbi eset figyelt arra, hogy ne romoljon el semmi.

**6. kör.** Új `[Fact]`: −1-re `ArgumentOutOfRangeException`. Piros, mert nem dobott semmit. A javítás a metódus első sora: `ArgumentOutOfRangeException.ThrowIfNegative(minutes);`

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Minden kör elején futtatsz, mielőtt a programhoz nyúlnál | pontosan az új esetek pirosak, a régiek zöldek |
| Minden kör végén futtatsz | minden zöld; az utolsó kör után 7 sikeres |

**Továbbfejlesztési lehetőségek:**

- Legalább egy nap hosszúságnál: `1 nap 2 óra`. Kezdd a tesztlistával: mi legyen pontosan 24 óránál, és kell-e ilyenkor a perc?

> **Háttér: honnan jött ez az ötlet?**
>
> A TDD Kent Beck nevéhez kötődik, aki az 1990-es években az xUnit őse, az SUnit megírása után kezdett így dolgozni. Ő azt mondja, csak újra felfedezte: gyerekkorában egy programozási könyvben azt olvasta, hogy az ember először gépelje be kézzel a várt kimeneti szalagot, és addig írja a programot, amíg a gép ugyanazt nem adja. Tényleg régi módszer: a NASA Mercury-programjában már az 1960-as évek elején fél napos lépésekben dolgoztak, és minden lépés előtt megírták a teszteket.

---

## 9.2 Római számok

**Cél:** a C#-jegyzet 4.2 feladatában egy tömbbe írtad be a római számokat 23-ig. Most 1 és 3999 között bármelyiket elő kell állítani. Senki sem mondja meg az algoritmust: a tesztek vezetnek el hozzá.

**Működés:**

1. Készíts `Romans` és `Romans.Tests` projektet, benne `RomanNumeral.From(int number)` metódussal.
2. Haladj ezen a listán, soronként egy körrel:

```text
1 -> I        2 -> II, 3 -> III      5 -> V       6 -> VI
4 -> IV       10 -> X                9 -> IX      14 -> XIV
40 -> XL      1994 -> MCMXCIV        2026 -> MMXXVI            3999 -> MMMCMXCIX
0 és 4000 -> ArgumentOutOfRangeException
```

3. A 6 után valahogy így áll a kód:

```csharp
public static string From(int number)
{
    string result = "";
    if (number >= 5)
    {
        result += "V";
        number -= 5;
    }
    while (number >= 1)
    {
        result += "I";
        number -= 1;
    }
    return result;
}
```

4. A 4-hez, a 10-hez és a 9-hez is ugyanilyen részlet kell, csak más számmal és más betűvel. **Amikor a harmadik egyforma részletet írnád, állj meg:** a tesztek zöldek, ideje rendet rakni. Mi az, ami a részletekben közös, és mi az, ami változik? Ami változik, abból táblázat (két tömb) lesz, ami közös, abból egyetlen ciklus.
5. Ha megvan a ciklus, a maradék esetekhez már csak a táblázatot kell bővíteni.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszt futtatása | 15 sikeres |
| A 3. pont programja a teljes listával | 5 zöld, 10 piros; a 4-re `IIII`, a 9-re `VIIII` jön ki |
| A kész programban a belső `while` helyett `if` | 4 piros: a 2, a 3, a 2026 és a 3999, ahol egy jel ismétlődik |
| Kihagyod a táblázatból a 900-at | 2 piros: `MDCDXCIV` az 1994 helyett |

**Továbbfejlesztési lehetőségek:**

- Az ellenkező irány: `RomanNumeral.Parse("XIV")`. Új tesztlistával kezdd; a végén jöhet a 8.2 feladat oda-vissza tesztje az 1–3999 közötti összes számra.

---

## 9.3 Jelszószabály: a lista a tiéd

**Cél:** most csak a szabályt kapod meg. A tesztlistát te állítod össze, és közben kiderül, hogy a szabály több kérdést is nyitva hagy.

A megrendelő ezt írta:

> A jelszó legalább 8 karakteres legyen, és legyen benne betű, számjegy és írásjel is. Szóköz ne legyen benne. Ha valami nem jó, az összes hibát írjuk ki egyszerre, ne egyenként.

> **Új elem: a teszt kérdez**
>
> <!-- pdf-breakable -->
>
> Amikor konkrét példát kell írnod, a homályos szabály azonnal kiderül. Például:
>
> - Az `é` betűnek számít? Csak ékezetes betűkkel is jó a jelszó?
> - A szóköz írásjel? Az `abc def12` jelszóval egy baj van, vagy kettő?
> - A `+` és a `$` írásjel? (A `char.IsPunctuation` szerint nem az.)
> - Mit kapunk vissza a jó jelszóra?
> - Milyen sorrendben jönnek a hibák?
>
> Ezeket a megrendelőtől kell megkérdezni. Ha most nem tudod, **dönts, és a döntésedet írd le tesztként.** A teszt így dokumentáció is: aki később olvassa, látja, hogy ez nem véletlenül van így.

A megrendelő válaszai: az ékezetes betű is betű; a szóköz nem írásjel; minden más, ami nem betű és nem számjegy, írásjelnek számít, a `+` is; a jó jelszóra üres listát kapjunk; a sorrend legyen ugyanaz, mint a szövegben.

**Működés:**

1. Készíts `Passwords` és `Passwords.Tests` projektet. A metódus: `List<string> PasswordRules.Check(string password)`.
2. Írj tesztlistát, legalább nyolc esettel. Csak utána nézd meg az alábbi táblázatot.
3. Dolgozz körökben. A hibák szövege: `legalább 8 karakter kell`, `nincs benne betű`, `nincs benne számjegy`, `nincs benne írásjel`, `szóköz nem lehet benne`.
4. Ügyelj rá, hogy egy teszt **egy** okból bukjon: a „nincs benne számjegy” esetben a jelszó minden más szempontból jó legyen.

**Ellenőrizd** a saját teszteiddel:

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A hosszvizsgálatban `<` helyett `<=` | van piros: legalább egy pontosan 8 karakteres jelszavad van |
| `char.IsLetter(c)` helyett `c >= 'a' && c <= 'z'` | van piros: van olyan jelszavad, amelyben csak ékezetes betű van |
| A szóközt is írásjelnek veszed | van piros |
| Csak az első hibát adod vissza | van piros: például az üres jelszónál, ahol négy hiba van |
| Felcseréled a betű és a számjegy vizsgálatát | van piros: az üres jelszónál a teljes listát hasonlítod össze, nem csak a darabszámát |
| Az írásjelet a `char.IsPunctuation(c)` dönti el | van piros: van `+` jeles jelszavad |

Ha valamelyik rontás után minden zöld maradt, a listádról hiányzott egy eset. Vedd fel!

**Továbbfejlesztési lehetőségek:**

- „A jelszó ne tartalmazza a felhasználónevet.” Milyen kérdéseid vannak? Írd le őket, mielőtt tesztet írnál.

---

## 9.4 Rendrakás háló fölött

**Cél:** egy fénymásoló árszámítása jól működik, de alig olvasható. Átírod, és tesztek figyelik, hogy közben egyetlen ár se változzon.

**A tesztelt osztály:**

```csharp
public static class CopyShop
{
    public static int P(int n, bool c, bool d, bool s)
    {
        int x = 0;
        if (c == true)
        {
            if (n < 50)
            {
                x = n * 90;
            }
            else
            {
                x = n * 70;
            }
        }
        else
        {
            if (n < 50)
            {
                x = n * 30;
            }
            else
            {
                if (n < 200)
                {
                    x = n * 25;
                }
                else
                {
                    x = n * 20;
                }
            }
        }
        if (d == true)
        {
            x = x - x / 10;
        }
        if (s == true)
        {
            if (x > 1000)
            {
                x = x - x / 5;
            }
        }
        return x;
    }
}
```

> **Új elem: rögzítő teszt**
>
> <!-- pdf-breakable -->
>
> A **rögzítő teszt** (*characterization test*) azt írja le, amit a program **most** csinál. Nem kérdezi, hogy jó-e. Olyankor kell, amikor régi, teszt nélküli kódhoz nyúlsz.
>
> 1. Írj tesztet egy bemenettel és egy biztosan rossz elvárt értékkel, például 0-val.
> 2. Futtasd, és az `Actual` értéket írd be elvárt értéknek.
> 3. Ismételd, amíg minden ágra jut legalább egy eset, és a határokra is (2.2).
>
> Az 1.1 feladatban azt tanultad, hogy az elvárt értéket ne a programból másold. Ez a kivétel: itt nem a hibát keresed, hanem a **változást**.

**Működés:**

1. Készíts `Copying` és `Copying.Tests` projektet a fenti osztállyal.
2. Fejtsd meg, mit jelentenek a rövid nevek, és írd le magyarul az árszabást.
3. Írj egy `[Theory]`-t legalább tíz rögzített esettel. Legyen köztük a 49, 50, 199 és 200 oldal, és olyan is, ahol a kedvezmény nem kerek szám: 55 fekete-fehér oldal kétoldalasan. A diákkedvezmény határánál is legyen eset: 37 fekete-fehér oldal, kétoldalasan, diáknak.
4. Tegyél rendet, kis lépésekben, és minden lépés után futtasd a teszteket:
   - beszédes nevek (átnevezés: **Ctrl + R, Ctrl + R**),
   - `== true` és a felesleges kezdőérték törlése,
   - az oldalankénti ár külön metódusba (**Ctrl + .**, *Extract method*),
   - az egymásba ágyazott `if`-ek egyszerűsítése.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A rögzített esetek az eredeti és a rendbe tett programmal | mindkétszer minden zöld |
| 55 oldal, fekete-fehér, kétoldalas | 1238 Ft; diáknak 991 Ft |
| Rendrakás közben `price -= price / 10;` helyett `price = price * 90 / 100;` | piros: 1237 Ft. Papíron ugyanaz, egész osztásnál nem |
| Rendrakás közben az 1000 Ft-os határt a kétoldalas kedvezmény **előtti** árra nézed | piros: a 37 oldal 999 Ft helyett 800 Ft |

49 színes oldal 4410 Ft, 50 oldal viszont csak 3500 Ft. Ez hiba, vagy szándékos kedvezmény? A kódból nem derül ki. **Rendrakás közben ne javítsd ki:** jegyezd fel, és kérdezd meg. A refaktorálás és a hibajavítás két külön munka, két külön commit.

**Továbbfejlesztési lehetőségek:**

- A Visual Studióban a *Test Explorer* beállításai között (fogaskerék) bekapcsolhatod, hogy minden fordítás után lefussanak a tesztek (*Run Tests After Build*). Próbáld ki a rendrakás közben.

---

## Összefoglalás

- **Piros, zöld, rendrakás.** Egyszerre egy új teszt, hozzá a legkevesebb kód, és csak zöld állapotban szépítesz.
- **Tesztlista:** a munka terve. Bármikor bővíthető.
- **Előbb lásd pirosnak.** Az a teszt, amelyet sosem láttál pirosnak, talán semmit sem ellenőriz.
- **A példa kérdéseket szül.** Kérdezz, vagy dönts, és a döntést írd le tesztként.
- **Refaktorálni csak zöld tesztekkel szabad.** Ha nincs teszt, előbb rögzítőt írj.

A fejezet mintája kicsiben:

```csharp
public class StarsTests
{
    // Tesztlista:
    // [x] 3 -> három csillag, két kötőjel
    // [x] 0 és 5: a két széle
    // [x] -1 és 6: kivétel

    [Theory]
    [InlineData(3, "***--")]
    [InlineData(0, "-----")]
    [InlineData(5, "*****")]
    public void Of_Rating_ReturnsFiveSigns(int rating, string expected)
    {
        Assert.Equal(expected, Stars.Of(rating));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Of_OutOfRange_Throws(int rating)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Stars.Of(rating));
    }
}
```

```csharp
public static class Stars
{
    public static string Of(int rating)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rating, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rating, 5);
        return new string('*', rating) + new string('-', 5 - rating);
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Egy TDD-munka közepén járunk. A program eddig ennyit tud:

```csharp
public static class Monogram
{
    public static string From(string name)
    {
        string[] parts = name.Split(' ');
        return $"{parts[0][0]}. {parts[1][0]}.";
    }
}
```

A tesztlista további esetei:

```csharp
public class MonogramTests
{
    [Theory]
    [InlineData("Kis Anna", "K. A.")]           // A
    [InlineData("Őze Éva", "Ő. É.")]            // B
    [InlineData("kis anna", "K. A.")]           // C
    [InlineData("Nagy Kis Anna", "N. K. A.")]   // D
    [InlineData("Kis  Anna", "K. A.")]          // E: két szóköz
    [InlineData("Anna", "A.")]                  // F
    [InlineData("Szabó Csaba", "Sz. Cs.")]      // G
    public void From_Name_ReturnsMonogram(string name, string expected)
    {
        Assert.Equal(expected, Monogram.From(name));
    }
}
```

a) Melyik eset zöld már most?

b) A pirosak közül melyik kettő bukik kivétellel, és melyikkel?

c) Melyik esettel folytatnád, és mi hozzá a legkisebb változtatás?

d) A G eset helyes elvárás? Kitől kérdeznéd meg?

## Kapott program: ajándékkártya

Most fordítva: a **teszteket** kapod meg, a program hiányzik. A `GiftCardTests.cs` a jegyzet `given-programs/ch09-gift-card` mappájában van, a szabály a fájl elején áll.

```csharp
// Ajándékkártya: a tesztek készen vannak, a GiftCard osztályt te írod meg.
//
// A szabály:
// - A kártya egy kezdő egyenleggel és egy utolsó érvényes nappal készül.
// - A Pay a kártyáról fizet. Ha az egyenleg kevés, elfogyasztja, és visszaadja, mennyit kell még készpénzben fizetni.
// - Az utolsó napon a kártya még érvényes. Utána a fizetés kivételt dob, az egyenleg nem változik.
// - Fizetni és feltölteni csak pozitív összeget lehet.
// - A TopUp feltölti a kártyát. Az egyenleg legfeljebb 50 000 Ft lehet; ami fölé vinné, azt elutasítja.

namespace Gifts.Tests;

public class GiftCardTests
{
    private static readonly DateOnly lastDay = new(2027, 6, 30);
    private readonly GiftCard card = new(10_000, lastDay);

    [Fact]
    public void NewCard_KeepsBalance()
    {
        Assert.Equal(10_000, card.Balance);
    }

    [Fact]
    public void Pay_EnoughBalance_NothingLeftToPay()
    {
        int left = card.Pay(4_000, lastDay.AddDays(-30));

        Assert.Equal(0, left);
        Assert.Equal(6_000, card.Balance);
    }

    [Fact]
    public void Pay_MoreThanBalance_ReturnsRest()
    {
        int left = card.Pay(12_500, lastDay.AddDays(-30));

        Assert.Equal(2_500, left);
        Assert.Equal(0, card.Balance);
    }

    [Fact]
    public void Pay_OnLastDay_IsAccepted()
    {
        Assert.Equal(0, card.Pay(1_000, lastDay));
    }

    [Fact]
    public void Pay_AfterLastDay_ThrowsAndKeepsBalance()
    {
        Assert.Throws<InvalidOperationException>(() => card.Pay(1_000, lastDay.AddDays(1)));
        Assert.Equal(10_000, card.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void Pay_NotPositive_Throws(int amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => card.Pay(amount, lastDay.AddDays(-30)));
    }
}
```

**Előbb értsd meg:**

1. Milyen konstruktora, tulajdonsága és metódusa kell legyen a `GiftCard` osztálynak? Mi a visszatérési értékük?
2. Mit ad vissza a `Pay`, ha a kártyán elég pénz van?
3. Hasonlítsd össze a szabályt a tesztekkel. **Mire nincs teszt?**
4. Feltölthető-e a lejárt kártya? Mit mond erről a szabály?

**Módosítsd:**

1. Készíts `Gifts` és `Gifts.Tests` projektet. Másold be a teszteket, és csak annyi programot írj, hogy leforduljon: a metódusok dobjanak `NotImplementedException`-t.
2. Tedd zölddé a teszteket egyenként. A teszteken ne változtass.
3. A szabály hiányzó részét írd meg te, előbb a tesztjeit, aztán a programot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott tesztek | 7 sikeres |
| `day > lastDay` helyett `day >= lastDay` | 1 piros: az utolsó nap még érvényes |
| A saját feltöltéses tesztjeid, és a programban `>` helyett `>=` a felső határnál | van piros: a pontosan 50 000 Ft még elfogadható |

## Gyakorló feladatok

Mindegyiket tesztlistával kezdd, és körökben haladj!

1. **Fájlméret.** `FileSize.Format(long bytes)`: `512 bájt`, `1,5 KB`, `20 MB`. Döntsd el, 1000 vagy 1024 bájt egy KB, és mi legyen 1023 bájtnál. A tizedesvesszőt a gép nyelve ne befolyásolja (6.2).
2. **Szám betűvel.** `NumberText.Of(int number)` 0 és 99 között: `nulla`, `tizenkettő`, `húsz`, `huszonegy`, `harminckettő`. Hol vannak a magyar nyelv csapdái?
3. **Teniszgém.** Egy osztály két játékos pontjait számolja: `15:0`, `30:30`, `egyenlő`, `előny`, `gém`. Nézz utána a szabálynak, és abból írj listát.
4. **Rövidítés.** `TextTools.Shorten("Szegedi tudományegyetem", 12)`: legfeljebb 12 karakter, a végén `…`, és lehetőleg ne vágjon ketté szót.
5. **Sorozatok.** Egy szövegben az egymás utáni egyforma karaktereket rövidítsd: `aaabcc` → `3ab2c`. Írd meg a visszaalakítást is, oda-vissza teszttel.
6. **Rendrakás.** Vedd elő a legelső C#-programjaid egyikét, amelyben van számítás. Szervezd ki egy metódusba (6.1), írj hozzá rögzítő teszteket, és utána tedd rendbe.
7. **Keresd meg!** Mi az a *code kata*? Keress egyet, amelyet a 9.2 feladathoz hasonlóan meg tudsz oldani, és próbáld ki.

> **Vizsgaszemmel.**
>
> - **A feladatlap mintái kész tesztek.** Ha a vizsgafeladat ad példát bemenetre és kimenetre, abból előbb is írhatsz tesztet, mint programot.
> - **Időre dolgozol,** ezért ne mindent így írj. A bonyolultabb számításnál viszont megtérül: nem kell minden próbához végigkattintani a programot.
> - **A kód minősége pontot ér a vizsgaremeknél.** Rendet rakni pedig akkor mersz, ha vannak tesztjeid.

<!-- pdf-page-break -->

# 10 – Hibajavítás teszttel, kódlefedettség

| | |
|---|---|
| **Témakör** | hibajegytől a javításig; regressziós teszt; a legkisebb bukó példa; hibakeresés tesztből; kódlefedettség: sor és ág; mit nem mond meg a 100% |
| **Előfeltétel** | 01–05. fejezet; C#-jegyzet: 2. fejezet (hibakeresés lépésenként), 7.3 (közös menetrend) |
| **Törzsfeladatok** | 10.1, 10.2, 10.4 |
| **Becsült idő** | kb. 4 tanóra |

A tesztek írása közben talált hiba olcsó. A drágábbat a felhasználó találja meg: „nem jó az eredmény, tessék megnézni”. A fejezet első fele arról szól, hogyan lesz egy ilyen mondatból javítás úgy, hogy **ugyanaz a hiba soha többé ne jöhessen vissza**.

A második fele egy mérőszámról szól. A kódlefedettség megmutatja, a program melyik részét nem futtatta egyetlen teszt sem. Hasznos, de könnyű félreérteni.

---

## 10.1 Hibajegytől a javításig

**Cél:** egy portaszolgálat programja a munkaidőt számolja. A három meglévő teszt zöld, mégis ez a hibajegy (*bug report*) érkezett:

> **1. hibajegy.** Az éjszakai műszak munkaideje negatív. A 22:00-tól 06:00-ig tartó műszakra −960 percet ír, pedig 8 óra.

**A tesztelt osztály:**

```csharp
public static class WorkTime
{
    // két időpont („22:00”) között eltelt percek
    public static int Minutes(string from, string to)
    {
        return ToMinutes(to) - ToMinutes(from);
    }

    private static int ToMinutes(string time)
    {
        string[] parts = time.Split(':');
        return int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
    }
}
```

**A meglévő tesztek:**

```csharp
[Theory]
[InlineData("08:00", "16:00", 480)]
[InlineData("07:45", "12:10", 265)]
[InlineData("09:00", "09:00", 0)]
public void Minutes_SameDay_IsDifference(string from, string to, int expected)
{
    Assert.Equal(expected, WorkTime.Minutes(from, to));
}
```

> **Új elem: regressziós teszt**
>
> <!-- pdf-breakable -->
>
> A hiba javításának sorrendje:
>
> 1. **Ismételd meg** a hibát: ugyanazzal a bemenettel ugyanazt a rossz eredményt kapod.
> 2. **Írj rá tesztet.** Az elvárt értéket a szabályból számold ki. A tesztnek **pirosnak** kell lennie: ezzel bizonyítod, hogy tényleg ezt a hibát fogtad meg.
> 3. **Javítsd ki** a programot, a tesztet ne.
> 4. Futtasd **az összes** tesztet. A javítás nem ronthatott el mást.
> 5. A teszt **marad.** Az ilyen teszt neve **regressziós teszt** (*regression test*). A regresszió azt jelenti, hogy ami egyszer már jó volt, újra elromlik. Tágabb értelemben **regressziós tesztelésnek** azt is hívják, amikor minden változtatás után újra lefuttatod az összes régi tesztet.
>
> A teszt fölé egy sorban írd oda, melyik hibajegyhez tartozik. Fél év múlva te sem fogod tudni, miért pont 22:00 és 06:00 van benne.

**Működés:**

1. Készíts `Work` és `Work.Tests` projektet a fenti osztállyal és tesztekkel.
2. Írd meg a regressziós tesztet:

```csharp
// 1. hibajegy: az éjszakai műszak munkaideje negatív volt
[Fact]
public void Minutes_NightShift_CrossesMidnight()
{
    Assert.Equal(480, WorkTime.Minutes("22:00", "06:00"));
}
```

3. Futtasd. A `−960` pontosan a hibajegy száma, tehát jó helyen jársz.
4. Valaki ezt javasolja: `return Math.Abs(ToMinutes(to) - ToMinutes(from));`. Eltűnik a mínuszjel. Próbáld ki!
5. Írd meg az igazi javítást: ha az eredmény negatív, a műszak átnyúlt a következő napra, tehát hozzá kell adni 24 órát.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A regressziós teszt a régi programmal | piros: `Expected: 480`, `Actual: -960` |
| A `Math.Abs` javaslat | továbbra is piros: `Actual: 960`. A mínuszjel eltűnt, a hiba nem |
| A teszt elvárása `Assert.True(… > 0)`, a program a `Math.Abs` változat | **zöld**, pedig a 8 órás műszakra 16 órát fizetnek. Az elvárás túl gyenge volt |
| Az igazi javítás | 4 sikeres |

**Továbbfejlesztési lehetőségek:**

- A 09:00–09:00 most 0 perc. De mi van, ha valaki 24 órás ügyeletet tart? Az adatokból ez nem derül ki. Mit javasolnál a megrendelőnek?

> **Háttér: egy kétszer leírt sor**
>
> 2014 februárjában az Apple sürgős javítást adott ki az iPhone-okhoz, majd a Mac gépekhez is. A biztonságos kapcsolat felépítését végző C-kódban egy `if` utáni `goto fail;` sor véletlenül kétszer szerepelt, kapcsos zárójelek nélkül. A második sor már nem tartozott az `if`-hez, ezért mindig lefutott, és átugrotta az aláírás ellenőrzését. A telefon hamis aláírású kapcsolatot is elfogadott. Később egy tesztelő megmutatta, hogy a hibát néhány soros egységteszt kiszűrte volna. Ugyanezt a szerkezetet a „Zöld vagy piros?” részben te is kipróbálhatod.

---

## 10.2 A legkisebb bukó példa

**Cél:** a C#-jegyzet 7.3 feladatában két busz menetrendjét fésülted össze. Ebben a változatban van egy hiba, és csak annyit tudsz: a valódi menetrendből eltűnt egy indulás. 18 szám közül kell megtalálnod, melyik, és miért.

**A tesztelt osztály** (az időpontok percben, éjféltől számolva):

```csharp
public static class Timetable
{
    // két növekvő sorrendű lista összefésülése egyetlen növekvő listába
    public static List<int> Merge(List<int> first, List<int> second)
    {
        List<int> result = [];
        int i = 0;
        int j = 0;
        while (i < first.Count && j < second.Count)
        {
            if (first[i] < second[j])
            {
                result.Add(first[i]);
                i++;
            }
            else
            {
                result.Add(second[j]);
                j++;
                if (first[i] == second[j - 1])
                {
                    i++;
                }
            }
        }
        while (i < first.Count)
        {
            result.Add(first[i]);
            i++;
        }
        while (j < second.Count)
        {
            result.Add(second[j]);
            j++;
        }
        return result;
    }
}
```

**A hibajegyből írt teszt:**

```csharp
[Fact]
public void Merge_TwoLines_KeepsEveryDeparture()
{
    List<int> line1 = [305, 320, 335, 350, 365, 380, 395, 410];
    List<int> line2 = [300, 312, 324, 336, 348, 360, 372, 380, 396, 408];

    List<int> all = Timetable.Merge(line1, line2);

    Assert.Equal(18, all.Count);
}
```

> **Új elem: kicsinyítés és hibakeresés tesztből**
>
> <!-- pdf-breakable -->
>
> Az első fogás a **kicsinyítés**. Nagy bemenettel nehéz hibát keresni. Vágd felére az adatokat: még piros? Akkor a hiba ebben a felében van, vágd tovább. Zöld lett? Akkor a másik felét nézd. Ha mindkét fél zöld, a hibához két távoli elem együtt kell: ilyenkor kisebb darabokat vegyél el. Addig csináld, amíg egyetlen elemet sem tudsz elvenni úgy, hogy piros maradjon. Ez a **legkisebb bukó példa**, és általában már ránézésre megmondja az okot.
>
> A második fogás a **hibakeresés tesztből**. A tesztet lépésenként is futtathatod, mint egy programot:
>
> 1. Tegyél töréspontot a tesztelt metódusba (**F9**).
> 2. A *Test Explorer*ben kattints a tesztre jobb gombbal, és válaszd a *Debug* pontot.
> 3. A program megáll a törésponton. Lépj **F10**-zel, és figyeld a változókat.
>
> Ezért jó, ha kicsi a példa: 18 elem helyett kettőn kell végiglépkedni. Bekérni és begépelni sem kell semmit.

**Működés:**

1. Készíts `Buses` és `Buses.Tests` projektet az osztállyal, a fenti teszttel és két egyszerűbbel: két eltérő lista (`[305, 320]` és `[300, 312]`), illetve egy üres és egy nem üres lista.
2. Futtasd. A nagy teszt annyit mond: `Expected: 18`, `Actual: 17`. Ebből nem derül ki, melyik indulás hiányzik. Hasonlítsd inkább a teljes listát: `Assert.Equal(line1.Concat(line2).Order(), all);`
3. Kicsinyítsd a két listát, amíg csak lehet. Mielőtt továbbolvasol, próbáld meg két elemig lemenni.
4. A legkisebb példa mellett indítsd el a hibakeresőt, és nézd végig, mikor lép az `i` és a `j`.
5. Javítsd ki a programot. A kicsi tesztet hagyd meg regressziós tesztnek, a nagyot törölheted.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A teljes lista összehasonlítása | az eltérés az eredmény 13-as helyén van: két 380 kellene, csak egy van |
| `Timetable.Merge([380], [380])` | piros: `Expected: [380, 380]`, `Actual: [380]` |
| A javítás után | minden zöld |

A javítás egy törlés: valaki ki akarta szűrni az ismétlődéseket. Két busz viszont indulhat ugyanabban a percben.

**Továbbfejlesztési lehetőségek:**

- Írj véletlen adatokkal dolgozó tesztet, rögzített kezdőértékkel (7.5): 200 alkalommal két rendezett, véletlen lista, az elvárt érték pedig `first.Concat(second).Order()`. Megtalálja a hibát?

---

## 10.3 Mit nem láttak a tesztek?

**Cél:** megméred, hogy a tesztjeid a program mekkora részét futtatták le, és megkeresed, mi maradt ki.

**A tesztelt osztály:**

```csharp
public static class Irrigation
{
    // hány percig menjen ma az öntöző
    public static int Minutes(int temperature, bool rainedToday, bool isLawn)
    {
        if (rainedToday || temperature < 10)
        {
            return 0;
        }

        int minutes = temperature >= 30 ? 20 : 10;
        if (isLawn)
        {
            minutes += 5;
        }
        return minutes;
    }
}
```

> **Új elem: kódlefedettség**
>
> <!-- pdf-breakable -->
>
> A **kódlefedettség** (*code coverage*) megmutatja, mit futtattak le a tesztek:
>
> - **sorlefedettség** (*line coverage*): a sorok hány százaléka futott le,
> - **áglefedettség** (*branch coverage*): az elágazásoknak hány százaléka. Egy `if`-nek két ága van: igaz és hamis. A `? :` és a `||` is elágazás.
>
> A **Visual Studio 2026** menüjében: *Test → Analyze Code Coverage for All Tests*. Az eredmény a *Code Coverage Results* ablakban jelenik meg, osztályonként és metódusonként. Az ablak *Show Code Coverage Coloring* gombja a forráskódot is kiszínezi. (A Visual Studio 2022-ben ez csak az Enterprise változatban volt meg.)
>
> Parancssorból az xUnit-sablonban lévő `coverlet.collector` csomag mér:
>
> ```text
> dotnet test --collect:"XPlat Code Coverage"
> ```
>
> Az eredmény egy `coverage.cobertura.xml` fájl a tesztprojekt `TestResults` mappájában. Az első soraiban keresd a `line-rate` és a `branch-rate` értéket: a `0.8181` 82%-ot jelent. A két eszköz kicsit másképp számol, ezért a százalékaik eltérhetnek.

**Működés:**

1. Készíts `Garden` nevű **osztálykönyvtárat** és `Garden.Tests` projektet. (Konzolos projektnél a `Program.cs` sorai is beleszámítanának.)
2. Írj egy `[Theory]`-t `Minutes_Weather_ReturnsTime` néven, és egyenként vedd fel az alábbi eseteket. Mindegyik után mérj!

**Ellenőrizd** (a `coverlet` számai):

| Az új eset | Sor | Ág |
|---|---|---|
| 35 °C, nem esett, gyep: 25 perc | 82% | 62,5% |
| 20 °C, esett, gyep: 0 perc | 100% | 87,5% |
| 5 °C, nem esett, gyep: 0 perc | 100% | 87,5% |
| 20 °C, nem esett, nem gyep: 10 perc | 100% | 100% |

Nézd meg alaposan a táblázatot:

- **A sorlefedettség már két esetnél 100%,** pedig a hideg időt és a gyep nélküli kertet még senki sem próbálta ki. Törölheted a `|| temperature < 10` feltételt, és a két teszt zöld marad.
- **A második esetnél az áglefedettség egyetlen ágat hiányol:** a 30 fok alatti, esőmentes napot (a `? :` második felét). A hideget és a gyep nélküli kertet viszont tévesen fedettnek látja.
- **A harmadik esetnél semelyik szám sem nőtt,** pedig ez az eset fontos: innentől a fenti törlés már piros.
- **A negyedik után minden 100%.** Írd át a `>= 30` feltételt `> 30`-ra, vagy a `< 10`-et `<= 10`-re: minden zöld. A határértékek (2.2) ugyanúgy hiányoznak.

A legerősebb bizonyíték: próbáld ki ezt a **három** esetet a fenti négy helyett: 35 °C, nem esett, gyep (25 perc); 20 °C, esett, gyep (0 perc); 20 °C, nem esett, gyep (15 perc). A sor- és az áglefedettség is 100%, pedig hideg nap és gyep nélküli kert egyszer sem volt. Törölheted a `|| temperature < 10` feltételt, vagy írhatsz `if (true)`-t az `if (isLawn)` helyére: mindhárom teszt zöld marad.

**Továbbfejlesztési lehetőségek:**

- Egészítsd ki az esetsort úgy, hogy az utolsó pont két átírása is piros legyen. Hány eset kellett összesen?
- Az XML-ből szép weblapot készít a ReportGenerator nevű ingyenes eszköz. Telepítés: `dotnet tool install -g dotnet-reportgenerator-globaltool`, használat: `reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:coverage-report`, utána nyisd meg az `index.html` fájlt.

---

## 10.4 100%, és mégis hibás

**Cél:** egy festékbolt programja kiszámolja, hány doboz festék kell a falra. Minden teszt zöld, a lefedettség 100%, a vevők mégis visszajönnek, mert elfogyott a festék.

**A szabály:** egy doboz 8 m²-re elég. Két rétegnél a felület duplán számít. Csak egész dobozt lehet venni, legalább egyet. **A festéknek elégnek kell lennie.**

**A tesztelt osztály:**

```csharp
public static class PaintOrder
{
    public const int SquareMetersPerCan = 8;

    // hány doboz festék kell; legalább egyet mindig venni kell
    public static int Cans(int squareMeters, bool twoCoats)
    {
        if (twoCoats)
        {
            squareMeters *= 2;
        }
        int cans = squareMeters / SquareMetersPerCan;
        if (cans < 1)
        {
            cans = 1;
        }
        return cans;
    }
}
```

**A meglévő tesztek:**

```csharp
public class PaintOrderTests
{
    [Theory]
    [InlineData(16, false, 2)]
    [InlineData(16, true, 4)]
    [InlineData(4, false, 1)]
    public void Cans_Area_ReturnsCount(int squareMeters, bool twoCoats, int expected)
    {
        Assert.Equal(expected, PaintOrder.Cans(squareMeters, twoCoats));
    }
}
```

**Működés:**

1. Készíts `Painting` osztálykönyvtárat és `Painting.Tests` projektet. Futtasd a teszteket, és mérd meg a lefedettséget.
2. Ne a kódot nézd, hanem a szabályt: melyik mondatára nincs teszt?
3. Írd meg a hiányzó eseteket a határok két oldalán, javíts, majd mérj újra.
4. Javítás után a lefedettség csökken. Melyik sor nem fut már le egyik esetnél sem? A szabály melyik mondata tartozik hozzá, és milyen bemenet kell a kipróbálásához?
5. Próbáld ki ezt a „tesztet” is a többi nélkül, és mérd meg a lefedettségét:

```csharp
[Fact]
public void Cans_Runs()
{
    PaintOrder.Cans(16, true);
    PaintOrder.Cans(4, false);
}
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kapott három eset | zöld; 100% sor, 100% ág |
| Új esetek: 17, 24 és 25 m², egy réteg | a 17 és a 25 piros: `Expected: 3`, `Actual: 2`; `Expected: 4`, `Actual: 3` |
| A javítás után | 6 sikeres, de a lefedettség 75%-ra **csökken** |
| Megkeresed a fedetlen sort, és írsz rá esetet | 7 sikeres, megint 100% |
| Csak a `Cans_Runs` teszt | zöld; 100% sor, 100% ág. Nincs benne `Assert`, tehát semmit sem ellenőriz |

> **Jegyezd meg: mire jó a lefedettség?**
>
> - A fedetlen sor biztosat mond: **itt van kód, amelyet senki sem próbált ki.** Nézd meg, mi az.
> - A magas szám nem mond biztosat. A lefuttatott sor még lehet hibás, és a hiányzó sort (amelyet elfelejtettél megírni) semmilyen mérő nem látja.
> - Ne a százalékért írj tesztet. A szabályból indulj ki, a végén pedig a lefedettséggel nézd meg, mi maradt ki.

**Továbbfejlesztési lehetőségek:**

- Mérd meg a 2. vagy a 4. fejezet egyik saját megoldását. Van benne nem fedett ág? Hiányzik rá teszt, vagy felesleges a kód?

---

## Összefoglalás

- **Hibajegy, piros teszt, javítás, minden teszt zöld.** A teszt marad.
- **Az elvárt érték legyen pontos.** A „nagyobb, mint nulla” a rossz javítást is elfogadja.
- **Kicsinyítsd a példát,** amíg piros marad. Aztán jöhet a hibakereső: jobb gomb a teszten, *Debug*.
- **Sor- és áglefedettség:** azt mutatja, mi **nem** futott le.
- **100% nem jelent hibátlant.** A határértéket, a hiányzó szabályt és a hiányzó `Assert`-et nem látja.

A fejezet mintája kicsiben:

```csharp
public static class Statistics
{
    public static double Median(List<int> values)
    {
        List<int> sorted = values.Order().ToList();
        int middle = sorted.Count / 2;
        if (sorted.Count % 2 == 1)
        {
            return sorted[middle];
        }
        return (sorted[middle - 1] + sorted[middle]) / 2.0;
    }
}
```

```csharp
public class StatisticsTests
{
    [Fact]
    public void Median_OddCount_IsMiddleOne()
    {
        Assert.Equal(3, Statistics.Median([5, 1, 3]));
    }

    // 7. hibajegy: páros darabszámnál egész lett az eredmény (2,5 helyett 2)
    [Fact]
    public void Median_EvenCount_CanBeHalf()
    {
        Assert.Equal(2.5, Statistics.Median([1, 2, 3, 4]));
    }
}
```

## Zöld vagy piros?

Először gondold végig, csak utána futtasd!

**1.** Beléptetőkapu, kapcsos zárójelek nélkül. A behúzás megtéveszthet!

```csharp
public static class Gate
{
    // beléphet-e: van kártyája, és 6 és 22 óra között jár
    public static bool CanEnter(string card, int hour)
    {
        if (card == "")
            return false;
            return false;

        if (hour < 6 || hour >= 22)
            return false;

        return true;
    }
}
```

```csharp
public class GateTests
{
    [Fact]
    public void A_NoCard_CannotEnter()
    {
        Assert.False(Gate.CanEnter("", 12));
    }

    [Fact]
    public void B_CardAtNight_CannotEnter()
    {
        Assert.False(Gate.CanEnter("K-17", 23));
    }

    [Fact]
    public void C_CardAtNoon_CanEnter()
    {
        Assert.True(Gate.CanEnter("K-17", 12));
    }
}
```

a) Melyik teszt zöld, melyik piros?

b) Van köztük olyan, amelyik zöld, de nem azért, amiért kellene?

c) A fordító is szól. Mit ír ki, és hányadik sorra?

d) Írd át úgy, hogy minden ág kapcsos zárójelek közé kerüljön. Hogyan tűnik el ettől ez a hibafajta?

**2.** Egy projekt lefedettsége 40%. Egy másiké 95%. Melyikben van több hiba? Mit kérdeznél meg, mielőtt válaszolsz?

## Kapott program: hűségkártya

A `LoyaltyCard.cs` a jegyzet `given-programs/ch10-loyalty-card` mappájában van, a szabály a fájl elején áll. Négy hibajegy érkezett:

> 1. „Pontosan 10 000 Ft-ért vásároltam, és csak 100 pontot kaptam.”
> 2. „199 Ft-ért vásároltam, és 2 pont helyett csak 1-et kaptam.”
> 3. „600 pontom volt, ezüst fokozattal. Elköltöttem a pontjaimat, és alap fokozatú lettem.”
> 4. „400 pontom volt, és egy 300 Ft-os terméknél 300 pontot vont le.”

```csharp
// Hűségkártya. A szabály:
// - Minden teljes 100 Ft után 1 pont jár. A legalább 10 000 Ft-os vásárlás dupla pontot ér.
// - A fokozat az összes valaha szerzett ponttól függ: 500-tól ezüst, 1000-től arany. A beváltás nem ront rajta.
// - Fizetéskor 1 pont 1 Ft-ot ér, de az árnak legfeljebb a fele (lefelé kerekítve) fizethető ponttal.

public class LoyaltyCard
{
    public int Points { get; private set; }
    public int TotalPoints { get; private set; }

    public string Level
    {
        get
        {
            if (Points >= 1000)
            {
                return "arany";
            }
            if (Points >= 500)
            {
                return "ezüst";
            }
            return "alap";
        }
    }

    public void AddPurchase(int price)
    {
        int points = price / 100;
        if (price > 10_000)
        {
            points *= 2;
        }
        Points += points;
        TotalPoints += points;
    }

    // visszaadja, mennyit kell még pénzben fizetni
    public int PayWithPoints(int price)
    {
        int used = Math.Min(Points, price);
        Points -= used;
        return price - used;
    }
}
```

**Előbb értsd meg:**

1. Olvasd el a szabályt, és minden hibajegynél döntsd el: hiba, vagy a felhasználó értette félre? **Az egyik nem hiba.**
2. Mi a különbség a `Points` és a `TotalPoints` között?

**Módosítsd:**

1. Készíts `Loyalty` osztálykönyvtárat és `Loyalty.Tests` projektet.
2. Minden hibajegyhez írj tesztet. A három valódi hibánál legyen piros, és csak utána javíts. Egyszerre egy hibajeggyel foglalkozz.
3. Ahhoz is írj tesztet, amelyik nem hiba: azt rögzíti, hogy a program jól működik. Írj egy udvarias, kétmondatos választ is a vevőnek.
4. Egészítsd ki a teszteket a fokozatok határaival, és mérd meg a lefedettséget. (Tipp: a 499 ponthoz két vásárlás kell: 24 900 Ft-ért 498 pont jár, még 100 Ft-ért egy.)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A hibajegyek tesztjei a kapott programmal | 3 piros, 1 zöld |
| Pontosan 10 000 Ft-os vásárlás a javítás után | 200 pont |
| 400 pont, 300 Ft-os termék a javítás után | 150 Ft-ot kell fizetni, 250 pont marad |
| 301 Ft-os termék ugyanígy | 151 Ft-ot kell fizetni: a fele lefelé kerekítve 150 pont |
| A fokozatok: 499, 500, 999 és 1000 pont | alap, ezüst, ezüst, arany |

## Gyakorló feladatok

1. **Saját hibanapló.** Vedd elő egy régi programodat, amelyben emlékszel egy kijavított hibára. Írj hozzá regressziós tesztet, majd állítsd vissza a hibát, és nézd meg, piros lesz-e.
2. **Jó hibajegy.** A „nem működik” nem hibajegy. Írj meg egyet a 10.2 hibájáról: mit csináltál, mit vártál, mi történt helyette. Cseréljetek egy osztálytársaddal: a másik a hibajegyből meg tudja írni a tesztet?
3. **Kicsinyítés.** Kérj meg valakit, hogy rejtsen el egy hibát a C#-jegyzet 7.4 rendezésében. Írj tesztet egy húszelemű listával, és kicsinyítsd a példát.
4. **Üres fejezet.** Mérd meg a 8.3 feladat lefedettségét kétszer: csak az egységtesztekkel (`--filter "Category!=Integration"`), majd mindennel. Mi a különbség oka?
5. **Teljes ágtábla.** Rajzold le a 9.4 feladat `PricePerPage` metódusának ágait. Hány eset kell az összeshez, és hány a határokhoz?
6. **Két hiba egyszerre.** Ha egy tesztben két `Assert` van, és mindkettő bukna, csak az elsőt látod. Keress ilyet a saját tesztjeid között, és bontsd ketté.
7. **Keresd meg!** Mi az a mutációs tesztelés (*mutation testing*)? Mi köze van az „Ellenőrizd” táblázatok rontásaihoz?

> **Vizsgaszemmel.**
>
> - **Ha rossz eredményt kapsz,** kicsinyíts: két-három soros adatfájllal sokkal gyorsabban megtalálod a hibát, mint az eredetivel.
> - **A vizsgaremek dokumentációjába** jól illik egy hiba története: hibajegy, bukó teszt, javítás, zöld futás képernyőképpel. Ez mutatja meg, hogy a tesztjeid dolgoztak is.
> - **A lefedettségi százalékot is beírhatod,** de tudd megmagyarázni: mi maradt ki belőle, és miért.

<!-- pdf-page-break -->

# 11 – Záró projekt és tesztdokumentáció

| | |
|---|---|
| **Témakör** | követelményből tesztterv; egységteszt, integrációs teszt és kézi teszt egy programhoz; hibajegy; tesztjegyzőkönyv; a vizsgaremek tesztelése |
| **Előfeltétel** | 01–04. és 06. fejezet; 7.2, 8.1, 10.1 és 10.3 feladat (a többi fejezet ajánlott) |
| **Törzsfeladatok** | mind |
| **Becsült idő** | kb. 6 tanóra |

Ebben a fejezetben nincs új `Assert`. Egy egész programot kapsz, amelyet valaki más írt, és azt a kérdést: **átadható a megrendelőnek?** Mire a végére érsz, nemcsak tesztjeid lesznek, hanem papírjaid is: terv, hibajegyek, jegyzőkönyv. A szakmai vizsgán bemutatott vizsgaremeknek is része a tesztelés dokumentációja.

Dolgozhattok párban is: az egyik a tagokat és a klubot teszteli, a másik a kölcsönzést és a fájlt, a végén pedig átnézitek egymás tesztjeit.

**A kapott program:** a `given-programs/ch11-game-club` mappában egy teljes megoldást találsz.

| Hol? | Mi van benne? |
|---|---|
| `requirements.md` | a megrendelő követelményei, K1-től K8-ig számozva |
| `GameClub.Core` | az osztályok: `Game`, `Member`, `Loan`, `Club`, `GameFile` |
| `GameClub.App` | a konzolos felület és a `games.csv` |

Tesztprojekt nincs. Az osztályokban **öt hiba** van, a felületen pedig továbbiak: azokat kézi teszttel fogod megtalálni.

---

## 11.1 Tesztterv a követelményekből

**Cél:** mielőtt egyetlen tesztet írnál, megtervezed, mit kell kipróbálni. Ebből látszik majd, hol tartasz, és mikor vagy kész.

**A követelmények** (`requirements.md`):

- **K1.** Egy tagnál egyszerre legfeljebb 2 játék lehet.
- **K2.** Ami ki van kölcsönözve, azt más nem viheti el.
- **K3.** A kölcsönzés 14 napra szól: a március 1-jén elvitt játék határideje március 15.
- **K4.** A határidő napján visszahozott játék még nem késik. Utána minden megkezdett nap 50 Ft, de legfeljebb 1500 Ft.
- **K5.** A kölcsönzés egyszer hosszabbítható, 7 nappal, legkésőbb a határidő napján.
- **K6.** A keresés a cím részletére keres, a kis- és nagybetű nem számít. A találatok cím szerint rendezettek.
- **K7.** A játékot csak az viheti el, aki a kölcsönzés napján már betöltötte a korhatárt.
- **K8.** A `games.csv` üres sorait a program kihagyja. Hibás sornál megmondja a sor számát.

Ha egy kölcsönzés vagy hosszabbítás nem sikerül, a nyilvántartás nem változik.

> **Új elem: tesztterv**
>
> <!-- pdf-breakable -->
>
> A **tesztterv** (*test plan*) leírja, mit, hogyan és milyen sorrendben tesztelsz. Kis programnál elég egy táblázat:
>
> | Követelmény | Teszteset | Elvárt eredmény | Hogyan? |
> |---|---|---|---|
> | K1 | 2 játék van nála, elvinne egy harmadikat | kivétel, a játék szabad marad | egységteszt |
> | K4 | visszahozás a határidő napján | 0 Ft | egységteszt |
> | K8 | a program saját `games.csv` fájlja | 6 játék | integrációs teszt |
> | menü | nem létező menüpont | érthető válasz | kézi teszt |
>
> - Minden követelményhez jut legalább egy sor. A határoknál (K1, K3, K4, K5, K7) több is kell (2.2).
> - A „Hogyan?” oszlopban először mindig az egységtesztet fontold meg. Integrációs teszt ott kell, ahol fájl vagy adatbázis is részt vesz, kézi ott, ahol képernyő és ember.
> - **A tervet a követelményekből írd, ne a kódból.** Ha a kódot olvasod, azt teszteled le, amit a program csinál, nem azt, amit kellene.

**Működés:**

1. Olvasd el a követelményeket. A kódot még ne nyisd meg!
2. Készítsd el a tervet, legalább 20 tesztesettel. Karold be, melyik a határ, és melyik a „nem sikerül” eset.
3. Írd össze a kérdéseidet a megrendelőhöz. Például: ha a hosszabbított játék késik, a 14. vagy a 21. nap után számít a díj?
4. Indítsd el a programot, és játssz vele öt percet. Ami gyanús, írd fel, de még ne javíts semmit.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Végigmész a K1–K8 listán | mindegyikhez van sor a tervben |
| Megkeresed a határokat | K1: 2 és 3 játék; K4: 0, 1, 30 és 31 nap késés; K5: a határidő napja és a következő; K7: a születésnap és az előző nap |
| Megkeresed a „nyilvántartás nem változik” eseteit | a sikertelen kölcsönzés és hosszabbítás után is ellenőrzöl valamit |

---

## 11.2 A terv szerint: automatikus tesztek

**Cél:** a terv sorai tesztek lesznek. A piros tesztekből hibajegy születik, abból javítás.

**Működés:**

1. Adj a megoldáshoz `GameClub.Tests` projektet, a `GameClub.Core` projektre hivatkozva.
2. Osztályonként egy tesztosztály: `MemberTests`, `LoanTests`, `ClubTests`, `GameFileTests`. A teszt fölé írd megjegyzésbe a követelmény jelét (`// K4`).
3. A dátumok legyenek a tesztben rögzített napok. Szerencsére minden metódus paraméterként kapja a mai napot (7.2).
4. A `games.csv` beolvasására **egy** integrációs teszt elég, `[Trait]` címkével. A többit a `ParseLines` metóduson próbáld ki.
5. A pirosakat ne javítsd ki azonnal. Előbb írj mindegyikről hibajegyet, utána egyenként javítsd őket.
6. A végén mérd meg a lefedettséget (10.3), és nézd meg, mi maradt ki.

> **Új elem: a jó hibajegy**
>
> <!-- pdf-breakable -->
>
> A **hibajegy** (*bug report*) alapján egy másik fejlesztő is meg tudja ismételni a hibát. Ezek kellenek bele:
>
> | Mező | Példa (nem ebből a programból) |
> |---|---|
> | Azonosító és cím | H3. A csütörtöki lista üres |
> | Lépések | 1. Indítsd el a programot. 2. Válaszd a „Napi lista” pontot. 3. Írd be: `csütörtök` |
> | Elvárt eredmény | a csütörtöki 4 óra |
> | Tényleges eredmény | üres lista, hibaüzenet nélkül |
> | Súlyosság | közepes: a többi nap jó, de ezt a napot nem lehet használni |
> | Teszt | `GetLessons_Thursday_ReturnsFour` |
>
> Kerüld a „nem jó” és a „néha nem működik” kifejezést. Azt írd le, mit **csináltál**, és mit **láttál**. Az okot csak akkor, ha biztosan tudod.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az összes teszted a kapott programmal | öt követelménynél van piros: K1, K4, K5, K6 és K7 |
| K2, K3 és K8 tesztjei | zöldek: ezek jók, a tesztjeik mégis kellenek |
| Az öt javítás után | minden zöld (a mintamegoldásban 28 teszt) |
| A javítás után elrontod a `Return` metódust: kimarad a `loans.Remove(loan);` | van piros. Ha nincs, hiányzik egy teszteseted: visszahozás után újra lehet kölcsönözni |
| A `Return` metódus mindig 0 Ft-ot ad vissza | van piros. Ha nincs, a díjat csak a `Loan` osztályon nézted, a klubon át nem. A lefedettség ettől még lehet 100% |
| A K1 korlátnál az összes kölcsönzést számolod, nem a tagét | van piros. Ha nincs, hiányzik a második tag a teszteidből |
| A `Search` metódusból kiveszed a rendezést | van piros. Ha nincs, a tesztadataid eleve cím szerint álltak |
| Lefedettség a mintatesztekkel | `GameClub.Core`: 100% sor, 100% ág |

---

## 11.3 Amit csak ember lát: kézi tesztek

**Cél:** a felületet nem egységteszt nézi, hanem te. Hogy ne maradjon ki semmi, és más is meg tudja ismételni, ezt is leírod.

> **Új elem: kézi teszteset**
>
> <!-- pdf-breakable -->
>
> A **kézi tesztnek** (*manual test*) ugyanazok a részei, mint az automatikusnak: előkészítés, végrehajtás, ellenőrzés (1.4).
>
> | Mező | Példa |
> |---|---|
> | Azonosító | M1 |
> | Előfeltétel | a program most indult, minden játék szabad |
> | Lépések | 1. `3` 2. `T01` 3. `Kis Anna` 4. `2013-05-10` |
> | Elvárt eredmény | „Kiadva”, a határidő 14 nappal későbbi; az `1` listában nincs ott a `T01` |
> | Tényleges eredmény | *(futtatáskor töltöd ki)* |
> | Állapot | sikeres / sikertelen |
>
> Az elvárt eredményt **a futtatás előtt** írd be. Utólag könnyű elhinni, hogy pont ezt vártad.

**Működés:**

1. Írj legalább hat kézi tesztesetet. Legyen köztük: szokásos kölcsönzés; piros hibaüzenet; ékezetes keresés; nem létező menüpont; hibásan beírt dátum.
2. Hajtsd végre őket, és töltsd ki a két utolsó mezőt.
3. A dátumnál próbáld ki ezeket is: `2013.05.10`, `tegnap`, `május 10`, és azt is, ha csak Entert nyomsz.
4. Amit találtál, arról írj hibajegyet, és javítsd.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `tegnap` a születési dátumnál, vagy csak Enter | a menü tovább működik, de az üzenet **angol**: `String 'tegnap' was not recognized as a valid DateOnly.` A felhasználónak ez nem segít |
| `május 10` a születési dátumnál, magyar gépen | **elfogadja**, és idei születésnek veszi: a `T02` játéknál: „10 éves kortól kölcsönözhető”. A felhasználó nem érti, miért |
| Nem létező menüpont (`9`) | nem történik semmi, üzenet sincs. Hiba ez? A követelmények nem írják: javaslatként jegyezd fel |
| `Nagy Pál`, majd `nagy pál` ugyanazzal a születési dátummal | a program két külön tagnak látja őket, így négy játékot is elvihetnek. Mit javasolnál? |

A dátumnál a `DateOnly.Parse` túl engedékeny. A `DateOnly.TryParseExact(text, "yyyy-MM-dd", out DateOnly date)` csak a kért formát fogadja el, és kivétel helyett `false` értékkel jelez, így magyar üzenetet írhatsz ki.

**Továbbfejlesztési lehetőségek:**

- A dátum értelmezését szervezd ki a `GameClub.Core` projektbe. Onnantól nem kell kézzel tesztelni: a harmadik lépés négy bemenete egy `[Theory]` lesz.

---

## 11.4 Tesztjegyzőkönyv

**Cél:** a munkád eredményét egy oldalon összefoglalod annak, aki dönt: átadható-e a program?

> **Új elem: tesztjegyzőkönyv**
>
> <!-- pdf-breakable -->
>
> A **tesztjegyzőkönyv** (*test report*) a futtatás eredményének dokumentációja. Ezek legyenek benne:
>
> 1. **Mit és mikor:** a program neve és változata (például a commit azonosítója), a dátum, a tesztelő, a környezet (Windows és .NET verziója).
> 2. **Automatikus tesztek:** hány futott, hány sikeres, és egy kép a *Test Explorer*ről. A lefedettség.
> 3. **Kézi tesztek:** a kitöltött táblázat.
> 4. **Hibák:** azonosító, cím, súlyosság, állapot (nyitott vagy javított).
> 5. **Összegzés:** két-három mondat. Átadható? Milyen ismert hibával?
>
> Az automatikus rész listáját a `dotnet test` is elkészíti, böngészőben megnyitható formában:
>
> ```text
> dotnet test --logger "html;LogFileName=test-report.html"
> ```
>
> A fájl a tesztprojekt `TestResults` mappájába kerül. Beadás előtt nézz bele: a gépeden lévő teljes útvonal, és vele a felhasználóneved is benne lehet.

**Működés:**

1. Készíts `docs` mappát a megoldás mellé, benne: `test-plan.md`, `bug-reports.md`, `test-report.md`.
2. Futtasd az összes tesztet, és töltsd ki a jegyzőkönyvet.
3. Írd meg az összegzést úgy, hogy olyan ember is értse, aki nem programozó.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Egy osztálytársad elolvassa az összegzést | egy percen belül meg tudja mondani, átadható-e a program |
| Kiválasztasz egy követelményt, például a K5-öt | a tervtől a teszten át a jegyzőkönyvig végig követhető |
| Kiválasztasz egy javított hibát | van hozzá hibajegy, teszt és commit |

---

## 11.5 A saját programod

**Cél:** ugyanezt végigcsinálod a vizsgaremekeden vagy egy másik saját programodon.

A Szoftverfejlesztő és -tesztelő szakma képzési és kimeneti követelményei szerint a vizsgaremeknek tartalmaznia kell **a tesztekhez végzett kódot és a teszteredmények dokumentációját** is, a bemutatáskor pedig külön pont jár a tesztelés bemutatásáért. A tesztelés tehát a munka része, nem utólagos dísz.

**Működés:**

1. Írd le a programod tíz legfontosabb követelményét, számozva.
2. Keresd meg a három legkockázatosabb részt: ahol számolsz, ahol adatot olvasol be, és ahol a felhasználó bármit beírhat.
3. Nézd meg, melyik tesztelhető már most. Amelyik nem, azt szervezd ki (6. fejezet). Kis lépésekben haladj, rögzítő tesztekkel (9.4).
4. Írj hozzájuk teszteket. Tíz jó teszt többet ér, mint ötven egyforma.
5. Készítsd el a három dokumentumot, és tedd őket a repóba.
6. Készülj fel a bemutatóra: válassz **egy** tesztet, amelyet el tudsz magyarázni, és **egy** hibát, amelyet teszttel találtál meg.

**Ellenőrizd:**

| Kérdés, amelyet kaphatsz | Tudsz rá válaszolni? |
|---|---|
| Miért pont ezt a részt tesztelted? | mert itt a legnagyobb a kockázat |
| Honnan tudod, hogy a teszted ér valamit? | elrontottam a programot, és piros lett |
| Mi az, amit nem teszteltél? | őszinte lista, indoklással |
| Mi történik, ha valaki módosítja a programot? | újra futtatja a teszteket, és azonnal látja, elromlott-e valami |

---

## Összefoglalás: az egész jegyzet egy oldalon

| Ha ez a helyzet… | …ezt vedd elő | Hol? |
|---|---|---|
| egy számítás eredményét nézed | `[Fact]`, `Assert.Equal` | 1.2 |
| ugyanaz a szabály sok adattal | `[Theory]`, `[InlineData]` | 2.1 |
| „legalább”, „legfeljebb”, „-tól” | határérték: a határ két oldala | 2.2 |
| több feltétel együtt | döntési tábla | 2.3 |
| tört szám | `Assert.Equal` pontossággal | 2.4 |
| lista vagy szöveg | a megfelelő `Assert`, hogy a piros üzenet segítsen | 3. fejezet |
| hibát kell dobnia | `Assert.Throws`, és utána a változatlan állapot | 4. fejezet |
| minden teszt ugyanúgy kezdődik | konstruktor; takarításhoz `Dispose` | 5.1, 5.3 |
| a számítás az ablakban vagy a `Program.cs` fájlban van | kiszervezés | 6. fejezet |
| dátum, óra, véletlen | kapja meg paraméterként | 7. fejezet |
| fájl | sorokat vagy `TextReader`-t kapjon; ideiglenes mappa | 8.1–8.3 |
| adatbázis | SQLite a memóriában | 8.4 |
| még nincs program | piros, zöld, rendrakás | 9.1 |
| csúnya, de működő kód | rögzítő teszt, azután refaktorálás | 9.4 |
| hibajegy érkezett | regressziós teszt, azután javítás | 10.1 |
| nem tudod, mi maradt ki | kódlefedettség | 10.3 |

És a három szabály, amely mindenhol igaz:

1. **Az elvárt eredmény a szabályból jön,** nem a programból.
2. **Előbb lásd pirosnak.** Rontsd el a programot, és nézd meg, észreveszi-e a teszted.
3. **Egy teszt egy dolgot állít,** és a neve meg is mondja, mit.

## Zöld vagy piros?

**1.** Melyik teszthez milyen fajta illik: egységteszt, integrációs vagy kézi? Indokold!

a) A hűségkártya 1000 pontnál arany fokozatra vált.

b) A mentett fájl ékezetei a következő indításnál is jól látszanak.

c) A „Mentés” gomb 150%-os nagyításnál is kifér az ablakra.

d) A program a 29 napos februárt is jól kezeli.

e) A törölt vevő rendelései is eltűnnek az adatbázisból.

f) Az első használatkor is érthető, hová kell kattintani.

**2.** Igaz vagy hamis? Mindegyikhez írj egy mondat indoklást!

a) Ha minden teszt zöld, a program hibátlan.

b) Ha egy teszt piros, a program hibás.

c) A 100%-os lefedettséghez elég, ha minden metódust meghívok.

d) A teszt akkor is hasznos, ha soha nem talál hibát.

> **Vizsgaszemmel.**
>
> - **A központi vizsgán a tesztelésről is vannak kérdések.** A fogalmakat a Fogalomtárban találod: tudd őket saját szavaiddal és egy példával elmondani.
> - **A csapatmunkában** a tesztek döntik el, hogy a társad módosítása elrontott-e valamit. A `git push` előtt futtasd őket.
> - **A dokumentációt ne az utolsó héten írd.** A tesztterv a munka elején a leghasznosabb, a jegyzőkönyv pedig fél óra, ha a tesztek megvannak.

<!-- pdf-page-break -->

# Fogalomtár

A jegyzet fontosabb fogalmai betűrendben. Az **Angolul** oszlop azt a nevet adja meg, amellyel a dokumentációban és a Visual Studióban találkozol; ha többet akarsz tudni, erre keress rá. A **Hol?** oszlop azt a feladatot vagy fejezetet mutatja, ahol a fogalom először előkerül.

| Fogalom | Angolul | Röviden | Hol? |
|---|---|---|---|
| **áglefedettség** | branch coverage | az elágazások hány százalékát járták be a tesztek | 10.3 |
| **bizonytalan teszt** | flaky test | hol zöld, hol piros, pedig a program nem változott | 5.5 |
| **döntési tábla** | decision table | a feltételek összes párosítása az elvárt eredménnyel | 2.3 |
| **egységteszt** | unit test | egy metódus vagy osztály gyors, önálló tesztje a memóriában | 1.2 |
| **ekvivalenciaosztály** | equivalence class | olyan bemenetek csoportja, amelyeket a program ugyanúgy kezel; elég egyet kipróbálni | 2.1 |
| **ellenőrzés, állítás** | assertion | a teszt sora, amely összeveti az elvárt és a tényleges értéket (`Assert`) | 1.2 |
| **előkészítés, végrehajtás, ellenőrzés** | arrange, act, assert | egy teszt három része | 1.4 |
| **elvárt érték** | expected value | aminek a szabály szerint ki kell jönnie | 1.1 |
| **feljegyző helyettesítő** | spy | helyettesítő, amely megjegyzi, mivel hívták | 7.4 |
| **határérték** | boundary value | két tartomány széle; a legtöbb hiba itt van | 2.2 |
| **helyettesítő** | test double | az igazi függőség helyén álló, előre beállított objektum | 7.1 |
| **hibajegy** | bug report | egy hiba leírása úgy, hogy más is meg tudja ismételni | 10.1 |
| **hibakeresés** | debugging | a hiba okának megkeresése, lépésenkénti futtatással | 10.2 |
| **integrációs teszt** | integration test | több rész vagy a program és a külvilág együttműködésének tesztje | 8.3 |
| **kézi teszt** | manual test | ember által végrehajtott, leírt lépésekből álló teszt | 11.3 |
| **kiszervezés** | extraction | a számítás áthelyezése a felületről külön osztályba | 6.1 |
| **kódlefedettség** | code coverage | a kód hány százalékát futtatták le a tesztek | 10.3 |
| **közös előkészítés** | fixture | több teszt által megosztott, egyszer elkészített állapot (`IClassFixture<T>`) | 5.4 |
| **lefedettségi jelentés** | coverage report | a mérés eredménye fájlban vagy a Visual Studio ablakában | 10.3 |
| **legkisebb bukó példa** | minimal failing example | a legrövidebb bemenet, amelynél a hiba még előjön | 10.2 |
| **memóriabeli adatbázis** | in-memory database | adatbázis, amely csak a teszt idejéig él | 8.4 |
| **mutációs tesztelés** | mutation testing | a program szándékos elrontása: észreveszik-e a tesztek? | 10.&nbsp;fejezet |
| **oda-vissza teszt** | round-trip test | mentés és visszaolvasás után ugyanannak kell lennie | 8.2 |
| **önálló teszt** | isolated test | egyedül és bármilyen sorrendben futtatva is ugyanazt az eredményt adja | 5.5 |
| **paraméterezett teszt** | parameterized test | egy tesztmetódus sok adatsorral (`[Theory]`) | 2.1 |
| **piros, zöld, rendrakás** | red, green, refactor | a tesztvezérelt fejlesztés köre | 9.1 |
| **refaktorálás** | refactoring | a kód szerkezetének javítása úgy, hogy a működése nem változik | 9.4 |
| **regressziós teszt** | regression test | egy már kijavított hibára írt teszt, hogy ne jöhessen vissza | 10.1 |
| **rögzítő teszt** | characterization test | azt írja le, amit a program most csinál; átírás előtt készül | 9.4 |
| **sorlefedettség** | line coverage | a sorok hány százalékát futtatták le a tesztek | 10.3 |
| **súlyosság** | severity | a hiba hatásának mértéke a hibajegyben | 11.2 |
| **takarítás** | teardown | a teszt utáni rendrakás: fájl törlése, kapcsolat bezárása (`Dispose`) | 5.3 |
| **tényleges érték** | actual value | amit a program adott | 1.1 |
| **területi beállítás** | culture | a gép beállítása, amelytől a tizedesjel és a dátum alakja függ | 6.2 |
| **teszteset** | test case | egy bemenet az elvárt eredményével | 1.4 |
| **tesztfuttató** | test runner | megkeresi és lefuttatja a teszteket; a Visual Studióban a *Test Explorer* | 1.2 |
| **tesztjegyzőkönyv** | test report | a teszteredmények dokumentációja | 11.4 |
| **tesztkeretrendszer** | test framework | a tesztek leírásához való könyvtár: xUnit, NUnit, MSTest | 1.2 |
| **tesztlista** | test list | a TDD munkaterve: milyen eseteket kell majd tudnia a programnak | 9.1 |
| **tesztpiramis** | test pyramid | sok egységteszt, kevesebb integrációs, kevés kézi | 8.&nbsp;fejezet |
| **tesztprojekt** | test project | a teszteket tartalmazó külön projekt | 1.2 |
| **tesztterv** | test plan | mit, hogyan és milyen sorrendben tesztelünk | 11.1 |
| **tesztvezérelt fejlesztés** | test-driven development, TDD | előbb a teszt, azután a program | 9.1 |

## A tesztekben használt nyelvi elemek

| Elem | Mire való? | Hol? |
|---|---|---|
| `[Fact]` | egy teszt, adatok nélkül | 1.2 |
| `[Theory]`, `[InlineData]` | egy teszt sok adatsorral | 2.1 |
| `[MemberData]`, `TheoryData` | adatsor listából vagy számításból | 5.2 |
| `[Trait]` | címke a csoportosításhoz és a szűréshez | 8.3 |
| `Assert.Equal` | egyenlőség; törteknél pontossággal | 1.2, 2.4 |
| `Assert.True`, `Assert.False` | igaz vagy hamis állítás | 1.4 |
| `Assert.Contains`, `Assert.StartsWith` | szövegrész, listaelem | 3.1, 3.2 |
| `Assert.Empty`, `Assert.Single` | üres, illetve egyelemű lista | 3.2 |
| `Assert.Null`, `Assert.Same` | nincs objektum; ugyanaz az objektum | 3.3 |
| `Assert.Throws` | a művelet kivételt dob | 4.1 |
| `Assert.Multiple` | több ellenőrzés, mindegyik lefut | 4.3 |
| `IDisposable` | takarítás minden teszt után | 5.3 |
| `IClassFixture<T>` | egyszer elkészített, közös előkészítés | 5.4 |
| `ITestOutputHelper` | kiírás a teszt kimenetére | 5.4 |
| `TimeProvider` | lecserélhető óra | 7.3 |
| `StringReader`, `StringWriter` | fájl helyett szöveg | 8.2 |
