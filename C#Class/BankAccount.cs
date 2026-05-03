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




    }
}