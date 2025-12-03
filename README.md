# Część I. Aplikacja konsolowa
### Napisz program implementujący logikę gry w kości. Do gry
### stosowane są sześcienne kostki z oczkami od 1 do 6. Działanie
### programu przedstawia obraz 1.
## Działanie programu:
- Pobiera z klawiatury liczbę kostek do rzucenia z przedziału od 3 do 10. Punkt 1 jest powtarzany dopóki podana liczba nie należy do przedziału <3, 10> 
- Losuje tyle liczb całkowitych z przedziału od 1 do 6, ile podano z klawiatury, co odpowiada rzutom kośćmi
- Wypisuje ile wyrzucono oczek na każdej kostce w formacie „Kostka <numer-kostki>: <liczba-oczek>”
- Liczy punkty i je wyświetla zgodnie z obrazem 1.
- Pyta grającego czy powtórzyć grę, gdy podano:
    − ‘t’: idź do punktu 2
    − ‘n’: skończ działanie programu.
- Zasada liczenia punktów za rzuty kostką:
    ‒ Punkty są sumą oczek, gdy dana liczba została wylosowana
        dwa razy lub więcej.
### Założenia do programu:
- Program wykonywany w konsoli
- Zastosowany obiektowy język programowania zgodny
    z zainstalowanym na stanowisku egzaminacyjnym: C++ lub C#,
    lub Java, lub Python
- Dowolne podejście: strukturalne lub obiektowe
- Wynik pojedynczego losowania kostek jest zapisywany do
    tablicy lub kolekcji. Dla przykładu 1 z obrazu 1 do tablicy zostały
    zapisane liczby 1, 5, 2, 2, 5
- Program zawiera funkcję / metodę losującą liczby z przedziału
    od 1 do 6 (rzucającą wszystkimi kośćmi). W przypadku podejścia
    strukturalnego funkcja nie może korzystać ze zmiennych
    globalnych
- Program zawiera funkcję / metodę liczącą punkty. Suma punktów jest zwracana z funkcji / metody.
    W przypadku podejścia strukturalnego funkcja nie może korzystać ze zmiennych globalnych
- Program powinien podejmować zrozumiałą komunikację z użytkownikiem
- W programie może być zastosowane angielskie lub polskie nazewnictwo zmiennych i funkcji / metod
- Program powinien być zapisany czytelnie, z zachowaniem zasad czystego formatowania kodu, należy
    stosować znaczące nazwy zmiennych, funkcji / metod
- Dokumentację aplikacji należy utworzyć zgodnie z opisem w części III treści zadania