open System

let rec readIntUntilOk (prompt: string) : int =
    Console.Write(prompt)
    let input = Console.ReadLine()
    match Int32.TryParse(input) with
    | true, v -> v
    | false, _ ->
        Console.WriteLine("Błąd: podaj poprawną liczbę całkowitą.")
        readIntUntilOk prompt

[<EntryPoint>]
let main _ =
    let n = readIntUntilOk "Ile liczb chcesz wprowadzić? "

    if n <= 0 then
        Console.WriteLine("Błąd: liczba elementów musi być większa od 0.")
        1
    else
        let numbers =
            [ for i in 1 .. n do
                yield readIntUntilOk (sprintf "Podaj liczbę #%d: " i) ]

        let positiveCount =
            numbers
            |> List.filter (fun x -> x > 0)
            |> List.length

        let squares =
            numbers
            |> List.map (fun x -> x * x)

        let sum =
            numbers
            |> List.fold (fun acc x -> acc + x) 0

        Console.WriteLine()
        Console.WriteLine("WYNIKI:")
        Console.WriteLine($"Lista: {numbers}")
        Console.WriteLine($"Liczb dodatnich: {positiveCount}")
        Console.WriteLine($"Kwadraty: {squares}")
        Console.WriteLine($"Suma: {sum}")

        0
