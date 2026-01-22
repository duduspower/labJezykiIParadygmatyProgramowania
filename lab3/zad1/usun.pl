sklej([], L, L).

sklej((H|T), L2, [H|R]) :-
    sklej(T, L2,R).

usun_3_ostatnie(L, L1) :-
    sklej(L1, [_,_,_], L).
