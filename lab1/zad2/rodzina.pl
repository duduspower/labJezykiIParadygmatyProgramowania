potomek(X,Y) :- rodzic(Y,X).

potomek(Y,X) :- rodzic(Z,Y), potomek(Z,X).

matka(X,Y) :- rodzic(X,Y), kobieta(X).

dziadkowie(X,Z) :- rodzic(X,Y), rodzic(Y,Z).

siostra(X,Y) :- rodzic(Z,X), rodzic(Z,Y), kobieta(X), X \= Y.