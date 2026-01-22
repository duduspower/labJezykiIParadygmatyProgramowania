namespace Lab7_1

open System
open System.Collections.Generic

type Library(name: string) =
    let books = ResizeArray<Book>()

    member _.Name = name

    member _.AddBook(book: Book) =
        books.Add(book)

    member _.RemoveBook(title: string, author: string) : bool =
        let idx =
            books
            |> Seq.tryFindIndex (fun b -> b.Title = title && b.Author = author)

        match idx with
        | None -> false
        | Some i ->
            if books[i].IsAvailable then
                books.RemoveAt(i)
                true
            else
                false

    member _.ListBooks() =
        if books.Count = 0 then
            Console.WriteLine("Brak książek w bibliotece.")
        else
            Console.WriteLine($"Książki w bibliotece \"{name}\":")
            books |> Seq.iter (fun b -> Console.WriteLine(" - " + b.GetInfo()))

    member _.TryFindBook(title: string, author: string) : Book option =
        books |> Seq.tryFind (fun b -> b.Title = title && b.Author = author)

    // Kluczowa zmiana: używamy "this", żeby uniknąć FS0072
    member this.BorrowBookForUser(userName: string, title: string, author: string) : bool =
        match this.TryFindBook(title, author) with
        | None -> false
        | Some b -> b.Borrow(userName)

    member this.ReturnBookFromUser(userName: string, title: string, author: string) : bool =
        match this.TryFindBook(title, author) with
        | None -> false
        | Some b -> b.Return(userName)
