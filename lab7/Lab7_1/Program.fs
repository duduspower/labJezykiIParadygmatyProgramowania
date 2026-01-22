namespace Lab7_1

open System

module Program =

    [<EntryPoint>]
    let main _ =
        let library = Library("Biblioteka Miejska")
        let user = User("Jan Kowalski")

        library.AddBook(Book("Pan Tadeusz", "Adam Mickiewicz", 340))
        library.AddBook(Book("Lalka", "Bolesław Prus", 680))

        Console.WriteLine("=== Stan początkowy ===")
        library.ListBooks()
        Console.WriteLine()

        user.BorrowBook(library, "Lalka", "Bolesław Prus") |> ignore
        Console.WriteLine()

        Console.WriteLine("=== Po wypożyczeniu ===")
        library.ListBooks()
        user.ListBorrowed()
        Console.WriteLine()

        user.ReturnBook(library, "Lalka", "Bolesław Prus") |> ignore
        Console.WriteLine()

        Console.WriteLine("=== Po zwrocie ===")
        library.ListBooks()
        user.ListBorrowed()

        0
