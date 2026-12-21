namespace EnumPractice
{
    internal class Customer
    {
        bool _status = true;
        string _name = "John";

        public string Name
        {
            get { return _name; }
            set
            {
                if (_status)
                {
                    _name = value;
                }
            }
        }
        static void Main(string[] args)
        {
            Customer c = new Customer();
            c.Name += " smith";
            Console.WriteLine(c.Name);
        }
    }
}
