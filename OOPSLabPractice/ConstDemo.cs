namespace OOPSLabPractice
{
    internal class BankAccount
    {
        public double Balance;
        public static double Interest=5;


        public void Deposit(int id, double Balance)
        {
            Console.Write($"Deposite in Account {id}: ");
        }
        public void Display()
        {
            Balance += Balance * (Interest / 100);
            Console.WriteLine($" balance: {Balance}");
        }
        static void Main(string[] args)
        {
            BankAccount b1=new BankAccount();
            int balance=int.Parse(Console.ReadLine());
            b1.Deposit(1, balance);
            BankAccount b2=new BankAccount();
            Interest = 10;


        }
    }
        
}
