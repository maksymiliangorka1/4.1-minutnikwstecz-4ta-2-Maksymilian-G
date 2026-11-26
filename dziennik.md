# Dziennik pracy i weryfikacji — Zadanie 4.1 „Minutnik wstecz”

## Wpis: Weryfikowalność pięciu zdań „Kiedy ..., to ...” z `docs/co-mial-robic.md`

- **Data wpisu:** 2026-11-26
- **Stan uruchomienia programu w tej sesji:** Wykonano kompilację `dotnet build` (`okno/okno.csproj` — kompilacja zakończona powodzeniem, 0 błędów, 0 ostrzeżeń). **Aplikacja okienkowa Avalonia UI nie była uruchamiana interaktywnie**, dlatego rzeczywiste wyniki testów kliknięć i upływu czasu pozostają oznaczone jako **`do sprawdzenia`** (bez wpisywania fikcyjnych wyników).

### Podsumowanie sprawdzalności (5 zdań z sekcji `C. Po czym poznam`)

Spośród pięciu zdań „Kiedy ..., to ...” **2 z 5** (zdania 1 i 2) można sprawdzić od razu po uruchomieniu programu, natomiast **3 z 5** (zdania 3, 4 oraz pełny zakres zdania 5) nie można sprawdzić od razu, ponieważ wymagają odczekania końca fazy pracy lub całej przerwy (domyślnie 25–30 minut, a po ręcznym skróceniu ok. 1–2 minut) oraz doprowadzenia aplikacji do trybu przerwy i niezerowego licznika cykli (samo uruchomienie i ręczne kliknięcie w oknie pozostaje w tej sesji oznaczone jako **do sprawdzenia**).

1. **Ile z pięciu zdań można sprawdzić bezpośrednio przez samo uruchomienie programu (w stanie domyślnym, bez czekania na pełny cykl lub dodatkowych kroków):** **2 z 5** (oraz podstawowe zatrzymanie czasu w zdaniu 5).
2. **Które zdania można sprawdzić bezpośrednio:**
   - **Zdanie 1:** „Kiedy kliknę przycisk „Start”, to rozpocznie się odliczanie czasu, a treść przycisku zmieni się na „Pauza”.”
   - **Zdanie 2:** „Kiedy kliknę przycisk „Pauza” w trakcie odliczania, to czas przestanie się zmniejszać, a treść przycisku zmieni się na „Start”.”
3. **Których zdań nie można sprawdzić od razu po uruchomieniu (w całości lub w domyślnych ustawieniach):** **3 z 5** — **Zdanie 3**, **Zdanie 4** oraz pełny zakres **Zdania 5**.
4. **Dlaczego nie można ich sprawdzić od razu:**
   - **Zdanie 3** (*przejście z pracy do przerwy przy `00:00`*): domyślny czas pracy wynosi **25 minut** (`WorkDurationInput` ma wartość początkową `25`), więc w konfiguracji startowej wymagałoby to 25 minut oczekiwania. Ponadto analiza kodu (`MainWindow.axaml.cs`, `Timer_Tick`) wskazuje, że po zejściu licznika do `00:00` przez 1 sekundę wyświetlane jest `00:00`, a przejście na „TRYB: PRZERWA” następuje przy kolejnym tyknięciu timera.
   - **Zdanie 4** (*przejście z przerwy do pracy przy `00:00`, zwiększenie licznika cykli o 1 i dopisanie wpisu do historii*): aplikacja zawsze uruchamia się w trybie pracy (`_isWorkPhase = true`) i nie posiada w interfejsie przycisku przełączającego bezpośrednio w tryb przerwy. Aby dotrzeć do końca przerwy, trzeba najpierw przejść całą fazę pracy, a potem całą fazę przerwy (domyślnie 25 + 5 = 30 minut).
   - **Zdanie 5** (*kliknięcie „Reset” zatrzymuje odliczanie, ustawia tryb pracy, zeruje licznik cykli i przywraca zadany czas pracy*): samo zatrzymanie odliczania i powrót do zadanego czasu pracy można sprawdzić od razu po kliknięciu „Start”, natomiast sprawdzenie powrotu z trybu przerwy oraz wyzerowania niezerowego licznika cykli (z wartości ≥ 1 do `0`) nie jest możliwe od razu po uruchomieniu, ponieważ na starcie program jest już w trybie pracy i ma licznik równy `0`.
