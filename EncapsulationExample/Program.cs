namespace EncapsulationExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            account.Deposit(100); //valid
            account.Withdraw(40); //valid

            Console.WriteLine(account.Balance); //valid

            //invalid account.Balance = 1000;
        }
    }
}
