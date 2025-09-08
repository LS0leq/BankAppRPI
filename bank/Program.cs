using System;
using bank;

class Program
{
    
    static void Main()
    {
        bool isLogged = false;
        int id = 0;
        string password="";
        Console.Write("Witaj w naszym banku");
        BankUser.LoadUsersFromTxt("users.txt");

        while (true)
        {
            if (isLogged)
            {
                isLogged = BankUser.Login(id, password);
            }
            else
            {
                Console.Write("Aby się zalogować wybierz '1', aby utworzyć konto wybierz '2'");
                string input = Console.ReadLine();
                if (input == "1")
                {
                    Console.Write("Podaj identyfikator użytkownika: ");
                    id = int.Parse(Console.ReadLine());
                    Console.Write("Podaj hasło: ");
                    password = Console.ReadLine();   
                    BankUser.Login(id, password);
                    isLogged = BankUser.Login(id, password);
                }

                if (input == "2")
                {
                    Console.Write("Podaj imię: ");
                    string name = Console.ReadLine();
                    Console.Write("Podaj nazwisko: ");
                    string surname = Console.ReadLine();
                    Console.Write("Podaj hasło: ");
                    password = Console.ReadLine();
                    BankUser.Register(name, surname, password);

                }
            }
        }
    }
}