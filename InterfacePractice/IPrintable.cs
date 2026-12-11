namespace InterfacePractice
{
    internal interface IPrintable
    {
        void Print();
    }
    internal class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Message is printing");
        }
        static void Main(string[] args)
        {
            Report r = new Report();
            r.Print();
        }
    }
}
