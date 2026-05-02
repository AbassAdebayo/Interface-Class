

using C_Class;

BankAccountManager _bankManager = new BankAccountManager();


bool run = true;
while(run)
{
    Menu();
}


void Menu()
{
    Console.WriteLine("Welcome to the Banking App");
    Console.WriteLine("1. Create Account\n2. Deposit\n3. Withdraw\n4. Check Balance\n5. Exit");

    int choice;
    while(!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5)
    {
        Console.WriteLine("Enter valid choice (1-5):");
    }

    switch(choice)
    {
        case 1:
            _bankManager.AddAccount();
            Menu();
            break;
        case 2:
            Console.WriteLine("Depositing...");
            break;
        case 3:
            Console.WriteLine("Withdrawing...");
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

