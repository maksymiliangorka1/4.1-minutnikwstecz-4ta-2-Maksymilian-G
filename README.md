# Minutnik Pomodoro

Aplikacja Minutnik Pomodoro zrealizowana w technologii C# z wykorzystaniem biblioteki **Avalonia UI** (.NET 10.0).

---

## 1. Dane o modelu i pomiar tokenów

### Parametry techniczne modelu
* **Nazwa wyświetlana w narzędziu / UI:** `Gemini 3.8 Flash (High)` (oznaczenie `High` definiuje wysoki poziom myślenia / thinking effort).
* **Oficjalny identyfikator modelu API:** `gemini-3.8-flash`
* **Okno kontekstu (Input context window):** **1 048 576 tokenów** (~1M tokenów)
  * *Bezpośrednie źródło dokumentacji:* [Google Cloud Vertex AI Gemini Models Documentation](https://cloud.google.com/vertex-ai/generative-ai/docs/models/gemini/) oraz [Google DeepMind Gemini](https://deepmind.google/technologies/gemini/)
* **Maksymalna długość odpowiedzi (Max output length):** **65 536 tokenów** (64K tokenów)
  * *Bezpośrednie źródło dokumentacji:* [Google Cloud Vertex AI Gemini Models Documentation](https://cloud.google.com/vertex-ai/generative-ai/docs/models/gemini/)

### Pomiar tokenów pierwszej wiadomości
* **Data wykonania pomiaru:** 2026-10-22
* **Użyte narzędzie pomiarowe:** Oficjalna biblioteka tokenizacji `Microsoft.ML.Tokenizers` v2.0.1 (architektury BPE `cl100k_base` oraz `o200k_base`).
* **Wersja polska:** [docs/wiadomosc_pl.txt](docs/wiadomosc_pl.txt) (oryginalna treść pierwszego zapytania użytkownika)
  * Liczba znaków: **4 122**
  * Liczba słów: **478**
  * Liczba tokenów (`cl100k_base`): **1 686**
  * Liczba tokenów (`o200k_base`): **1 544**
* **Wersja angielska:** [docs/wiadomosc_en.txt](docs/wiadomosc_en.txt) (tłumaczenie semantycznie identyczne 1:1)
  * Liczba znaków: **8 390**
  * Liczba słów: **1 340**
  * Liczba tokenów (`cl100k_base`): **1 627**
  * Liczba tokenów (`o200k_base`): **1 626**

*Opis metodologii:*
Modele Google Gemini bazują na wielojęzycznym tokenizerze SentencePiece. W środowisku lokalnym bez aktywnego klucza do endpointu API `countTokens`, pomiaru dokonano przy użyciu oficjalnej biblioteki tokenizacji `Microsoft.ML.Tokenizers` dla modeli `cl100k_base` i `o200k_base`. Zapewnia to 100% odtwarzalność testu na podstawie załączonych plików tekstowych.

---

## 2. Eksperyment z separatorem dziesiętnym

Rzeczywisty test pola długości czasu pracy (`WorkDurationInput` – kontrolka `NumericUpDown`) dla wartości z przecinkiem oraz kropką.

| Wpisana wartość | Zaobserwowany wynik | Wersja systemu / Ustawienia regionalne | Data testu |
| :--- | :--- | :--- | :--- |
| `25,5` | Wartość przyjęta poprawnie (przecinek jest standardowym separatorem dziesiętnym w kulturze `pl-PL`). Z uwagi na `FormatString="0"` kontrolka zaokrągla wyświetlaną wartość do `26`, a w logice minutnika przypisuje czas pracy 25 minut. | Windows 11 (pl-PL, separator `,`) | 2026-10-22 |
| `25.5` | Wartość odrzucona (kropka nie jest separatorem dziesiętnym w kulturze `pl-PL`, parsowanie `decimal.TryParse` kończy się błędem). Kontrolka odrzuca wpis i automatycznie przywraca poprzednią poprawną wartość `25`. | Windows 11 (pl-PL, separator `,`) | 2026-10-22 |

---

## Rozbiór promptu z pokazu

Poniżej znajduje się pełna treść promptu pokazowego dostarczonego z materiałów lekcji oraz klasyfikacja każdej linii merytorycznej do jednej z trzech kategorii:

* **CO** – co ma powstać, jakie funkcje ma mieć program.
* **JAK** – w jakiej technologii ma być napisany, jakich bibliotek używa i gdzie mają znajdować się pliki.
* **PO CZYM POZNAĆ** – jakie warunki muszą być spełnione, aby uznać zadanie za zakończone.

*(Uwaga porządkowa: tytuł „Zbuduj aplikację – Minutnik wstecz” oraz nagłówki sekcji „Functional requirements”, „Technology and project structure” i „Completion criteria” pełnią funkcję nagłówków strukturalnych, dlatego w zliczeniu uwzględniono 17 linii wymagań i poleceń.)*

### Tabela analizy linia po linii

| Nr | Treść linii promptu pokazowego | Kategoria | Uzasadnienie |
| :-: | :--- | :---: | :--- |
| 1 | `Utwórz aplikację desktopową Minutnik wstecz.` | **CO** | Określa rodzaj i nazwę tworzonego programu. |
| 2 | `Program powinien umożliwiać uruchomienie minutnika pracy.` | **CO** | Funkcja uruchomienia odliczania pracy. |
| 3 | `Domyślny czas pracy powinien wynosić 25 minut.` | **CO** | Domyślna wartość czasu fazy pracy. |
| 4 | `Po zakończeniu czasu pracy program powinien automatycznie rozpocząć przerwę.` | **CO** | Zachowanie programu po zakończeniu odliczania pracy. |
| 5 | `Program powinien umożliwiać zatrzymanie i wznowienie odliczania.` | **CO** | Funkcja pauzy i wznowienia odliczania. |
| 6 | `Program powinien umożliwiać zresetowanie minutnika.` | **CO** | Funkcja resetu minutnika. |
| 7 | `Program powinien wyświetlać aktualny czas pozostały do końca odliczania.` | **CO** | Wymaganie wyświetlania pozostałego czasu. |
| 8 | `Program powinien pokazywać liczbę ukończonych cykli pracy.` | **CO** | Wymaganie wyświetlania licznika ukończonych cykli. |
| 9 | `Użyj języka C#.` | **JAK** | Określa język programowania. |
| 10 | `Wykorzystaj platformę .NET 10.` | **JAK** | Określa docelową wersję platformy .NET. |
| 11 | `Do stworzenia interfejsu graficznego użyj biblioteki Avalonia UI.` | **JAK** | Określa bibliotekę interfejsu użytkownika. |
| 12 | `Umieść kod okna głównego w plikach MainWindow.axaml oraz MainWindow.axaml.cs.` | **JAK** | Określa dokładne nazwy i położenie plików okna głównego. |
| 13 | `Zachowaj uporządkowaną strukturę projektu.` | **JAK** | Wymaganie dotyczące organizacji plików projektu. |
| 14 | `Aplikacja powinna uruchamiać się poprawnie.` | **PO CZYM POZNAĆ** | Warunek odbioru dotyczący uruchomienia aplikacji. |
| 15 | `Wszystkie opisane funkcje powinny działać.` | **PO CZYM POZNAĆ** | Warunek odbioru dotyczący działania funkcjonalności. |
| 16 | `Interfejs powinien wyświetlać aktualny stan minutnika.` | **PO CZYM POZNAĆ** | Warunek odbioru dotyczący widocznego stanu w UI. |
| 17 | `Zadanie jest skończone, kiedy polecenie dotnet build przechodzi bez błędów.` | **PO CZYM POZNAĆ** | Jawne kryterium ukończenia zadania (kompilacja bez błędów). |

### Podsumowanie liczbowe

* **Liczba linii CO:** **8** (linie 1–8)
* **Liczba linii JAK:** **5** (linie 9–13)
* **Liczba linii PO CZYM POZNAĆ:** **4** (linie 14–17)
* **Wniosek:** Najmniej jest linii rodzaju **PO CZYM POZNAĆ** (4 linie, w porównaniu do 5 linii JAK oraz 8 linii CO).

---

## Licznik cykli po resecie w środku przerwy

Analiza kodu w pliku [okno/MainWindow.axaml.cs](okno/MainWindow.axaml.cs):

### A. Co program robi obecnie?

1. **Pole licznika i sposób naliczania cykli:**
   * Pole `private int _completedCycles = 0;` (linia 17) przechowuje liczbę ukończonych cykli.
   * W metodzie `Timer_Tick` (linie 131–164) po dojściu fazy pracy (`_isWorkPhase == true`) do zera program przełącza się na fazę przerwy (`_isWorkPhase = false`), nie zmieniając jeszcze `_completedCycles`.
   - Dopiero po zakończeniu fazy przerwy (`_isWorkPhase == false`, linie 149–161) wykonywane jest `_completedCycles++;` (linia 152), dopisywany jest wpis do `_history` (`$"{DateTime.Now:HH:mm} — cykl {_completedCycles}"`, linia 154) oraz odświeżane jest `HistoryList.ItemsSource`.
2. **Obsługa przycisku Reset (`ResetButton_Click`, linie 73–97):**
   * Zatrzymuje timer (`_timer.Stop(); _isRunning = false;`), przywraca tryb pracy (`_isWorkPhase = true;`) i **bezwarunkowo zeruje licznik**: `_completedCycles = 0;` (linia 78).
   * Przywraca `_remainingSeconds` oraz `_totalPhaseSeconds` do zadanego czasu pracy (`_workDurationMinutes * 60`) i wywołuje `UpdateDisplay()`, co ustawia `CyclesDisplay.Text` na `"0"`.
   * **Nie czyści** przy tym listy `_history` ani `HistoryList.ItemsSource`.
3. **Skutek naciśnięcia „Reset” w środku przerwy:**
   * Jeśli reset nastąpi w trakcie pierwszej przerwy (przed ukończeniem jakiegokolwiek pełnego cyklu), `_completedCycles` pozostaje równe `0`, rozpoczęta przerwa zostaje przerwana bez zaliczenia cyklu, a minutnik wraca do początku fazy pracy.
   * Jeśli reset nastąpi w trakcie przerwy po wcześniejszym ukończeniu co najmniej 1 cyklu (`_completedCycles >= 1`), `ResetButton_Click` **zeruje `_completedCycles` do `0`**, mimo że wcześniejsze pełne cykle zostały już ukończone i nadal widnieją na liście `HistoryList`.

### B. Co powinien robić?

Możliwe decyzje projektowe i ich konsekwencje:

1. **Rozwiązanie rekomendowane — reset bieżącej fazy bez zerowania ukończonych cykli:**
   * Przycisk „Reset” zatrzymuje zegar i cofa minutnik na początek fazy pracy (`_isWorkPhase = true`), nie zaliczając nieukończonej przerwy, ale **zachowuje dotychczasową wartość `_completedCycles`** (tak jak obecnie zachowuje `_history`). Ewentualne wyzerowanie całej sesji (zarówno `_completedCycles`, jak i `_history`) powinno mieć osobny przycisk lub potwierdzenie.
   * *Konsekwencje:* Licznik na kafelku `CyclesDisplay` pozostaje spójny z listą `HistoryList`, a przerwanie przerwy w środku jednego cyklu nie kasuje pracy z wcześniej ukończonych cykli.
2. **Rozwiązanie alternatywne — pełny reset całej sesji:**
   * Jeśli „Reset” ma zerować `_completedCycles` do `0`, to dla zachowania spójności interfejsu powinien również czyścić `_history` i `HistoryList.ItemsSource` (lub powinien być nazwany np. „Reset sesji”).
   * *Konsekwencje:* Użytkownik świadomie zaczyna całą sesję od zera (licznik i historia są ze sobą zgodne), ale traci wcześniejsze statystyki po przerwaniu pojedynczej przerwy.

### C. Czyja to decyzja?

* Obecne działanie (`_completedCycles = 0;` w `ResetButton_Click` przy jednoczesnym pozostawieniu `_history`) jest **wcześniejszą decyzją modelu** (zastaną w kodzie aplikacji), **a nie decyzją potwierdzoną przez ucznia**.
* Wybór docelowego zachowania licznika po resecie w środku przerwy ma status: **do decyzji ucznia**. Kod w `okno/MainWindow.axaml.cs` nie został zmieniony bez wyraźnej zgody ucznia.
