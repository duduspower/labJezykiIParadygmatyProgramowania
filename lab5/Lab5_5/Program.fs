open System

let inline swap (a: int[]) i j =
    let tmp = a[i]
    a[i] <- a[j]
    a[j] <- tmp

let partitionHoare (a: int[]) (lo: int) (hi: int) : int =
    let pivot = a[(lo + hi) / 2]
    let mutable i = lo - 1
    let mutable j = hi + 1
    let mutable stop = false

    while not stop do
        i <- i + 1
        while a[i] < pivot do
            i <- i + 1

        j <- j - 1
        while a[j] > pivot do
            j <- j - 1

        if i >= j then
            stop <- true
        else
            swap a i j

    j

let quickSortRec (a: int[]) : unit =
    let rec sort lo hi =
        if lo < hi then
            let p = partitionHoare a lo hi
            sort lo p
            sort (p + 1) hi

    if a.Length > 1 then
        sort 0 (a.Length - 1)

let quickSortIter (a: int[]) : unit =
    if a.Length <= 1 then () else

    let size (lo, hi) = hi - lo

    let mutable stack : (int * int) list = [ (0, a.Length - 1) ]

    while stack <> [] do
        let (lo, hi) = List.head stack
        stack <- List.tail stack

        if lo < hi then
            let p = partitionHoare a lo hi

            let left  = (lo, p)
            let right = (p + 1, hi)

            if size left > size right then
                stack <- left :: right :: stack
            else
                stack <- right :: left :: stack

[<EntryPoint>]
let main _ =
    let arr1 = [| 5; 2; 9; 1; 5; 6; -3; 0; 12 |]
    let arr2 = Array.copy arr1

    quickSortRec arr1
    quickSortIter arr2

    printfn "Rekurencyjnie: %A" arr1
    printfn "Iteracyjnie:   %A" arr2
    printfn "Identyczne wyniki? %b" (arr1 = arr2)
    0
