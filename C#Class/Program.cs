using C_Class;

int x = 10, y = 20;

// Delegate instance using lambda expression
Operation math = (a, b) => a / b;

//Console.WriteLine(math(x, y));


// Delegate instance using anonymous method
// Operation sum = delegate (int a, int b)
// {
//     return a + b;
// };

// Console.WriteLine(sum(x, y));

// Func<int, int, string> concat = (a, b) => a + $"{b}";

// Console.WriteLine(concat(x, y));


Banking bank = new Banking();

bank.OnDeposit += message => Console.WriteLine($"Deposit Event: {message}");
bank.OnWithdrawal += message => Console.WriteLine($"Withdrawal Event: {message}");
bank.OnBalanceCheck += message => Console.WriteLine($"Balance Check Event: {message}");

bank.Deposit(99.9m, "123456789");
//bank.Withdraw(50000, "123456789");
//bank.CheckBalance("123456789");
