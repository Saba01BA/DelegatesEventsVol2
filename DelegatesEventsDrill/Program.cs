namespace DelegatesEventsDrill
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var account = new Account(200);
            account.LowBalanceAllert += message => Console.WriteLine(message);

            account.Withdraw(101);


        }
    }
}
