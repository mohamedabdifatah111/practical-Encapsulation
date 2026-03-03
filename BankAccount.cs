using System;

namespace BankSystem
{
    public class BankAccount
    {
        // Requirements: Create a BankAccount class [cite: 5]
        public string AccountName { get; private set; }
        public string AccountNumber { get; private set; }
        
        // Requirement: Balance must be private [cite: 6]
        private decimal _balance;

        public BankAccount(string name, string number, decimal initialBalance)
        {
            AccountName = name;
            AccountNumber = number;
            _balance = initialBalance;
        }

       // Requirement: Allow deposit through public methods [cite: 7]
        // Sub-Question 1: Prevent deposits of negative values [cite: 10]
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Deposit must be positive.");
                return;
            }
            _balance += amount;
            Console.WriteLine($"Deposited: {amount:C}");
        }

        // Requirement: Allow withdrawal and prevent negative balance [cite: 7, 8]
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Withdrawal must be positive.");
            }
            else if (amount > _balance)
            {
                Console.WriteLine("Error: Insufficient funds.");
            }
            else
            {
                _balance -= amount;
                Console.WriteLine($"Withdrew: {amount:C}");
            }
        }

        // Sub-Question 2: Formatted account summary [cite: 11]
        public string GetAccountSummary()
        {
            return $"Account: {AccountName} | Number: {AccountNumber} | Balance: {_balance:C}";
        }
    }
}