open System

let rec readIntUntilOk (prompt: string) : int =
    Console.Write(prompt)
    let input = Console.ReadLine()
    match Int32.TryParse(input) with
    | true, v -> v
    | false, _ ->
        Console.WriteLine("Błąd: podaj poprawną liczbę całkowitą.")
        readIntUntilOk prompt

type Summary =
    { Even: int
      Odd: int
      Negative: int
      Zero: int
      Positive: int
      DivBy3: int }

let emptySummary =
    { Even = 0; Odd = 0; Negative = 0; Zero = 0; Positive = 0; DivBy3 = 0 }

let classifySign (x: int) =
    if x < 0 then "ujemna"
    elif x = 0 then "zero"
    else "dodatnia"

let isEven (x: int) = x % 2 = 0
let isDivBy3 (x: int) = x % 3 = 0

let updateSummary (s: Summary) (x: int) : Summary =
    let s1 =
        if isEven x then { s with Even = s.Even + 1 }
        else { s with Odd = s.Odd + 1 }

    let s2 =
        if x < 0 then { s1 with Negative = s1.Negative + 1 }
        elif x = 0 then { s1 with Zero = s1.Zero + 1 }
        else { s1 with Positive = s1.Positive + 1 }

    if isDivBy3 x then { s2 with DivBy3 = s2.DivBy3 + 1 }
    else s2

[<EntryPoint>]
let main _ =
    let aInput = readIntUntilOk "Podaj a: "
    let bInput = readIntUntilOk "Podaj b: "

    let a, b =
        if aInput > bInput then bInput, aInput else aInput, bInput

    Console.WriteLine()
    Console.WriteLine($"Zakres: [{a}; {b}]")
    Console.WriteLine()

    let finalSummary =
        [a .. b]
        |> List.fold (fun acc x ->
            let parity = if isEven x then "parzysta" else "nieparzysta"
            let sign = classifySign x
            let div3Text = if isDivBy3 x then "tak" else "nie"

            Console.WriteLine($"{x}: {parity}, {sign}, podzielna przez 3? {div3Text}")

            updateSummary acc x
        ) emptySummary

    Console.WriteLine()
    Console.WriteLine("PODSUMOWANIE:")
    Console.WriteLine($"Parzyste: {finalSummary.Even}")
    Console.WriteLine($"Nieparzyste: {finalSummary.Odd}")
    Console.WriteLine($"Ujemne: {finalSummary.Negative}")
    Console.WriteLine($"Zero: {finalSummary.Zero}")
    Console.WriteLine($"Dodatnie: {finalSummary.Positive}")
    Console.WriteLine($"Podzielne przez 3: {finalSummary.DivBy3}")

    0
