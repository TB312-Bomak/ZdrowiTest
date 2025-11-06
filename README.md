# 🩺 ZdrowiTest — Nutrition & Health Assistant

**ZdrowiTest** is a Windows Forms application designed to help users calculate their **BMI**, **BMR**, and **daily calorie needs (TDEE)**.  
It also allows you to manage meals and products, view their nutritional values, and store user data in a local SQL database.

---

## 🚀 Features

- 🧮 **BMI & Calorie Calculator**  
  Calculates BMI, BMR, and daily calorie intake based on user input.

- 🧑‍⚕️ **User Data Management**  
  Saves users’ physical data and activity levels to a local database.

- 🍎 **Food & Dish Selection**  
  Choose from lists of products or dishes with predefined nutritional values.

- 📊 **Nutrition Summary**  
  Tracks total calories, proteins, carbs, and fats consumed.

- 🎨 **Modern UI Styling**  
  Custom green-themed interface with rounded GroupBoxes and buttons.

---

## 🖥️ Technologies Used

- C# (.NET Framework 4.7.2)
- Windows Forms (WinForms)
- Microsoft SQL Server LocalDB
- ADO.NET (for database communication)
- GDI+ for custom drawing (rounded corners, styled UI)

---

## 🗂️ Database Structure

**Database file:**  
```
ZdrowiTest.mdf
```

**Tables:**
- `Users` – stores user data and calculated results  
- `Products` – list of available food products  
- `Dishes` – list of dishes (with calories, protein, carbs, fats)

---

## ⚙️ How to Run the Project

1. Clone or download the repository:
   ```bash
   git clone https://github.com/TB312-Bomak/ZdrowiTest.git
   ```

2. Open the solution in **Visual Studio** (2019 or newer).

3. Build the project (`Ctrl + Shift + B`).

4. Run the application (`F5`).

5. The local database will automatically attach:
   ```
   Data Source=(LocalDB)\MSSQLLocalDB;
   AttachDbFilename=|DataDirectory|\ZdrowiTest.mdf;
   Integrated Security=True;
   ```

---
## 👥 Authors

- [Bomak]
- [Shiemon]

---

## 📄 License

This project is released for educational purposes under the MIT License.

---

### 🌿 “ZdrowiTest – Healthy habits start with knowledge.”

---

# 🇵🇱 ZdrowiTest — Asystent Zdrowia i Odżywiania

**ZdrowiTest** to aplikacja Windows Forms stworzona w języku C#, która pomaga użytkownikom obliczać **BMI**, **BMR** i **dzienne zapotrzebowanie kaloryczne (TDEE)**.  
Umożliwia również wybór dań i produktów z bazy danych, zliczanie składników odżywczych oraz zapisywanie wyników w lokalnej bazie SQL.

---

## 🚀 Funkcjonalności

- 🧮 **Kalkulator BMI i kalorii**  
  Oblicza BMI, BMR i zapotrzebowanie kaloryczne na podstawie danych użytkownika.

- 🧑‍⚕️ **Zarządzanie danymi użytkowników**  
  Zapisuje dane fizyczne oraz poziom aktywności użytkownika w bazie danych.

- 🍎 **Wybór produktów i dań**  
  Umożliwia wybór pozycji z listy dostępnych produktów lub dań.

- 📊 **Podsumowanie wartości odżywczych**  
  Sumuje kalorie, białko, węglowodany i tłuszcze dodanych pozycji.

- 🎨 **Nowoczesny wygląd interfejsu**  
  Zielony, minimalistyczny styl z zaokrąglonymi rogami przycisków i ramek.

---

## 🖥️ Technologie

- C# (.NET Framework 4.7.2)  
- Windows Forms  
- Microsoft SQL Server LocalDB  
- ADO.NET  
- GDI+ (stylizacja interfejsu)

---

## 🗂️ Struktura bazy danych

**Plik bazy danych:**  
```
ZdrowiTest.mdf
```

**Tabele:**
- `Users` – dane użytkowników i wyniki obliczeń  
- `Products` – lista produktów z wartościami odżywczymi  
- `Dishes` – lista dań z makroskładnikami  

---

## ⚙️ Jak uruchomić projekt

1. Sklonuj lub pobierz repozytorium:
   ```bash
   git clone https://github.com/TB312-Bomak/ZdrowiTest.git
   ```

2. Otwórz projekt w **Visual Studio** (wersja 2019 lub nowsza).

3. Zbuduj projekt (`Ctrl + Shift + B`).

4. Uruchom aplikację (`F5`).

5. Baza danych zostanie automatycznie podłączona dzięki połączeniu:
   ```
   Data Source=(LocalDB)\MSSQLLocalDB;
   AttachDbFilename=|DataDirectory|\ZdrowiTest.mdf;
   Integrated Security=True;
   ```

---
## 👥 Autorzy

- [Bomak]  
- [Shiemon]

---

## 📄 Licencja

Projekt opracowany w celach edukacyjnych na licencji **MIT**.

---

### 🌿 „ZdrowiTest – zdrowe nawyki zaczynają się od wiedzy.”
