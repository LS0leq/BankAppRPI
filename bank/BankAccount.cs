namespace bank;

public class BankAccount
{
    public BankUser Owner { get; }
    public float Balance { get; private set; }

    public BankAccount(BankUser owner, float balance)
    {
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(float amount)
    {
        if(amount<=0) throw new ArgumentOutOfRangeException(nameof(amount), "Kwota wpłaty musi być dodatnia");
        Balance += amount;
    }

    public void Withdraw(float amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Kwota wypłaty musi być dodatnia");
        if (amount > Balance) throw new ArgumentOutOfRangeException(nameof(amount), "Niewystarczające środki na koncie");
        Balance -= amount;
    }
    
    public void Transfer(BankAccount toAccount, float amount)
    {
        if (toAccount == null) throw new ArgumentNullException(nameof(toAccount), "Konto docelowe nie może być puste");
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Kwota przelewu musi być dodatnia");
        if (amount > Balance) throw new ArgumentOutOfRangeException(nameof(amount), "Niewystarczające środki na koncie");
        
        Withdraw(amount);
        toAccount.Deposit(amount);
    }
}