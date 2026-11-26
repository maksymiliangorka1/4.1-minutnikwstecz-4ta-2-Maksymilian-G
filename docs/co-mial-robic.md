# Specyfikacja aplikacji Minutnik Pomodoro (z pamięci / inżynierii wstecznej)

Dokument sporządzony na podstawie analizy działania i kodu istniejącej aplikacji Avalonia UI przed porównaniem z siedmioma pierwotnymi zasadami z lekcji.

---

## A. Co robi

1. Program pozwala użytkownikowi uruchomić odliczanie czasu pracy lub przerwy za pomocą przycisku „Start”.
2. Program pozwala wstrzymać aktywne odliczanie czasu w dowolnym momencie za pomocą przycisku „Pauza”.
3. Program wyświetla pozostały czas bieżącej fazy w formacie MM:SS (minuty i sekundy) na dużym wyświetlaczu cyfrowym.
4. Program prezentuje wizualny pasek postępu (ProgressBar), odzwierciedlający upływ czasu w aktualnie trwającej fazie.
5. Program umożliwia konfigurację czasu trwania fazy pracy w minutach (domyślnie 25 minut, zakres 1–180) za pomocą kontrolki numerycznej.
6. Program umożliwia konfigurację czasu trwania fazy przerwy w minutach (domyślnie 5 minut, zakres 1–60) za pomocą kontrolki numerycznej.
7. Program automatycznie przełącza się w tryb przerwy po dojściu odliczania czasu pracy do 00:00 i kontynuuje odliczanie bez zatrzymywania zegara.
8. Program automatycznie przełącza się w tryb pracy po dojściu odliczania czasu przerwy do 00:00 i kontynuuje odliczanie kolejnego cyklu.
9. Program zlicza ukończone pełne cykle Pomodoro (zwiększając licznik o 1 po zakończeniu każdej przerwy) i wyświetla ich sumę na kafelku „UKOŃCZONE CYKLE”.
10. Program rejestruje historię ukończonych cykli na liście w interfejsie użytkownika, dodając wpis w formacie „HH:mm — cykl X” po zakończeniu każdej przerwy.
11. Program wizualnie sygnalizuje aktualny tryb za pomocą etykiety tekstowej („TRYB: PRACA” / „TRYB: PRZERWA”), kolorowej kropki statusu oraz dynamicznej zmiany barw interfejsu (odcienie różu i czerwieni dla pracy, zieleni dla przerwy).
12. Program wyświetla komunikat tekstowy na dole okna, informujący o aktualnym stanie minutnika (np. gotowość do startu, trwanie pracy, wstrzymanie, zmiana fazy).
13. Program pozwala zresetować stan minutnika za pomocą przycisku „Reset”, co zatrzymuje odliczanie, przywraca tryb pracy, ustawia czas na wartość początkową i zeruje licznik ukończonych cykli.

---

## B. Czego nie robi

1. Program nie odtwarza żadnych sygnałów dźwiękowych ani alarmów po zakończeniu fazy pracy lub przerwy.
2. Program nie wysyła powiadomień systemowych (dymków powiadomień ani powiadomień toast systemu operacyjnego).
3. Program nie zapisuje historii ukończonych cykli do trwałego pliku na dysku ani do bazy danych (historia znika po zamknięciu okna programu).
4. Program nie pozwala na ręczne edytowanie, usuwanie pojedynczych wpisów ani czyszczenie listy historii z poziomu interfejsu.
5. Program nie czyści listy historii ukończonych cykli po naciśnięciu przycisku „Reset” (zeruje jedynie licznik na kafelku).
6. Program nie pozwala na ustawianie ułamkowych wartości minut (obsługuje wyłącznie pełne minuty całkowite).
7. Program nie minimalizuje się do zasobnika systemowego (system tray).
8. Program nie obsługuje mechanizmu długich przerw (tzw. Long Break) po ukończeniu określonej liczby standardowych cykli Pomodoro.

---

## C. Po czym poznam

1. Kiedy kliknę przycisk „Start”, to rozpocznie się odliczanie czasu, a treść przycisku zmieni się na „Pauza”.
2. Kiedy kliknę przycisk „Pauza” w trakcie odliczania, to czas przestanie się zmniejszać, a treść przycisku zmieni się na „Start”.
3. Kiedy czas pracy osiągnie 00:00, to tryb automatycznie zmieni się na „TRYB: PRZERWA”, a minutnik natychmiast rozpocznie odliczanie czasu przerwy.
4. Kiedy czas przerwy osiągnie 00:00, to licznik ukończonych cykli zwiększy się o 1, do listy historii zostanie dodany wpis z aktualną godziną i numerem cyklu, a minutnik przejdzie do trybu pracy.
5. Kiedy kliknę przycisk „Reset”, to odliczanie zostanie zatrzymane, tryb zostanie ustawiony na pracę, licznik cykli zostanie zresetowany do 0, a wyświetlany czas powróci do zadanego czasu pracy.

---

## D. Do ustalenia

