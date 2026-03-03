using System;
using BankSystem;

class Program
{
    static void Main()
    {
        // Setup initial account
        BankAccount myAccount = new BankAccount("Alex Rivera", "123-456", 1000.00m);
        
        Console.WriteLine("--- Initial Summary ---");
        Console.WriteLine(myAccount.GetAccountSummary());

        // Sub-Question 3: Simulate 5 operations [cite: 12]
        Console.WriteLine("\nExecuting 5 Transactions...");
        
        myAccount.Deposit(500);    // Op 1
        myAccount.Withdraw(200);   // Op 2
        myAccount.Deposit(-50);    // Op 3 (Negative test)
        myAccount.Withdraw(2000);  // Op 4 (Overdraft test)
        myAccount.Deposit(150);    // Op 5

        Console.WriteLine("\n--- Final Summary ---");
        Console.WriteLine(myAccount.GetAccountSummary());
    }
}