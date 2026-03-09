namespace BankingSystem.Domain.Entities;

public abstract class Account
{
    public decimal Balance { get; private set; }

    public List<Transaction> Transactions { get; set; }

    protected void ChangeBalance(decimal balance)
    {
        Balance += balance;
    }

    public abstract bool Deposit(decimal amount);

    public abstract bool Withdraw(decimal amount);

    public abstract void GetHistory();
}
