namespace Lab7_2

open System

module Program =

    [<EntryPoint>]
    let main _ =
        let bank = Bank()

        Console.WriteLine("=== CREATE ===")
        bank.CreateAccount("1001", 1000m) |> ignore
        bank.CreateAccount("1002", 250m) |> ignore
        bank.ListAccounts()
        Console.WriteLine()

        Console.WriteLine("=== READ + Deposit/Withdraw ===")
        match bank.GetAccount("1001") with
        | None -> Console.WriteLine("Nie znaleziono konta 1001.")
        | Some acc ->
            acc.Deposit(200m)
            Console.WriteLine("Po wpłacie: " + acc.GetInfo())

            try
                acc.Withdraw(500m)
                Console.WriteLine("Po wypłacie: " + acc.GetInfo())
            with ex ->
                Console.WriteLine("Błąd wypłaty: " + ex.Message)

        Console.WriteLine()

        Console.WriteLine("=== UPDATE (ustaw saldo) ===")
        bank.UpdateAccount("1002", 1000m) |> ignore
        bank.ListAccounts()
        Console.WriteLine()

        Console.WriteLine("=== DELETE ===")
        bank.DeleteAccount("1001") |> ignore
        bank.ListAccounts()

        0
