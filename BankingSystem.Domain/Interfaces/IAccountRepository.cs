namespace BankingSystem.Domain.Interfaces;

public interface IAccountRepository
{
    public void GetById(int id);

    public void GetAll();

    public void Add();

    public void Update();
}
