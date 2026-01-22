type LinkedList<'T> =
    | Empty
    | Node of head: 'T * tail: LinkedList<'T>

type IndexResult =
    | Found of int
    | NotFound

exception LengthMismatch of string

// (1)
let fromList (xs: 'T list) : LinkedList<'T> =
    let rec loop xs =
        match xs with
        | [] -> Empty
        | h :: t -> Node(h, loop t)
    loop xs

let toList (ll: LinkedList<'T>) : 'T list =
    let rec loop acc ll =
        match ll with
        | Empty -> List.rev acc
        | Node(h, t) -> loop (h :: acc) t
    loop [] ll

// (2)
let sum (ll: LinkedList<int>) : int =
    let rec loop acc ll =
        match ll with
        | Empty -> acc
        | Node(h, t) -> loop (acc + h) t
    loop 0 ll

// (3)
let tryMinMax (ll: LinkedList<int>) : (int * int) option =
    let rec loop currentMin currentMax rest =
        match rest with
        | Empty -> Some(currentMin, currentMax)
        | Node(h, t) ->
            let newMin = if h < currentMin then h else currentMin
            let newMax = if h > currentMax then h else currentMax
            loop newMin newMax t

    match ll with
    | Empty -> None
    | Node(h, t) -> loop h h t

// (4)
let reverse (ll: LinkedList<'T>) : LinkedList<'T> =
    let rec loop acc ll =
        match ll with
        | Empty -> acc
        | Node(h, t) -> loop (Node(h, acc)) t
    loop Empty ll

// (5)
let contains (x: 'T) (ll: LinkedList<'T>) : bool when 'T : equality =
    let rec loop ll =
        match ll with
        | Empty -> false
        | Node(h, t) -> (h = x) || loop t
    loop ll

// (6)
let indexOf (x: 'T) (ll: LinkedList<'T>) : IndexResult when 'T : equality =
    let rec loop i ll =
        match ll with
        | Empty -> NotFound
        | Node(h, t) ->
            if h = x then Found i
            else loop (i + 1) t
    loop 0 ll

// (7)
let countOf (x: 'T) (ll: LinkedList<'T>) : int when 'T : equality =
    let rec loop acc ll =
        match ll with
        | Empty -> acc
        | Node(h, t) ->
            let acc' = if h = x then acc + 1 else acc
            loop acc' t
    loop 0 ll

// (8)
let append (a: LinkedList<'T>) (b: LinkedList<'T>) : LinkedList<'T> =
    let rec loop a =
        match a with
        | Empty -> b
        | Node(h, t) -> Node(h, loop t)
    loop a

// (9)
let compareGreater (a: LinkedList<int>) (b: LinkedList<int>) : LinkedList<bool> =
    let rec loop a b =
        match a, b with
        | Empty, Empty -> Empty
        | Node(ha, ta), Node(hb, tb) ->
            Node(ha > hb, loop ta tb)
        | _, _ ->
            raise (LengthMismatch "Listy mają różną długość.")
    loop a b

// (10)
let filter (predicate: 'T -> bool) (ll: LinkedList<'T>) : LinkedList<'T> =
    let rec loop ll =
        match ll with
        | Empty -> Empty
        | Node(h, t) ->
            let rest = loop t
            if predicate h then Node(h, rest) else rest
    loop ll

let l1 = fromList [1; 2; 3; 2; 5]
let l2 = fromList [0; 2; 4; 1; 5]

printfn "l1 = %A" (toList l1)
printfn "Suma l1 = %d" (sum l1)
printfn "Min/Max l1 = %A" (tryMinMax l1)
printfn "Reverse l1 = %A" (toList (reverse l1))
printfn "Contains 3? %b" (contains 3 l1)
printfn "IndexOf 2 = %A" (indexOf 2 l1)
printfn "CountOf 2 = %d" (countOf 2 l1)
printfn "Append l1 l2 = %A" (toList (append l1 l2))
printfn "CompareGreater l1 l2 = %A" (toList (compareGreater l1 l2))
printfn "Filter (>2) l1 = %A" (toList (filter (fun x -> x > 2) l1))
