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

> **Status:** **[DO UZUPEŁNIENIA PRZEZ UCZNIA]**
> W plikach repozytorium (`README.md`, `docs/wiadomosc_pl.txt`, `docs/wiadomosc_en.txt`, kod źródłowy w `okno/`) ani w historii commitów na GitHubie nie znaleziono treści siedmiu pierwotnych zasad z lekcji. Zgodnie z zasadą rzetelności nie odtwarzano treści siedmiu zasad z pamięci ani nie zgadywano ich brzmienia. Po sprawdzeniu materiałów z lekcji uzupełnij poniższe cztery punkty i zapisz zmianę jako osobny commit.

1. **Ile z siedmiu zasad udało się odtworzyć:** `[DO UZUPEŁNIENIA PRZEZ UCZNIA: np. X z 7]`
2. **Które zasady udało się odtworzyć:**
   - `[DO UZUPEŁNIENIA PRZEZ UCZNIA: wskaż konkretne zasady z listy 7 zasad z lekcji, które pokrywają się z punktami z sekcji A–C]`
3. **Których zasad nie udało się odtworzyć:**
   - `[DO UZUPEŁNIENIA PRZEZ UCZNIA: wskaż konkretne zasady z listy 7 zasad z lekcji, których nie uwzględniono w pierwszej wersji z pamięci]`
4. **Co program robi w sytuacji, której żadna z siedmiu zasad nie opisywała:**
   - `[DO UZUPEŁNIENIA PRZEZ UCZNIA po porównaniu z listą 7 zasad — kandydaci zaobserwowani w kodzie MainWindow.axaml.cs / MainWindow.axaml (do weryfikacji względem treści lekcji): np. zerowanie licznika _completedCycles przy naciśnięciu Reset (również w trakcie przerwy) przy jednoczesnym zachowaniu listy _history, brak dźwięku i powiadomień systemowych, zachowanie przy wpisaniu wartości ułamkowej w NumericUpDown, brak blokady zmiany długości faz w trakcie odliczania]`


