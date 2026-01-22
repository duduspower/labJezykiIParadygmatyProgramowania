open System

type Peg = A | B | C

type Move = { Disk: int; From: Peg; To: Peg }

let pegName = function A -> "A" | B -> "B" | C -> "C"

let rec hanoiRec (n: int) (src: Peg) (aux: Peg) (dst: Peg) : Move list =
    if n < 0 then invalidArg "n" "n musi być >= 0"
    match n with
    | 0 -> []
    | _ ->
        let part1 = hanoiRec (n - 1) src dst aux
        let move = { Disk = n; From = src; To = dst }
        let part2 = hanoiRec (n - 1) aux src dst
        part1 @ (move :: part2)

type Pegs = { mutable A: int list; mutable B: int list; mutable C: int list }

let getPeg (pegs: Pegs) (p: Peg) =
    match p with
    | A -> pegs.A
    | B -> pegs.B
    | C -> pegs.C

let setPeg (pegs: Pegs) (p: Peg) (v: int list) =
    match p with
    | A -> pegs.A <- v
    | B -> pegs.B <- v
    | C -> pegs.C <- v

let makeLegalMoveBetween (pegs: Pegs) (p1: Peg) (p2: Peg) : Move =
    let s1 = getPeg pegs p1
    let s2 = getPeg pegs p2

    let top1 = match s1 with | h::_ -> Some h | [] -> None
    let top2 = match s2 with | h::_ -> Some h | [] -> None

    let fromPeg, toPeg, disk =
        match top1, top2 with
        | None, None -> failwith "Niemożliwe w Hanoi: oba paliki puste w parze ruchu."
        | Some d, None -> (p1, p2, d)
        | None, Some d -> (p2, p1, d)
        | Some d1, Some d2 ->
            if d1 < d2 then (p1, p2, d1) else (p2, p1, d2)

    let fromStack = getPeg pegs fromPeg
    match fromStack with
    | [] -> failwith "Błąd: próba zdjęcia z pustego palika."
    | h::t ->
        setPeg pegs fromPeg t
        let toStack = getPeg pegs toPeg
        setPeg pegs toPeg (h :: toStack)
        { Disk = disk; From = fromPeg; To = toPeg }

let hanoiIterNoStack (n: int) (src: Peg) (aux: Peg) (dst: Peg) : Move list =
    if n < 0 then invalidArg "n" "n musi być >= 0"
    if n = 0 then [] else

    let initialSrc = [1 .. n]
    let pegs =
        match src, aux, dst with
        | A, B, C -> { A = initialSrc; B = []; C = [] }
        | A, C, B -> { A = initialSrc; B = []; C = [] }
        | B, A, C -> { A = []; B = initialSrc; C = [] }
        | B, C, A -> { A = []; B = initialSrc; C = [] }
        | C, A, B -> { A = []; B = []; C = initialSrc }
        | C, B, A -> { A = []; B = []; C = initialSrc }

    let aux', dst' =
        if n % 2 = 0 then (dst, aux) else (aux, dst)

    let totalMoves =
        (1L <<< n) - 1L

    let moves = ResizeArray<Move>(int totalMoves)

    for k in 1L .. totalMoves do
        let m =
            match k % 3L with
            | 1L -> makeLegalMoveBetween pegs src dst'
            | 2L -> makeLegalMoveBetween pegs src aux'
            | _  -> makeLegalMoveBetween pegs aux' dst'
        moves.Add(m)

    moves |> Seq.toList

let printMoves (moves: Move list) =
    moves
    |> List.iter (fun m ->
        printfn "Przenieś dysk %d z %s na %s" m.Disk (pegName m.From) (pegName m.To)
    )

[<EntryPoint>]
let main _ =
    Console.Write("Podaj liczbę krążków n (>= 0): ")
    let input = Console.ReadLine()

    match Int32.TryParse(input) with
    | true, n when n >= 0 ->
        let recMoves = hanoiRec n A B C
        let iterMoves = hanoiIterNoStack n A B C

        printfn ""
        printfn "Rekurencyjnie: liczba ruchów = %d" recMoves.Length

        printfn "Iteracyjnie:   liczba ruchów = %d" iterMoves.Length

        printfn "Czy sekwencje ruchów są identyczne? %b" (recMoves = iterMoves)
        0
    | _ ->
        Console.WriteLine("Błąd: podaj poprawne n (liczba całkowita >= 0).")
        1
