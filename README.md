# 🚀 Space Shooter

Egy klasszikus árkád hangulatú, 2D felülnézetes **Space Shooter** játék C# és WPF (`DrawingContext`) alapokon. Védd meg az űrhajódat a feléd száguldó, procedurálisan generált aszteroidáktól, gyűjtsd a pontokat, és éld túl a kozmikus káoszt!

---

## 👥 Munkamegosztás

* **Bálint Vince**
  * Vizuális megjelenés és kinézet kialakítása
  * Űrhajóval kapcsolatos elemek (megjelenítés, mozgás és fegyverrendszer)
* **Rezák Kevin**
  * Aszteroidák (generálás, mozgás, forgás és ütközéslogika)
  * A játék többi fontos rendszerének és mechanikájának megvalósítása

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
* **Aszteroidák:** Egyszerre legfeljebb 10 aszteroida tartózkodik a pályán, `1.1` másodperces generálási ütemezéssel

---

## 🛠️ Technológiák és felépítés

* **Nyelv:** C#
* **Keretrendszer:** .NET / WPF (Windows Presentation Foundation)
* **Főbb osztályok:**
  * `GameCanvas.cs` – A teljes játékciklus, ütközésvizsgálat, beviteli kezelés és a `DrawingContext` alapú grafikai megjelenítés
  * `GameEntities.cs` – Az entitások (`Bullet`, `Asteroid`, `Star`) és a játékállapotok (`GameState`) adatmodelljei

---

## 🚀 Telepítés és futtatás

1. Klónozd a repót:
   ```bash
   git clone [https://github.com/Hitherteki/UrhajosJatek.git](https://github.com/Hitherteki/UrhajosJatek.git)
