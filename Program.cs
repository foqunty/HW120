using System;
using System.Collections.Generic;
using System.Globalization;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

class Transaction
{
    public string Type { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    public Transaction(string type, decimal amount)
    {
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
    }
}

class Account
{
    public string Owner { get; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; }
    private List<Transaction> transactions = new List<Transaction>();

    public Account(string owner, DateTime openedOn)
    {
        Owner = owner;
        OpenedOn = openedOn;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0.");
        }
        Balance += amount;
        transactions.Add(new Transaction("Deposit", amount));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0.");
        }
        if (amount > Balance)
        {
            throw new InsufficientBalanceException("Not enough balance.");
        }
        Balance -= amount;
        transactions.Add(new Transaction("Withdraw", amount));
    }

    public int GetDaysOpen()
    {
        TimeSpan openFor = DateTime.Now - OpenedOn;
        return openFor.Days;
    }

    public void PrintStatement()
    {
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Opened on: {OpenedOn.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)} ({GetDaysOpen()} days open)");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
        }
        foreach (Transaction t in transactions)
        {
            string date = t.Date.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            string amount = t.Amount.ToString("F2", CultureInfo.InvariantCulture);
            Console.WriteLine($"{date}  {t.Type}  {amount}");
        }

        Console.WriteLine($"Balance: {Balance.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}

class Program
{
    static decimal ReadAmount()
    {
        Console.Write("Amount: ");
        string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        return decimal.Parse(input, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }

    static void Main()
    {
        string owner = "";
        while (owner == "")
        {
            Console.Write("Owner: ");
            string? input = Console.ReadLine();
            if (input == null) return;

            owner = input.Trim();
            if (owner == "")
                Console.WriteLine("Name cannot be empty, again.");
        }

        DateTime openedOn;
        while (true)
        {
            Console.Write("Opened on (dd.MM.yyyy): ");
            string? input = Console.ReadLine();
            if (input == null) return;

            if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out openedOn)
                && openedOn <= DateTime.Now)
                break;

            Console.WriteLine("Not a valid past date, again.");
        }

        Account account = new Account(owner, openedOn);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 Deposit");
            Console.WriteLine("2 Withdraw");
            Console.WriteLine("3 Statement");
            Console.WriteLine("0 Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();
            if (choice == null) return;

            try
            {
                switch (choice.Trim())
                {
                    case "1":
                        account.Deposit(ReadAmount());
                        Console.WriteLine("Deposit done.");
                        break;
                    case "2":
                        account.Withdraw(ReadAmount());
                        Console.WriteLine("Withdraw done.");
                        break;
                    case "3":
                        account.PrintStatement();
                        break;
                    case "0":
                        Console.WriteLine("Bye!");
                        return;
                    default:
                        Console.WriteLine("Choose 1, 2, 3 or 0.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Not a number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is too big.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Amount must be greater than 0.");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
