open System

let rec readIntUntilOk (prompt: string) : int =
    Console.Write(prompt)
    let input = Console.ReadLine()

    match Int32.TryParse(input) with
    | true, value -> value
    | false, _ ->
        Console.WriteLine("Błąd: to nie jest poprawna liczba całkowita. Spróbuj ponownie.")
        readIntUntilOk prompt

[<EntryPoint>]
let main _ =
    Console.Write("Ile liczb chcesz wprowadzić (n)? ")
    let nStr = Console.ReadLine()

    match Int32.TryParse(nStr) with
    | false, _ ->
        Console.WriteLine("Błąd: n musi być liczbą całkowitą.")
        1
    | true, n when n <= 0 ->
        Console.WriteLine("Błąd: n musi być większe od 0.")
        1
    | true, n ->
        let numbers =
            [ for i in 1 .. n do
                let value = readIntUntilOk (sprintf "Podaj liczbę #%d: " i)
                yield value ]

        let sum = List.sum numbers
        let minVal = List.min numbers
        let maxVal = List.max numbers
        let avg = float sum / float n

        Console.WriteLine()
        Console.WriteLine("Wyniki:")
        Console.WriteLine($"- Liczba elementów: {n}")
        Console.WriteLine($"- Suma: {sum}")
        Console.WriteLine($"- Średnia: {avg}")
        Console.WriteLine($"- Minimum: {minVal}")
        Console.WriteLine($"- Maksimum: {maxVal}")
        0