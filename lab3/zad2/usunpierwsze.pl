sklej([], L, L).

sklej([H|T], L2, [H|R]) :-
    sklej(T, L2, R).

usun_3_pierwsze(L, L1) :-
    sklej([_, _, _], L1, L).

