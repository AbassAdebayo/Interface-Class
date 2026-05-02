using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace C_Class
{
    public class BankAccountManager : IBankAccountManager
    {
        private readonly string connectionStrings = "Server=localhost;Database=banking_app;User ID=root;Password=DefinedCodes;";
        public void AddAccount()
        {
            Console.Write("Enter Account Name: ");
            string accountName = Console.ReadLine()!;

            Console.Write("Enter Account Type: ");
            string accountType = Console.ReadLine()!;

            Console.Write("Enter Phone Number: ");
            string phoneNumber = Console.ReadLine()!;

            BankAccount account = new BankAccount
            {
                AccountName = accountName,
                AccountType = accountType,
                PhoneNumber = phoneNumber
            };
            using MySqlConnection connection = new MySqlConnection(connectionStrings);
            connection.Open();

            string query = $"INSERT INTO BankAccounts (AccountNumber, AccountBalance, AccountName, AccountType, PhoneNumber) VALUES (@AccountNumber, @AccountBalance, @AccountName, @AccountType, @PhoneNumber)";
            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountNumber", GenerateAccountNumber());
            command.Parameters.AddWithValue("@AccountBalance", 0.00m);
            command.Parameters.AddWithValue("@AccountName", account.AccountName);
            command.Parameters.AddWithValue("@AccountType", account.AccountType);
            command.Parameters.AddWithValue("@PhoneNumber", account.PhoneNumber);
            command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine(" Account inserted successfully.");

        }

        public void CheckBalance(string accountNumber)
        {
            throw new NotImplementedException();
        }

        public void Deposit(decimal amount, string accountNumber)
        {
            throw new NotImplementedException();
        }

        public void Withdraw(decimal amount, string accountNumber)
        {
            throw new NotImplementedException();
        }

        private string GenerateAccountNumber()
        {
            Random random = new Random();
            string accountNumber = random.Next(100000000, 999999999).ToString();
            return accountNumber;
        }
    }
}