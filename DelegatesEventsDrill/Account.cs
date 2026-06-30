using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatesEventsDrill
{
    public class Account
    {
        private decimal _balance{ get; set; }
        public decimal Balance => _balance;
        public Account(decimal balance)
        {
            _balance = balance;
        }
        public void Withdraw(decimal amount)
        {
            _balance -= amount;
            Console.WriteLine($"Withraw: {amount};\nAccount Balance: {_balance}.");
            if(_balance<100) 
                LowBalanceAllert?.Invoke("\n=======================\nBalance is lower than 100\n=======================");
        }

        public event Action<string> LowBalanceAllert;

    }
}
