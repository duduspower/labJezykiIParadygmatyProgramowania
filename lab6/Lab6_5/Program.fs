open System

let longestWord (text: string) : (string * int) option =
    let separators = [| ' '; '\t'; '\n'; '\r'; '.'; ','; ';'; ':'; '!'; '?'; '"'; '\''; '('; ')'; '['; ']'; '{'; '}'; '-' |]

    let words =
        text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
        |> Array.toList

    match words with
    | [] -> None
    | _ ->
        let longest =
            words
            |> List.maxBy (fun w -> w.Length)
        Some (longest, longest.Length)

[<EntryPoint>]
let main _ =
    Console.Write("Podaj tekst: ")
    let input = Console.ReadLine()

    match longestWord input with
    | None ->
        Console.WriteLine("Nie znaleziono żadnych słów w podanym tekście.")
        1
    | Some (word, len) ->
        Console.WriteLine($"Najdłuższe słowo: {word}")
        Console.WriteLine($"Długość: {len}")
        0
