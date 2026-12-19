namespace PropertiesPractice
{
    internal class Account
    {
        bool _Status;
        double _Balance;
        public Account()
        {
            _Status =true;
            _Balance =5000;
        }
        //public bool Status
        //{
        //    get { }
        //    set { }
        //}
        public double Balance
        {
            get
            {
                if (_Status)
                    return _Balance;
                else
                    return 0;
            }
            set
            {
                if (_Status)
                    _Balance += value;
            }
        }

    }
    internal class TestAccount
    {
        static void Main(string[] args)
        {
            Account a = new Account();
            a.Balance = 2000;
            Console.WriteLine(a.Balance);
        }
    }
}
