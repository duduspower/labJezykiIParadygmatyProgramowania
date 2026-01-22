namespace Lab7_2

open System
open System.Collections.Generic

type Bank() =
    let accounts = Dictionary<string, BankAccount>()

    member _.CreateAccount(accountNumber: string, initialBalance: decimal) : bool =
        if accounts.ContainsKey(accountNumber) then false
        else
            accounts.Add(accountNumber, BankAccount(accountNumber, initialBalance))
            true

    member _.GetAccount(accountNumber: string) : BankAccount option =
        match accounts.TryGetValue(accountNumber) with
        | true, acc -> Some acc
        | false, _ -> None

    member this.UpdateAccount(accountNumber: string, newBalance: decimal) : bool =
        match this.GetAccount(accountNumber) with
        | None -> false
        | Some acc ->
            acc.SetBalance(newBalance)
            true

    member _.DeleteAccount(accountNumber: string) : bool =
        accounts.Remove(accountNumber)

    member _.ListAccounts() =
        if accounts.Count = 0 then
            Console.WriteLine("Brak kont w banku.")
        else
            Console.WriteLine("Lista kont:")
            accounts.Values |> Seq.iter (fun a -> Console.WriteLine(" - " + a.GetInfo()))
