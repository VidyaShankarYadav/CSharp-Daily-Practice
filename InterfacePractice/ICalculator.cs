namespace InterfacePractice
{
    internal interface ICalculator
    {
        void Add();
        void Sub();
    }
    internal class BasicCalculator:ICalculator
    {
        public double num1, num2;
        public BasicCalculator(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }

        public void Add()
        {
            Console.WriteLine($"Sum: {num1+num2}");
        }

        public void Sub()
        {
            Console.WriteLine($"difference is: {num1-num2}");
        }
        static void Main(string[] args)
        {
            ICalculator i;
            i = new BasicCalculator(19, 230);
            i.Sub(); i.Add();
        }
    }
}
