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

> **Brak oryginalnej treści promptu z pokazu w repozytorium (`[DO UZUPEŁNIENIA PRZEZ UCZNIA]`):**
> Przeszukano wszystkie dostępne pliki w repozytorium (`README.md`, `docs/co-mial-robic.md`, `docs/wiadomosc_pl.txt`, `docs/wiadomosc_en.txt`, `okno/*`) oraz historię commitów (`264b27d`..`f52ac57`); nigdzie nie znaleziono oryginalnego promptu z pokazu. Znajdujące się w `docs/` pliki `wiadomosc_pl.txt` i `wiadomosc_en.txt` zawierają późniejszy prompt z Zadania 3.1 („Dokończ minutnik Pomodoro…”), a nie pierwotny prompt z pokazu dotyczący zbudowania aplikacji od zera.
>
> **Do dokładnej analizy potrzebna jest oryginalna treść promptu z pokazu.** Poniżej nie przedstawiono własnej rekonstrukcji jako oryginału ani nie zgadywano liczb. Po wklejeniu oryginalnego promptu z pokazu należy zaklasyfikować każdą jego linię do jednej z trzech kategorii:
> * **CO** – co ma powstać, jakie funkcje ma mieć program.
> * **JAK** – w jakiej technologii ma być napisany, jakich bibliotek używa i gdzie mają znajdować się pliki.
> * **PO CZYM POZNAĆ** – jakie warunki muszą być spełnione, aby uznać zadanie za zakończone.

### Tabela analizy linia po linii (do uzupełnienia po wklejeniu promptu z pokazu)

| Nr linii | Treść linii oryginalnego promptu z pokazu | Kategoria (`CO` / `JAK` / `PO CZYM POZNAĆ`) | Uzasadnienie |
| :-: | :--- | :--- | :--- |
| 1 | *[do uzupełnienia oryginalną linią 1 promptu z pokazu]* | *[CO / JAK / PO CZYM POZNAĆ]* | — |

### Podsumowanie liczbowe

* **Liczba linii CO:** *[do obliczenia po analizie oryginalnego promptu]*
* **Liczba linii JAK:** *[do obliczenia po analizie oryginalnego promptu]*
* **Liczba linii PO CZYM POZNAĆ:** *[do obliczenia po analizie oryginalnego promptu]*
* **Wniosek:** *[do uzupełnienia jednym zdaniem wskazującym, którego rodzaju linii jest najmniej na podstawie powyższych liczb]*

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
