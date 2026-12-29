# Mintaprogramok

A jegyzetben szereplő programok teljes kódja, megjegyzésekkel. A jegyzet darabonként magyarázza őket, és fájlnévvel, sorszámmal hivatkozik ide.

**Hogyan nyisd meg?** Minden mappa önálló: a benne lévő `.slnx` fájlt nyisd meg a Visual Studióban. A teszteket a *Test → Run All Tests* menüpont vagy a mappában kiadott `dotnet test` parancs futtatja. A .NET 10 kell hozzá; a szükséges csomagokat az első fordítás letölti.

**Mi van benne?** Kiindulás, nem megoldás. A tesztprojektben az a teszt áll, amelyet a jegyzet megmutat, vagy az első a feladat listájából. A többit te írod meg: a feladat leírása és az **Ellenőrizd** táblázata együtt megmondja, mikor jó a munkád.

## A feladatok programjai

| Mappa | Feladat | Mi ez? |
|---|---|---|
| [`ch01-2-leap-year`](ch01-2-leap-year/) | 1.1–1.3 | szökőév: ellenőrzés kézzel írt `Check` metódussal és az első `[Fact]` |
| [`ch01-4-library-book`](ch01-4-library-book/) | 1.4 | könyvtári könyv, amelynek állapota van |
| [`ch01-5-suspicious-tests`](ch01-5-suspicious-tests/) | 1.5 | szándékosan hibás könyvosztály négy zöld teszttel |
| [`ch02-1-grades`](ch02-1-grades/) | 2.1–2.2 | témazáró osztályzása |
| [`ch02-3-pool-ticket`](ch02-3-pool-ticket/) | 2.3 | uszodabelépő ára |
| [`ch02-4-converters`](ch02-4-converters/) | 2.4 | mértékegység- és pénzváltó |
| [`ch03-1-texts`](ch03-1-texts/) | 3.1 | szöveget előállító metódusok |
| [`ch03-2-number-tools`](ch03-2-number-tools/) | 3.2 | osztók és prímszámok listája |
| [`ch03-3-library`](ch03-3-library/) | 3.3–3.4 | könyvtár: keresés és a szabad könyvek |
| [`ch04-1-donations`](ch04-1-donations/) | 4.1–4.2 | adomány: hibás adattal nem jöhet létre |
| [`ch04-3-shop`](ch04-3-shop/) | 4.3 | pénztár és készlet |
| [`ch04-4-album-parser`](ch04-4-album-parser/) | 4.4 | zenei album egy CSV-sorból |
| [`ch05-1-basket`](ch05-1-basket/) | 5.1 | bevásárlókosár, közös előkészítéssel |
| [`ch05-2-lessons`](ch05-2-lessons/) | 5.2 | tanórák ütközése, a leghosszabb szünet |
| [`ch05-3-diary`](ch05-3-diary/) | 5.3 | napló szövegfájlban |
| [`ch05-4-word-list`](ch05-4-word-list/) | 5.4 | lassan betöltődő szótár, egyszeri előkészítéssel |
| [`ch05-5-race`](ch05-5-race/) | 5.5 | két teszt, amely zavarja egymást: **együtt futtatva az egyik piros** |
| [`ch06-1-invoice-before`](ch06-1-invoice-before/) | 6.1 | áfás számla ablaka, a kiszervezés előtt (tesztprojekt nélkül) |
| [`ch06-1-invoice`](ch06-1-invoice/) | 6.1 | ugyanez a kiszervezés után |
| [`ch06-2-trip`](ch06-2-trip/) | 6.2 | évfolyamkirándulás: konzolos felület és osztálykönyvtár |
| [`ch06-3-coffee`](ch06-3-coffee/) | 6.3 | kávéautomata: az állapot a könyvtárban van, az ablak csak megmutatja |
| [`ch06-4-test-scores`](ch06-4-test-scores/) | 6.4 | dolgozatpontok: a tesztelt osztály az ablak projektjében maradt |
| [`ch07-1-dice-game`](ch07-1-dice-game/) | 7.1 | kockajáték, a tesztben előre megadott dobásokkal |
| [`ch07-2-library-fees`](ch07-2-library-fees/) | 7.2 | késedelmi díj: a mai nap paraméter |
| [`ch07-3-canteen`](ch07-3-canteen/) | 7.3 | ebédrendelés, a tesztben próbaórával |
| [`ch07-4-reminders`](ch07-4-reminders/) | 7.4 | emlékeztető üzenetek, a tesztben feljegyző küldővel |
| [`ch07-5-lottery`](ch07-5-lottery/) | 7.5 | lottósorsolás: véletlen eredmény ellenőrzése |
| [`ch08-1-board-games`](ch08-1-board-games/) | 8.1–8.3 | társasjátékok: értelmezés, mentés, igazi fájl |
| [`ch08-4-rental-db`](ch08-4-rental-db/) | 8.4 | kölcsönző SQLite-adatbázissal, a tesztben a memóriában |
| [`ch08-5-hiking`](ch08-5-hiking/) | 8.5 | két osztály: külön jók, együtt rosszak |
| [`ch09-1-duration-text`](ch09-1-duration-text/) | 9.1 | időtartam szövege: a tesztvezérelt fejlesztés végállapota, minden teszttel |
| [`ch09-4-copy-shop`](ch09-4-copy-shop/) | 9.4 | szándékosan olvashatatlan fénymásoló-árszámítás, a rendrakáshoz |
| [`ch10-1-work-time`](ch10-1-work-time/) | 10.1 | munkaidő-számolás egy hibajeggyel: **a hibajegy tesztje piros** |
| [`ch10-2-bus-timetable`](ch10-2-bus-timetable/) | 10.2 | menetrendek összefésülése: **a hibajegy tesztje piros** |
| [`ch10-3-irrigation`](ch10-3-irrigation/) | 10.3 | öntözőrendszer, a lefedettség méréséhez |
| [`ch10-4-paint-order`](ch10-4-paint-order/) | 10.4 | festékrendelés: 100% lefedettség, és mégis hibás |

A 6.1, a 6.3 és a 6.4 minta Windows Forms ablakot is tartalmaz, ezért csak Windowson fut.

## Összefoglalások és kérdések

- **`ch01-summary` … `ch10-summary`:** a fejezetek végén álló összefoglalás programja és tesztjei. Mindegyik zöld.
- **`ch01-quiz` … `ch10-quiz`:** a „Zöld vagy piros?” kérdések kódja. Piros tesztek is vannak köztük, ez a feladat része: előbb fejben futtasd őket!

A fejezetvégi „Kapott program” feladatok fájljai a [`given-programs`](../given-programs/) mappában vannak.
