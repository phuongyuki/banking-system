using BankingSystem.Domain.Constants;

namespace BankingSystem.Domain.Entities;

public class CheckingAccount : Account
{
    public CheckingAccount()
    {
    }

    public override bool Deposit(decimal amount)
    {
        if (amount < 0) return false;

        if (Balance - amount < 0)
            return false;

        ChangeBalance(amount);
        Transactions.Add(new Transaction(Guid.NewGuid(), Balance, TransactionType.Deposit, DateTimeOffset.Now, "Deposit to Checking Account"));
        
        return true;
    }

    public override bool Withdraw(decimal amount)
    {
        if (amount < 0) return false;

        if (Balance - amount < 0)
            return false;

        ChangeBalance(amount);
        Transactions.Add(new Transaction(Guid.NewGuid(), Balance, TransactionType.Withdrawal, DateTimeOffset.Now, "Withdrawal from Checking Account"));

        return true;
    }

    public override void GetHistory()
    {
        Console.WriteLine("Get history of Checking Account");
    }
}
