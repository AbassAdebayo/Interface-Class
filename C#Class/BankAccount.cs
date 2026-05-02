using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public delegate void TransactionHandler(string message);
namespace C_Class
{
    public class BankAccount
    {
        public event TransactionHandler OnWithdrawal;
        public event TransactionHandler OnDeposit;
        public event TransactionHandler OnBalanceCheck;


        public int Id { get; set; }
        private decimal Balance;
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public string PhoneNumber { get; set; }




        public void Deposit(decimal amount, string accountNumber)
        {
            AccountNumber = accountNumber;
            if (amount <= 0)
            {
                OnDeposit?.Invoke("Deposit amount must be positive.");
                return;
            }
            if (amount < 100)
            {
                OnDeposit?.Invoke("Deposit amount below minimum (100).");
                return;
            }

            Balance += amount;
            OnDeposit?.Invoke($"Deposited {amount:C}. to AccountNumbr {AccountNumber}");
        }

        public void Withdraw(decimal amount, string accountNumber)
        {
            AccountNumber = accountNumber;
            if (amount <= 0)
            {
                OnWithdrawal?.Invoke("Withdrawal amount must be positive.");
                return;
            }

            if (amount < 100)
            {
                OnWithdrawal?.Invoke("Withdrawal amount below minimum (100).");
                return;
            }
            if (amount > Balance)
            {
                OnWithdrawal?.Invoke("Insufficient funds for withdrawal.");
                return;
            }
            Balance -= amount;
            OnWithdrawal?.Invoke($"Withdrew {amount:C}. from AccountNumbr {AccountNumber}");
        }

        public void CheckBalance(string accountNumber)
        {
            AccountNumber = accountNumber;
            OnBalanceCheck?.Invoke($"Current balance for AccountNumbr {AccountNumber} is {Balance:C}.");
        }
    }
}