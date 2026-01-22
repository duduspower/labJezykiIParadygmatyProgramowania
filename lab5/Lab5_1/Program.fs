open System

let rec fibRecursive n =
    match n with
    | 0 -> 0
    | 1 -> 1
    | n when n > 1 -> fibRecursive (n - 1) + fibRecursive (n - 2)
    | _ -> invalidArg "n" "n musi być >= 0"

let fibTail n =
    if n < 0 then invalidArg "n" "n musi być >= 0"
    let rec loop a b i =
        if i = 0 then a
        else loop b (a + b) (i - 1)
    loop 0 1 n

[<EntryPoint>]
let main _ =
    Console.Write("Podaj n (>= 0): ")
    let input = Console.ReadLine()

    match Int32.TryParse(input) with
    | true, n when n >= 0 ->
        printfn $"fibRecursive({n}) = {fibRecursive n}"
        printfn $"fibTail({n})      = {fibTail n}"
        0
    | _ ->
        Console.WriteLine("Błąd: podaj poprawne n (liczba całkowita >= 0).")
        1
