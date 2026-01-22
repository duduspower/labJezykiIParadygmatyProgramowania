rachunek(styczen, czynsz, 1200).
rachunek(styczen, prad, 180).
rachunek(styczen, woda, 90).
rachunek(styczen, internet, 70).
rachunek(styczen, gaz, 140).

rachunek(luty, czynsz, 1200).
rachunek(luty, prad, 210).
rachunek(luty, woda, 85).
rachunek(luty, internet, 70).
rachunek(luty, gaz, 160).

rachunek(marzec, czynsz, 1200).
rachunek(marzec, prad, 150).
rachunek(marzec, woda, 95).
rachunek(marzec, internet, 70).
rachunek(marzec, gaz, 110).

suma_miesiac(Miesiac, S) :-
    findall(Cena, rachunek(Miesiac, _, Cena),Ceny),
    sum_list(Ceny, S).

srednia_miesiac(Miesiac, Srednia) :-
    findall(Cena, rachunek(Miesiac, _, Cena), Ceny),
    sum_list(Ceny, Suma),
    length(Ceny, Ilosc),
    Ilosc > 0,
    Srednia is Suma / Ilosc.

porownaj_miesiace(Miesiac1, Miesiac2, Wynik) :-
    suma_miesiac(Miesiac1, Suma1),
    suma_miesiac(Miesiac2, Suma2),
    ( Suma1 > Suma2 -> Wynik = Miesiac1; Suma1 < Suma2 -> Wynik = Miesiac2; Wynik = rowne ).

