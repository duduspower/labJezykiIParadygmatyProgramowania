namespace Lab7_1

open System
open System.Collections.Generic

type User(name: string) =
    do
        if String.IsNullOrWhiteSpace(name) then invalidArg "name" "Imię użytkownika nie może być puste."

    let borrowed = ResizeArray<Book>()

    member _.Name = name

    member _.BorrowBook(library: Library, title: string, author: string) =
        match library.TryFindBook(title, author) with
        | None ->
            Console.WriteLine($"Nie znaleziono książki: \"{title}\" — {author}.")
            false
        | Some b ->
            if library.BorrowBookForUser(name, title, author) then
                borrowed.Add(b)
                Console.WriteLine($"Użytkownik {name} wypożyczył: \"{title}\" — {author}.")
                true
            else
                Console.WriteLine($"Nie można wypożyczyć: \"{title}\" — {author} (prawdopodobnie już wypożyczona).")
                false

    member _.ReturnBook(library: Library, title: string, author: string) =
        let idx =
            borrowed
            |> Seq.tryFindIndex (fun b -> b.Title = title && b.Author = author)

        match idx with
        | None ->
            Console.WriteLine($"Użytkownik {name} nie ma książki: \"{title}\" — {author}.")
            false
        | Some i ->
            if library.ReturnBookFromUser(name, title, author) then
                borrowed.RemoveAt(i)
                Console.WriteLine($"Użytkownik {name} zwrócił: \"{title}\" — {author}.")
                true
            else
                Console.WriteLine($"Nie udało się zwrócić: \"{title}\" — {author}.")
                false

    member _.ListBorrowed() =
        if borrowed.Count = 0 then
            Console.WriteLine($"Użytkownik {name} nie ma wypożyczonych książek.")
        else
            Console.WriteLine($"Wypożyczone przez {name}:")
            borrowed |> Seq.iter (fun b -> Console.WriteLine(" - " + b.GetInfo()))