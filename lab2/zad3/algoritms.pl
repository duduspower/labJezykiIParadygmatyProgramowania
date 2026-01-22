silnia(0,1).
silnia(N,F) :- N > 0, N1 is N - 1, silnia(N1,F1), F is N * F1.

suma_1_n(0,0).
suma_1_n(N,S) :- N > 0, N1 is N - 1, suma_1_n(N1,S1), S is S1 + N.

fib(0,0).
fib(1,1).
fib(N,F) :- N > 1, N1 is N - 1, N2 is N - 2, fib(N1,F1), fib(N2,F2), F is F1 + F2.

nwd(A,0,A) :- A >= 0.
nwd(A,B,D) :- B > 0, R is A mod B, nwd(B,R,D).