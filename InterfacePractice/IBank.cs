namespace InterfacePractice
{
    internal interface IBank
    {
        void Deposit();
        void CheckBalance();
    }
    internal class SavingAccount:IBank
    {
        public double OpenBal, DepositBal;
        public SavingAccount(double OpenBal, double DepositBal)
        {
            this.DepositBal = DepositBal;
            this.OpenBal = OpenBal;
        }
        public void Deposit()
        {
            Console.WriteLine($" Rs.{DepositBal} Deposited");
        }
        public void CheckBalance()
        {
            Console.WriteLine($"Current Balance: {OpenBal+DepositBal}");
        }
        static void Main(string[] args)
        {
            Console.Write("Enter opening Balance: ");
            double OpenBal = double.Parse(Console.ReadLine());
            Console.Write("Enter depsit Balance: ");
            double DepositBal = double.Parse(Console.ReadLine());
            SavingAccount s = new SavingAccount(OpenBal, DepositBal);
            s.Deposit();
            s.CheckBalance();
        }
    }
}
