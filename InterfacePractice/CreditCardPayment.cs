namespace InterfacePractice
{
    internal class CreditCardPayment : IPayment
    {
        public void Pay(double Ammount)
        {
            Console.WriteLine($"Payed {Ammount} using Credit Card");
        }
    }
    internal class UpiPayment : IPayment
    {
        public void Pay(double Ammount)
        {
            Console.WriteLine($"Payed {Ammount} using UPI ");
        }
    }
    internal class CashPayment : IPayment
    {
        public void Pay(double Ammount)
        {
            Console.WriteLine($"Payed {Ammount} using Cash ");
        }
        static void Main(string[] args)
        {
            IPayment p;
            Console.Write("Enter The payment mode:");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter the Payment Mode: ");
            double Ammount = double.Parse(Console.ReadLine());
            switch (id)
            {
                case 1:
                    p = new CreditCardPayment();
                    p.Pay(Ammount);
                    break;
                case 2:
                    p = new UpiPayment();
                    p.Pay(Ammount);
                    break;
                case 3:
                    p = new CashPayment();
                    p.Pay(Ammount);
                    break;

                default:
                    Console.WriteLine("Please enter the valid payment mode");
                    break;
            }
        }
    }
}
