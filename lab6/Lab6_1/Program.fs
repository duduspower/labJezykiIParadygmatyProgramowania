open System

[<EntryPoint>]
let main _ =
    Console.Write("Podaj tekst: ")
    let text = Console.ReadLine()
    let wordsCount =
        text.Split([| ' '; '\t'; '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
        |> Array.length
    let charsWithoutSpaces =
        text
        |> Seq.filter (fun ch -> not (Char.IsWhiteSpace ch))
        |> Seq.length

    Console.WriteLine()
    Console.WriteLine($"Liczba słów: {wordsCount}")
    Console.WriteLine($"Liczba znaków (bez spacji): {charsWithoutSpaces}")

    0
