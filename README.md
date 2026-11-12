# Shift Scheduler

Aplikacja desktopowa wspomagająca zarządzanie zespołem, zbieranie dyspozycyjności pracowników oraz automatyczne układanie grafików pracy. Projekt zrealizowany w ramach przedmiotu **Programowanie Obiektowe** przy użyciu języka **C#** oraz frameworka **WinUI 3** zgodnie ze wzorcem architektonicznym **MVVM**.

---

## Główne funkcjonalności

Aplikacja posiada system ról, który dynamicznie dostosowuje interfejs użytkownika w zależności od tego, kto jest aktualnie zalogowany:

### Panel Kierownika (`UserRole.Manager`)
* **Zarządzanie działami (Grupami):** Tworzenie i usuwanie działów w firmie. Usunięcie działu automatycznie zabezpiecza przypisanych do niego pracowników, przenosząc ich do działu `"Domyślny"`.
* **Zarządzanie pracownikami:** Dodawanie nowych członków zespołu wraz z określeniem wymiaru etatu (`FTE` – np. `1.0`, `0.5`) oraz automatycznym przeliczaniem maksymalnego limitu godzin pracy.
* **Automatyczny generator grafiku:** Tworzenie harmonogramu dla wybranego działu i zakresu dat z uwzględnieniem wymaganej liczby osób na zmianie (`8:00–16:00`), wymiaru etatu oraz deklarowanej dostępności pracowników. System wykrywa braki kadrowe i sygnalizuje je w podglądzie (`"Brak Pracownika!"`).
* **Eksport do Excela (CSV):** Generowanie czytelnego pliku `.csv` na pulpicie użytkownika (z separatorem `;` oraz kodowaniem `UTF-8 BOM` zapewniającym poprawne wyświetlanie polskich znaków w programie Microsoft Excel).

### Panel Pracownika (`UserRole.Employee`)
* **Zgłaszanie dostępności:** Wprowadzanie dyspozycyjności dla pojedynczych dni lub całych przedziałów dat wraz z określeniem godzin pracy (z automatyczną walidacją zakresu dat oraz nadpisywaniem wcześniejszych wpisów).
* **Przegląd dyspozycyjności:** Filtrowanie i podgląd własnych zgłoszeń w podziale na poszczególne miesiące w roku oraz możliwość usuwania pojedynczych wpisów.

---

## Technologie i architektura

* **Język:** C# (.NET)
* **Interfejs użytkownika (UI):** WinUI 3 (Windows App SDK)
* **Wzorzec projektowy:** MVVM (*Model-View-ViewModel*) z wykorzystaniem `ObservableCollection`, `INotifyPropertyChanged` oraz `RelayCommand`
* **Trwałość danych:** Lokalny zapis i odczyt danych z plików (obsługiwany przez warstwę `DataService`)

### Struktura projektu
* `Models/` – encje domenowe (`Employee`, `Availability`, `Group`, `UserRole`, `ScheduleConfig`).
* `ViewModels/` – logika prezentacji i powiązania z widokiem (`MainViewModel`, `ViewModelBase`, `DailySchedule`).
* `Services/` – logika biznesowa oraz warstwa dostępu do danych (`ScheduleService`, `DataService`).
* `Helpers/` – klasy pomocnicze, m.in. obsługa komend (`RelayCommand`).

---

## Wykorzystanie narzędzi AI w procesie wytwórczym

Podczas tworzenia aplikacji wykorzystano narzędzia oparte na sztucznej inteligencji jako wsparcie inżynieryjne w następujących obszarach:

* **Debugowanie (Debugging):** Analiza błędów kompilacji oraz wyjątków w czasie wykonywania programu, w tym rozwiązywanie problemów z odświeżaniem widoku przy modyfikacji kolekcji `ObservableCollection`, zarządzaniem stanem zaznaczonych elementów podczas usuwania grup oraz zabezpieczaniem przypadków brzegowych (np. walidacja odwróconych przedziałów dat czy ochrona konta głównego kierownika).
* **Troubleshooting (Rozwiązywanie problemów technicznych):** Diagnostyka problemów z powiązaniami danych (`Data Binding`) w środowisku WinUI 3, eliminacja zawieszania się interfejsu przy zmianie aktywnego użytkownika lub działu oraz dostosowanie generatora plików CSV do specyfiki polskiej wersji programu Microsoft Excel (zastosowanie średnika jako separatora kolumn oraz kodowania `UTF-8 BOM` dla polskich znaków diakrytycznych).
* **Formatowanie i refaktoryzacja kodu:** Uporządkowanie struktury rozbudowanych klas (w szczególności `MainViewModel`), podział kodu na przejrzyste sekcje funkcjonalne, ujednolicenie nazewnictwa, poprawa czytelności komentarzy oraz przygotowanie dokumentacji technicznej repozytorium.

---

## Uruchomienie projektu

### Wymagania wstępne
* System operacyjny **Windows 10** (wersja 1809 lub nowsza) lub **Windows 11**
* **Visual Studio 2022** z zainstalowanym pakietem roboczym:
  * *Programowanie aplikacji klasycznych dla platformy .NET* (`.NET Desktop Development`)
  * *Tworzenie aplikacji przy użyciu zestawu Windows App SDK* (`WinUI`)
