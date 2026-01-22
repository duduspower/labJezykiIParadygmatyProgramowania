open System

let tryFormatLine (line: string) : string option =
    let parts =
        line.Split([| ';' |], StringSplitOptions.RemoveEmptyEntries)
        |> Array.map (fun s -> s.Trim())

    if parts.Length <> 3 then
        None
    else
        let firstName = parts[0]
        let lastName = parts[1]
        let ageStr = parts[2]

        match Int32.TryParse(ageStr) with
        | true, age when age >= 0 ->
            Some $"{lastName}, {firstName} ({age} lat)"
        | _ ->
            None

[<EntryPoint>]
let main _ =
    Console.WriteLine("Wprowadzaj wpisy w formacie: imię; nazwisko; wiek")
    Console.WriteLine("Aby zakończyć, wciśnij Enter na pustej linii.")
    Console.WriteLine()

    let rec readAll acc =
        Console.Write("Wpis: ")
        let line = Console.ReadLine()

        if String.IsNullOrWhiteSpace(line) then
            List.rev acc
        else
            match tryFormatLine line with
            | Some formatted -> readAll (formatted :: acc)
            | None ->
                Console.WriteLine("Błąd formatu. Poprawny format: imię; nazwisko; wiek (wiek jako liczba >= 0).")
                readAll acc

    let results = readAll []

    Console.WriteLine()
    Console.WriteLine("Wynik:")
    results |> List.iter (printfn "%s")

    0
