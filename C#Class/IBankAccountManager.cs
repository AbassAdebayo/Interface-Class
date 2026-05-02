using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C_Class
{
    public interface IBankAccountManager
    {
        public void AddAccount();
        public void Deposit(decimal amount, string accountNumber);
        public void Withdraw(decimal amount, string accountNumber);
        public void CheckBalance(string accountNumber);

    }
}