5. **Jakiego dodatkowego działania lub decyzji wymaga ich sprawdzenie:**
   - **Zdanie 3:** wymaga ręcznego zmniejszenia czasu pracy w kontrolce `WorkDurationInput` do minimalnej dostępnej wartości (`1` minuta) i odczekania ok. 61 sekund (albo decyzji o dodaniu testu jednostkowego dla logiki `Timer_Tick`, bez zmiany działania aplikacji) oraz doprecyzowania, czy 1-sekundowe zatrzymanie na `00:00` spełnia słowo „natychmiast”.
   - **Zdanie 4:** wymaga ręcznego ustawienia obu pól (`WorkDurationInput = 1`, `BreakDurationInput = 1`) i przejścia całego cyklu praca + przerwa (ok. 2 minut oczekiwania) albo wydzielenia logiki odliczania do testu automatycznego.
   - **Zdanie 5:** do pełnego sprawdzenia wymaga najpierw odczekania co najmniej fazy pracy (test resetu z przerwy) lub pełnego cyklu praca + przerwa (test wyzerowania licznika z ≥ 1 na `0`) oraz **decyzji ucznia** w kwestii G7, czy „Reset” ma zerować `_completedCycles`, czy zachowywać ukończone cykle.

---

### Tabela kontrolna pięciu zdań (do uzupełnienia po ręcznym uruchomieniu)

| Nr | Zdanie weryfikacyjne (`docs/co-mial-robic.md`) | Możliwość sprawdzenia od razu | Wymagane działanie / decyzja | Wynik testu po uruchomieniu |
| :-: | :--- | :--- | :--- | :--- |
| 1 | Kiedy kliknę przycisk „Start”, to rozpocznie się odliczanie czasu, a treść przycisku zmieni się na „Pauza”. | Tak — od razu po uruchomieniu | Uruchomić program i kliknąć „Start” | **do sprawdzenia** |
| 2 | Kiedy kliknę przycisk „Pauza” w trakcie odliczania, to czas przestanie się zmniejszać, a treść przycisku zmieni się na „Start”. | Tak — od razu po kliknięciu „Start” | Kliknąć „Start”, potem „Pauza” i obserwować zegar | **do sprawdzenia** |
| 3 | Kiedy czas pracy osiągnie 00:00, to tryb automatycznie zmieni się na „TRYB: PRZERWA”, a minutnik natychmiast rozpocznie odliczanie czasu przerwy. | Nie (domyślnie 25 min oczekiwania) | Ustawić czas pracy na `1` min i odczekać ~61 s; zweryfikować zachowanie w `00:00` | **do sprawdzenia** |
| 4 | Kiedy czas przerwy osiągnie 00:00, to licznik ukończonych cykli zwiększy się o 1, do listy historii zostanie dodany wpis z aktualną godziną i numerem cyklu, a minutnik przejdzie do trybu pracy. | Nie (brak bezpośredniego startu od przerwy; domyślnie 30 min) | Ustawić czas pracy `1` min i przerwy `1` min, przejść pełny cykl (~2 min) | **do sprawdzenia** |
| 5 | Kiedy kliknę przycisk „Reset”, to odliczanie zostanie zatrzymane, tryb zostanie ustawiony na pracę, licznik cykli zostanie zresetowany do 0, a wyświetlany czas powróci do zadanego czasu pracy. | Częściowo (zatrzymanie od razu; powrót z przerwy i zerowanie niezerowego licznika nie od razu) | Przejść co najmniej fazę pracy (lub pełny cykl), kliknąć „Reset”; dodatkowo decyzja ucznia ws. G7 | **do sprawdzenia** |
