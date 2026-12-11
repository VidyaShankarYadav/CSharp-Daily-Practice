namespace InterfacePractice
{
    internal interface IEmployee
    {
        void Salary();
    }
    internal class FullTimeEmp:IEmployee
    {
        public double MonthSal;
        public FullTimeEmp(double MonthSal)
        {
            this.MonthSal = MonthSal;
        }

        public void Salary()
        {
            Console.WriteLine($"Employee Annual salary: {MonthSal*12}");
        }
        static void Main(string[] args)
        {
            Console.Write("Enter Employee Monthly Salary: ");
            double m = double.Parse(Console.ReadLine());
            FullTimeEmp f = new FullTimeEmp(m);
            f.Salary();
        }
    }
}
