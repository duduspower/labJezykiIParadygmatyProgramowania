let rec selections (xs: int list) : (int * int list) list =
    match xs with
    | [] -> []
    | h :: t ->
        (h, t)
        :: [ for (x, rest) in selections t -> (x, h :: rest) ]

let rec permutations (xs: int list) : int list list =
    match xs with
    | [] -> [ [] ]
    | _ ->
        selections xs
        |> List.collect (fun (x, rest) ->
            permutations rest
            |> List.map (fun p -> x :: p)
        )

let ps = permutations [1;2;3]
printfn "Liczba permutacji: %d" ps.Length
ps |> List.iter (printfn "%A")
