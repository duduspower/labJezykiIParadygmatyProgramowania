open System

let unique (xs: string list) : string list =
    let rec loop seen acc rest =
        match rest with
        | [] -> List.rev acc
        | h :: t ->
            if Set.contains h seen then
                loop seen acc t
            else
                loop (Set.add h seen) (h :: acc) t
    loop Set.empty [] xs

[<EntryPoint>]
let main _ =
    Console.Write("Podaj słowa oddzielone spacjami: ")
    let input = Console.ReadLine()

    let words =
        input.Split([| ' '; '\t' |], StringSplitOptions.RemoveEmptyEntries)
        |> Array.toList

    let uniques = unique words

    Console.WriteLine()
    Console.WriteLine($"Unikalne słowa: {uniques}")
    0
