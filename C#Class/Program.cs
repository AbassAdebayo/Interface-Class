

using C_Class;

BankAccountManager _bankManager = new BankAccountManager();


bool run = true;
while (run)
{
    Menu();
}


void Menu()
{
    Console.WriteLine("Welcome to the Banking App");
    Console.WriteLine("1. Create Account\n2. Deposit\n3. Withdraw\n4. Check Balance\n5. Exit");

    int choice;
    while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5)
    {
        Console.WriteLine("Enter valid choice (1-5):");
    }

    switch (choice)
    {
        case 1:
            _bankManager.AddAccount();
            Menu();
            break;
        case 2:
            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine()!;

            Console.Write("Enter Amount to Deposit: ");
            decimal amount = decimal.Parse(Console.ReadLine()!);

            _bankManager.Deposit(amount, accountNumber);
            Menu();
            break;
        case 3:
            Console.Write("Enter Account Number: ");
            accountNumber = Console.ReadLine()!;

            Console.Write("Enter Amount to Withdraw: ");
            amount = decimal.Parse(Console.ReadLine()!);

            _bankManager.Withdraw(amount, accountNumber);
            Menu();
            break;
        case 4:
            Console.WriteLine("Checking balance...");
            break;
        case 5:
            Console.WriteLine("Exiting...");
            run = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}


// using System.Security.Cryptography;

// var keyBytes = new byte[512];
// using(var rng = RandomNumberGenerator.Create())
// {
//     rng.GetBytes(keyBytes);

// }

// Console.WriteLine(Convert.ToBase64String(keyBytes));
