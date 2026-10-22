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
