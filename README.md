# 🚀 Space Shooter

Egy klasszikus árkád hangulatú, 2D felülnézetes **Space Shooter** játék C# és WPF (`DrawingContext`) alapokon. Védd meg az űrhajódat a feléd száguldó, procedurálisan generált aszteroidáktól, gyűjtsd a pontokat, és éld túl a kozmikus káoszt![cite: 1, 2]

---

## ✨ Főbb funkciók

* **Sima, akadásmentes renderelés:** Közvetlen `DrawingContext` alapú rajzolás `CompositionTarget.Rendering` ciklusra építve, fixált delta-idő (`dt`) számítással
* **Dinamikus csillagmező:** 110 különböző sebességű, méretű és fényerejű csillagból álló parallax-hatású háttér
* **Procedurális aszteroidák:** Minden egyes aszteroida egyedi, 9–13 csúcsú poligon formát (`StreamGeometry`) és véletlenszerű forgási sebességet kap
* **Teljes menürendszer:** Animált intró képernyő, főmenü, szünet (Pause) menü és Game Over képernyő egyedi, lebegésre (hover) reagáló neon-cián dizájnnal
* **Reszponzív játékmenet:** Átlós mozgásnormalizálás, lövés-visszatöltési idő (cooldown) és HUD kijelző az aktuális életerő és pontszám követésére[cite: 1, 2]

---

## 🎮 Irányítás

| Gomb / Művelet | Funkció |
| :--- | :--- |
| **W / A / S / D** | Űrhajó mozgatása (fel, balra, le, jobbra) |
| **Space (Szóköz)** | Lézerlövedék kilövése |
| **Esc** | Játék szüneteltetése (Pause menü) |
| **Egér / Bármely gomb** | Intró átugrása, navigáció a menükben

---

## ⚙️ Játékmechanika

* **Életerő:** 100 HP-val indulsz; minden aszteroidával való ütközés **20 HP-t** von le
* **Pontozás:** Minden megsemmisített aszteroida **+50 pontot** ér
* **Fegyverzet:** Egyszerre maximum 15 aktív lövedék lehet a képernyőn, `0.2` másodperces tűzgyorsasággal
* **Aszteroidák:** Egyszerre legfeljebb 10 aszteroida tartózkodik a pályán, `1.1` másodperces generálási ütemezéssel[cite: 2]

---

## 🛠️ Technológiák és felépítés

* **Nyelv:** C#
* **Keretrendszer:** .NET / WPF (Windows Presentation Foundation)
* **Főbb osztályok:**
  * `GameCanvas.cs` – A teljes játékciklus, ütközésvizsgálat (AABB és sugáralapú detektálás), beviteli kezelés és a `DrawingContext` alapú grafikai megjelenítés
  * `GameEntities.cs` – Az entitások (`Bullet`, `Asteroid`, `Star`) és a játékállapotok (`GameState`) adatmodelljei[cite: 1, 2]

---

## 🚀 Telepítés és futtatás

1. Klónozd a repót:
   ```bash
   git clone [https://github.com/Hitherteki/UrhajosJatek.git](https://github.com/Hitherteki/UrhajosJatek.git)
