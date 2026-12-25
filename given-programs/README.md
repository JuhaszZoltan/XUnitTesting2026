# Kapott programok

A fejezetvégi „Kapott program” feladatok fájljai. Hogy mi a dolgod velük, azt a jegyzet megfelelő fejezete írja le; a szabály a legtöbb fájl elején is ott áll.

| Mappa | Fejezet | Mit kapsz? |
|---|---|---|
| `ch01-stock-item` | 01 – raktári termék | program és tesztek |
| `ch02-membership-fee` | 02 – könyvtári tagdíj | program és néhány teszt |
| `ch03-shopping-list` | 03 – bevásárlólista | program |
| `ch04-swim-pass` | 04 – uszodabérlet | program |
| `ch05-jukebox` | 05 – zenegép | program és tesztek |
| `ch06-laundry` | 06 – mosószalon | Windows Forms ablak (`FrmLaundry`) |
| `ch07-lucky-wheel` | 07 – szerencsekerék | program |
| `ch08-weather-station` | 08 – meteorológiai állomás | program és a `weather.csv` adatfájl |
| `ch09-gift-card` | 09 – ajándékkártya | csak a tesztek; a programot te írod meg |
| `ch10-loyalty-card` | 10 – hűségkártya | program; a hibajegyek a jegyzetben vannak |
| `ch11-game-club` | 11 – társasjáték-klub | teljes megoldás (`GameClub.slnx`) és a követelmények (`requirements.md`) |

- Az osztályokat (`StockItem.cs`, `MembershipFee.cs`…) másold a saját projektedbe, a `…Tests.cs` fájlokat a tesztprojektedbe. A mosószalon két `FrmLaundry` fájlja egy Windows Forms projektbe való.
- A tesztprojekt csak akkor fordul le, ha hivatkozik a program projektjére: *Add → Project Reference…* (1.2 feladat).
- A programokban szándékos hibák vannak, ezeket kell megtalálnod. Kivétel a zenegép: ott a program jó, és a tesztek rosszak.
