namespace Lab7_2

open System

type BankAccount(accountNumber: string, initialBalance: decimal) =
    do
        if String.IsNullOrWhiteSpace(accountNumber) then
            invalidArg "accountNumber" "Numer konta nie może być pusty."
        if initialBalance < 0m then
            invalidArg "initialBalance" "Saldo początkowe nie może być ujemne."

    let mutable balance = initialBalance

    member _.AccountNumber = accountNumber
    member _.Balance = balance

    member _.Deposit(amount: decimal) =
        if amount <= 0m then invalidArg "amount" "Kwota wpłaty musi być > 0."
        balance <- balance + amount

    member _.Withdraw(amount: decimal) =
        if amount <= 0m then invalidArg "amount" "Kwota wypłaty musi być > 0."
        if amount > balance then invalidOp "Brak wystarczających środków."
        balance <- balance - amount

    member internal _.SetBalance(newBalance: decimal) =
        if newBalance < 0m then invalidArg "newBalance" "Saldo nie może być ujemne."
        balance <- newBalance

    member _.GetInfo() =
        $"Konto: {accountNumber}, Saldo: {balance}"
