namespace DailyLabPractice
{
    internal class Employee
    {
        public int? id;
        public double? salary;
        public string? name;
        public bool? status;

        public Employee GetEmp(int id)
        {
            Employee obj = new Employee();
            obj.id = 101;
            obj.name = "Aman";
            obj.salary = 54670.00;
            obj.status = false;

            return obj;
        }

        public void PrintDetail(Employee e)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("---------------Emploee Detail----------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Employee id : " + e.id);
            Console.WriteLine("Employee name: " + e.name);
            Console.WriteLine("Employee Salary: " + e.salary);
            if (status == true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Status is Active");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Status is In-Active");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

    }


    internal class TeastEmoloyee
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            //Employee E1 = emp.GetEmp(101);
            //emp.PrintDetail(E1);
            emp.PrintDetail(emp.GetEmp(101));
        }
    }
}
