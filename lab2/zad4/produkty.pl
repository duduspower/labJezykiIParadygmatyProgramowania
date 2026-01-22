produkt(jablko, 2.50, 10).
produkt(banan, 4.20, 8).
produkt(chleb, 5.50, 5).
produkt(mleko, 3.80, 12).
produkt(ser, 8.90, 3).
produkt(woda, 1.90, 20).

wartosc_produktu(Nazwa, Wartosc) :-
    produkt(Nazwa, Cena, Ilosc),
    Wartosc is Cena * Ilosc.

drogi_produkt(Nazwa) :-
    produkt(Nazwa, Cena, _),
    Cena > 4.00,
    format('Drogi produkt : ~w (cena: ~2f)~n', [Nazwa, Cena]).

wartosc_magazynu(W) :-
    findall(WP, wartosc_produktu(_, WP), Lista),
    sum_list(Lista, W).