namespace InheritancePoly
{
    internal class Employee
    {
        public int EmpId;
        public string? EmpName;
        public double? EmpSal;

        public Employee(int EmpId,string EmpName,double EmpSal)
        {
            this.EmpId = EmpId;
            this.EmpName = EmpName;
            this.EmpSal = EmpSal;
        }

        public Employee(Employee emp)
        {
            EmpId = emp.EmpId;
            EmpName= emp.EmpName;
            EmpSal= emp.EmpSal;
        }
        public void IncreaseSal(double Ammount)
        {
            Console.WriteLine($"Employee ID: {EmpId}\nEmployee Name: {EmpName}\nSalary: {EmpSal+Ammount}");
        }
        public void Print()
        {
            Console.WriteLine($"Employee ID: {EmpId}\nEmployee Name: {EmpName}\nSalary: {EmpSal}");
        }
        static void Main(string[] args)
        {
            Console.Write("ENter Employee ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("ENter Employee Name: ");
            string name = (Console.ReadLine());
            Console.Write("ENter Employee Salary: ");
            double sal =double.Parse(Console.ReadLine());
            Console.Write("ENter Ammount to add: ");
            double Ammount = double.Parse(Console.ReadLine());

            Employee e = new Employee(id, name, sal);
            Console.WriteLine("Original Object (e1)\n");
            e.Print();

            Console.WriteLine("Copied Object (e2)");
            Employee e2 = new Employee(id, name, sal);
            Console.WriteLine("Copied Object  (e2) after increasing the salary\n");
            e2.IncreaseSal(Ammount);

        }
    }
}
