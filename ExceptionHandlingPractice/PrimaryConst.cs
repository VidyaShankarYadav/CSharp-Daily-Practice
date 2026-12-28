namespace ExceptionHandlingPractice
{
    internal class Account(string _owner, double _balance)
    {
        public string Owner
        {
            get { return _owner; }
            set { _owner = value; }
        }
        public double Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }
    }
    internal class TestAccount
    {
        static void Main(string[] args)
        {
            Account a = new Account("Aman", 5544.00);
            Console.WriteLine(a.Balance);
        }
    }
}
