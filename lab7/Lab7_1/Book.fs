namespace Lab7_1
open System

type Book(title: string, author: string, pages: int) =
    do
        if String.IsNullOrWhiteSpace(title) then invalidArg "title" "Tytuł nie może być pusty."
        if String.IsNullOrWhiteSpace(author) then invalidArg "author" "Autor nie może być pusty."
        if pages <= 0 then invalidArg "pages" "Liczba stron musi być > 0."

    let mutable borrowedBy : string option = None

    member _.Title = title
    member _.Author = author
    member _.Pages = pages

    member _.IsAvailable = borrowedBy.IsNone
    member _.BorrowedBy = borrowedBy

    member _.GetInfo() =
        let status =
            match borrowedBy with
            | None -> "dostępna"
            | Some u -> $"wypożyczona przez: {u}"
        $"{title} — {author}, {pages} stron ({status})"

    member internal _.Borrow(userName: string) =
        if borrowedBy.IsSome then false
        else
            borrowedBy <- Some userName
            true

    member internal _.Return(userName: string) =
        match borrowedBy with
        | Some u when u = userName ->
            borrowedBy <- None
            true
        | _ -> false