type BinTree<'T> =
    | Empty
    | Node of value: 'T * left: BinTree<'T> * right: BinTree<'T>

let rec containsRec (x: 'T) (tree: BinTree<'T>) : bool when 'T : equality =
    match tree with
    | Empty -> false
    | Node (v, l, r) ->
        (v = x) || containsRec x l || containsRec x r

let containsIter (x: 'T) (tree: BinTree<'T>) : bool when 'T : equality =
    let rec loop (stack: BinTree<'T> list) =
        match stack with
        | [] -> false
        | Empty :: rest -> loop rest
        | Node (v, l, r) :: rest ->
            if v = x then true
            else loop (l :: r :: rest)
    loop [tree]

let sample =
    Node(10,
         Node(5,
              Node(3, Empty, Empty),
              Node(7, Empty, Empty)),
         Node(20,
              Empty,
              Node(30, Empty, Empty)))

printfn "%b" (containsRec 7 sample)
printfn "%b" (containsIter 7 sample)
printfn "%b" (containsRec 99 sample)
printfn "%b" (containsIter 99 sample)
