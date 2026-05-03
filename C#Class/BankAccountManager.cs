using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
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
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }
            if (amount < 100)
            {
                Console.WriteLine("Deposit amount below minimum (100).");
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(connectionStrings))
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = $"UPDATE BankAccounts SET AccountBalance = AccountBalance + @Amount WHERE AccountNumber = @AccountNumber";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                            command.Parameters.AddWithValue("@Amount", amount);
                            var rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                Console.WriteLine("Account not found. Deposit failed.");
                                return;
                            }
                            transaction.Commit();
                            Console.WriteLine("Deposit successful.");

                        }
                    }
                    catch (DbException ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("Error occurred while processing deposit.", ex.Message);
                    }

                }
                connection.Close();
            }
        }

        public void Withdraw(decimal amount, string accountNumber)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return;
            }
            if (amount < 100)
            {
                Console.WriteLine("Withdrawal amount below minimum (100).");
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(connectionStrings))
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = $"SELECT AccountBalance FROM BankAccounts WHERE AccountNumber = @AccountNumber";
                        decimal currentBalance;

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                            var result = command.ExecuteScalar();

                            if (result is null)
                            {
                                Console.WriteLine("Account not found.");
                                return;
                            }

                            currentBalance = Convert.ToDecimal(result);

                        }

                        if (amount > currentBalance)
                        {
                            Console.WriteLine("Insufficient funds for withdrawal.");
                            return;
                        }

                        string updateQuery = $"UPDATE BankAccounts SET AccountBalance = AccountBalance - @Amount WHERE AccountNumber = @AccountNumber";
                        using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@Amount", amount);
                            updateCommand.Parameters.AddWithValue("@AccountNumber", accountNumber);
                            var rowsAffected = updateCommand.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                transaction.Commit();
                                Console.WriteLine("Withdrawal successful.");
                            }
                            else
                            {
                                transaction.Rollback();
                                Console.WriteLine("Withdrawal failed. Please try again.");
                            }
                        }

                    }
                    catch (DbException ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("Error occurred while processing withdrawal.", ex.Message);
                    }

                }
            }
        }

        private string GenerateAccountNumber()
        {
            Random random = new Random();
            string accountNumber = random.Next(100000000, 999999999).ToString();
            return accountNumber;
        }
    }
}