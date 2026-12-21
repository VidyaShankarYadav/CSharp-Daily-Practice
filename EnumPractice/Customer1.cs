namespace EnumPractice
{
    internal class Customer1
    {
        bool _status = true;
        double _balance = 5000;
        public double Balance
        {
            get
            {
                if (_status)
                    return _balance;
                else
                    return 0;
            }
            set
            {
                if (_status && value >= 500)
                {
                    _balance = value;
                }
            }
        }
        static void Main(string[] args)
        {
            Customer1 c1 = new Customer1();
            //c1._status = true;
            c1.Balance -= 4500;
            Console.WriteLine(c1.Balance);
        }
    }
}
