sklej([], L, L).

sklej([H|T], L2, [H|R]) :-
    sklej(T, L2, R).

usun_3_pierwsze_i_ostatnie(L, L2) :-
    sklej([_, _, _], SrodekPlusKoniec, L),   % usuń 3 pierwsze -> zostaje reszta
    sklej(L2, [_, _, _], SrodekPlusKoniec). % usuń 3 ostatnie z reszty