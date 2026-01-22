wieksza(X,Y) :- X > Y, format('~w jest wieksze od ~w~n', [X, Y]).
wieksza(X,Y) :- X < Y, format('~w jest wieksza ood ~w~n', [Y, X]).
wieksza(X,Y) :- X =:= Y, format('~w i ~w sa rowne ~n', [X, Y]).

maksimum(X,Y,X) :- X >= Y.
maksimum(X,Y,Y) :- X < Y.

czy_parzysta(X) :- 0 is X mod 2.