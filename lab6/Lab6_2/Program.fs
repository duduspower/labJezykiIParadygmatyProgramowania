open System
let isPalindromeExact (s: string) : bool =
    let chars = s.ToCharArray()
    Array.rev chars = chars

let isPalindromeNormalized (s: string) : bool =
    let normalized =
        s
        |> Seq.filter Char.IsLetterOrDigit
        |> Seq.map Char.ToLowerInvariant
        |> Seq.toArray

    Array.rev normalized = normalized

[<EntryPoint>]
let main _ =
    Console.Write("Podaj tekst: ")
    let input = Console.ReadLine()

    if isPalindromeNormalized input then
        Console.WriteLine("Podany tekst jest palindromem.")
    else
        Console.WriteLine("Podany tekst nie jest palindromem.")

    0