1. **Zachowanie licznika cykli po resecie w trakcie przerwy**: Obecnie wciśnięcie „Reset” podczas trwania przerwy natychmiast zeruje licznik ukończonych cykli do 0, mimo że sesja pracy została wcześniej ukończona. Należy ustalić, czy licznik powinien się zerować, zachowywać ukończone cykle, czy zachowywać poprzednią sesję.
2. **Spójność resetu z listą historii**: Przycisk „Reset” zeruje licznik `CyclesDisplay`, lecz pozostawia nienaruszoną listę `HistoryList`. Należy ustalić, czy pełny reset powinien czyścić również listę historii, czy lista ma być trwała przez cały czas działania procesu.
3. **Brak powiadomień dźwiękowych i systemowych**: Użytkownik nie otrzymuje żadnego sygnału poza wizualnym o upływie czasu. Należy ustalić, czy aplikacja powinna wydawać dźwięk systemowy lub korzystać z powiadomień systemu Windows.
4. **Modyfikacja długości faz w trakcie odliczania**: Zmiana wartości w polach `NumericUpDown` podczas aktywnego odliczania nie wpływa na bieżący czas fazy, lecz dopiero na kolejny cykl. Należy ustalić, czy pola te powinny być blokowane (IsEnabled=false) w trakcie biegu timera, czy też powinny dynamicznie przeliczać pozostały czas.
5. **Długie przerwy (Long Break)**: W klasycznej technice Pomodoro co 4 cykle występuje dłuższa przerwa (np. 15–30 minut). W obecnej aplikacji każda przerwa ma tę samą długość. Do ustalenia pozostaje, czy taka funkcjonalność jest wymagana.

---

## Dopisek po porównaniu z siedmioma zasadami z lekcji

Porównanie wykonano względem siedmiu wymagań funkcjonalnych (7 zasad) z promptu pokazowego z lekcji:

1. **Ile z siedmiu zasad udało się odtworzyć:** **7 z 7** (wszystkie siedem wymagań funkcjonalnych zostało ujętych w sekcjach A i C pierwszej wersji opisu, z istotną różnicą interpretacyjną przy zasadzie 7).
2. **Które zasady udało się odtworzyć:**
   - **Zasada 1** (*„Program powinien umożliwiać uruchomienie minutnika pracy.”*) → sekcja A.1 oraz C.1.
   - **Zasada 2** (*„Domyślny czas pracy powinien wynosić 25 minut.”*) → sekcja A.5.
   - **Zasada 3** (*„Po zakończeniu czasu pracy program powinien automatycznie rozpocząć przerwę.”*) → sekcja A.7 oraz C.3.
   - **Zasada 4** (*„Program powinien umożliwiać zatrzymanie i wznowienie odliczania.”*) → sekcja A.1, A.2 oraz C.1, C.2.
   - **Zasada 5** (*„Program powinien umożliwiać zresetowanie minutnika.”*) → sekcja A.13 oraz C.5.
   - **Zasada 6** (*„Program powinien wyświetlać aktualny czas pozostały do końca odliczania.”*) → sekcja A.3.
   - **Zasada 7** (*„Program powinien pokazywać liczbę ukończonych cykli pracy.”*) → sekcja A.9 oraz C.4 *(uwaga: prompt mówił o „cyklach pracy”, natomiast aplikacja i sekcja A.9 naliczają ukończony cykl dopiero po zakończeniu przerwy)*.
3. **Których zasad nie udało się odtworzyć:**
   - **0 z 7** — żadna z siedmiu zasad nie została całkowicie pominięta w opisie A–C; jedynie przy zasadzie 7 opis odzwierciedlał faktyczne działanie kodu (zliczanie po przerwie) zamiast dosłownego sformułowania o ukończonych cyklach pracy.
4. **Co program robi w sytuacji, której żadna z siedmiu zasad nie opisywała:**
   - **Długość przerwy i zakresy pól liczbowych:** ustawia domyślnie 5 minut przerwy (zakres 1–60) oraz zakres czasu pracy 1–180 minut i pozwala edytować oba czasy w `NumericUpDown` (wpis ułamkowy z przecinkiem zaokrągla wizualnie, a w logice ucina część ułamkową przez rzutowanie na `int`; wartość z kropką w kulturze `pl-PL` odrzuca).
   - **Automatyczne przejście po przerwie:** po zakończeniu przerwy automatycznie uruchamia kolejną fazę pracy bez zatrzymywania timera.
   - **Moment naliczenia cyklu i zachowanie Resetu w środku przerwy:** zwiększa `_completedCycles` dopiero po zakończeniu pełnej przerwy, a naciśnięcie „Reset” (także w trakcie przerwy) bezwarunkowo zeruje `_completedCycles = 0`, pozostawiając bez zmian listę `_history` (co zostało szerzej opisane w `README.md`).
   - **Elementy interfejsu i brakujące powiadomienia:** wyświetla pasek postępu (`PhaseProgressBar`), etykietę i kropkę trybu ze zmianą palety barw (czerwień/róż dla pracy, zieleń dla przerwy), komunikaty tekstowe na dole okna oraz listę historii cykli (`HistoryList`, dodaną ręcznie w Zadaniu 3.1); nie odtwarza dźwięku, nie wysyła powiadomień systemowych, nie zapisuje danych na dysk i nie obsługuje długich przerw.


