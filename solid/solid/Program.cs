namespace solid
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            BankAccount bankAccount = new BankAccount(6578021);
            bankAccount.Deposit(5000);
            bankAccount.Withdraw(300);

            bankAccount.PrintStatement();

            MailSender mailSender = new MailSender();
            mailSender.SendEmail("amamaurya123@gmai.com");
        }
    }
}
