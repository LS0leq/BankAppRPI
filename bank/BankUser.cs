namespace bank;

public class BankUser
{
    public static List<BankUser> Users = new List<BankUser>();
    public int Id { get; }
    public string Name { get; }
    public string Surname { get; }
    public string Password { get; }
    private float Balance { get; set; } = 0;
    public BankAccount Account { get; }

    public BankUser(int id, string name, string surname, string password, float Balance)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Password = password;
        Account = new BankAccount(this, Balance);
    }
    
    public static void SaveUsersToTxt(string filePath)
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var user in Users)
            {
                writer.WriteLine($"{user.Id};{user.Name};{user.Surname};{user.Password};{user.Account.Balance}");
            }
        }
    }

    public static void LoadUsersFromTxt(string filePath)
    {
        if (!File.Exists(filePath)) return;

        Users.Clear();
        foreach (var line in File.ReadAllLines(filePath))
        {
            var parts = line.Split(';');
            if (parts.Length == 5)
            {
                int id = int.Parse(parts[0]);
                string name = parts[1];
                string surname = parts[2];
                string password = parts[3];
                float balance = float.Parse(parts[4]);

                Users.Add(new BankUser(id, name, surname, password, balance));
            }
        }
    }


    public static bool Login(int id, string password)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null || user.Password != password)
            throw new UnauthorizedAccessException("Nieprawidłowe dane logowania");

        Console.WriteLine($"{user.Name} {user.Surname} witaj w naszym banku! \n");

        while (true)
        {
            Console.WriteLine("Chcesz sprawdzić stan konta? Kliknij 1.");
            Console.WriteLine("Chcesz wpłacić pieniądze? Kliknij 2.");
            Console.WriteLine("Chcesz wypłacić pieniądze? Kliknij 3.");
            Console.WriteLine("Chcesz przelać pieniądze? Kliknij 4.");
            Console.WriteLine("Chcesz się wylogować? Kliknij 5.");

            int input = int.Parse(Console.ReadLine());

            if (input == 1)
            {
                user.AccountInfo();
            }
            else if (input == 2)
            {
                Console.Write("Podaj kwotę do wpłaty: ");
                float amount = float.Parse(Console.ReadLine());
                if (amount <= 0)
                {
                    Console.WriteLine("Kwota wpłaty musi być dodatnia");
                    continue;
                }
                SaveUsersToTxt("users.txt");
                user.Account.Deposit(amount);
                Console.Clear();
                Console.WriteLine($"Pomyślnie wpłacono {amount} PLN. Twoje nowe saldo to {user.Account.Balance} PLN");
            }
            else if (input == 3)
            {
                Console.Write("Podaj kwotę do wypłaty: ");
                float amount = float.Parse(Console.ReadLine());
                if (amount <= 0)
                {
                    Console.WriteLine("Kwota wypłaty musi być dodatnia");
                    continue;
                }

                if (amount > user.Account.Balance)
                {
                    Console.WriteLine("Niewystarczające środki na koncie");
                    continue;
                }
                SaveUsersToTxt("users.txt");

                user.Account.Withdraw(amount);
                Console.Clear();
                Console.WriteLine($"Pomyślnie wypłacono {amount} PLN. Twoje nowe saldo to {user.Account.Balance} PLN");
            }
            else if (input == 4)
            {
                Console.Write("Podaj identyfikator użytkownika, na który chcesz przelać pieniądze: ");
                int toId = int.Parse(Console.ReadLine());
                var toUser = Users.FirstOrDefault(u => u.Id == toId);
                if (toUser == null)
                {
                    Console.WriteLine("Nie znaleziono użytkownika o podanym identyfikatorze");
                    continue;
                }

                Console.Write("Podaj kwotę do przelewu: ");
                float amount = float.Parse(Console.ReadLine());
                if (amount <= 0)
                {
                    Console.WriteLine("Kwota przelewu musi być dodatnia");
                    continue;
                }

                if (amount > user.Account.Balance)
                {
                    Console.WriteLine("Niewystarczające środki na koncie");
                    continue;
                }

                user.Account.Transfer(toUser.Account, amount);
                Console.Clear();
                SaveUsersToTxt("users.txt");
                
                Console.WriteLine($"Pomyślnie przelano {amount} PLN na konto użytkownika {toUser.Name} {toUser.Surname}. Twoje nowe saldo to {user.Account.Balance} PLN");
            }
            else if (input == 5)
            {
                Console.WriteLine("Wylogowano pomyślnie.");
                SaveUsersToTxt("users.txt");
                
                return false;
            }
        }
    }

    public static void Register(string name, string surname, string password, float balance = 0)
    {
        var newUser = new BankUser(Users.Count + 1, name, surname, password, balance);
        Users.Add(newUser);
        Console.Clear();
        Console.Write("Pomyślnie utworzono konto użytkownika. ");
                SaveUsersToTxt("users.txt");
        
        newUser.AccountInfo();
        
    }

    private void AccountInfo()
    {
        Console.Clear();
        Console.WriteLine($"Identyfikator użytkownika: {Id}, Imię: {Name}, Nazwisko: {Surname}, Twoje saldo {Balance} PLN");
    }
}
