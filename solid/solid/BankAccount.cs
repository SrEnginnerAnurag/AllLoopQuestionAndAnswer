using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solid
{
    internal class BankAccount
    {
        /*
          Single Responsibility Principle (SRP) ek SOLID principle hai jo kehta hai ki ek class ko sirf ek kaam karna chahiye aur uske paas ek hi reason hona chahiye change hone ka. Matlab, agar aapki class ek se zyada responsibilities ko handle karti hai, to usko break karna chahiye taaki har class apne ek specific kaam ko handle kare.

           Ab hum apne BankAccount example ko dekhte hain aur samajhte hain ki yahan SRP kaise apply kiya gaya hai.   

        
            BankAccount Class ka Role:
                        BankAccount class sirf ek responsibility ko handle karti hai — account ke balance ko manage karna.

       Is class ka kaam deposit aur withdrawal operations ko handle karna hai.

       Yeh class apni transactions ko track karti hai, lekin transaction ko display karna (statement print karna) ya errors ko log karna, ya email bhejna, yeh sab uski responsibility nahi hai.
     */


        public int AccountNumber { get; private set; }
        public double Balance { get; private set; }
        private List<string> Transactions = new List<string>();

        public BankAccount(int accountNumber)
        {
            AccountNumber = accountNumber;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            Transactions.Add($"Deposited ${amount}. New Balance: ${Balance}");
        }
        public void Withdraw(double amount)
        {
            Balance -= amount;
            Transactions.Add($"Withdrew ${amount}. New Balance: ${Balance}");
        }
        public void PrintStatement()
        {
            Console.WriteLine($"Statement for Account: {AccountNumber}");
            foreach (var transactionData in Transactions)
            {
                Console.WriteLine($"This is the  your Transation history : {transactionData}");
            }
        }
    }

    public class MailSender
    {
        public void SendEmail(string SendEmail)
        {
            // Code for sending email (Not implemented here)
            Console.WriteLine($" your account eamil is --> {SendEmail}");
        }
    }
}
