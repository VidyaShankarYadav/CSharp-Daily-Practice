//Question 1: Static Field vs Non-Static Fields (Employee)
//Problem Statement:
//Write a C# program to understand the difference between a static field and non-static fields. Create a class named Employee with one static field to store the company name and two non-static fields to store the employee id and employee name.
//Steps:
//1.Create a class Employee with a static field CompanyName, and non-static fields EmpId and EmpName.
//2.In the Main method, store the company name as "NareshIT" using the class name.
//3.Create two instances of the Employee class.
//4.Assign different employee ids and names to each instance.
//5.Display the details of both employees along with the company name.
//Expected Output:
//Company Name : NareshIT
//Employee Id   : 101
//Employee Name : Ravi

//Company Name : NareshIT
//Employee Id   : 102
//Employee Name : Sita

namespace OOPSLabPractice
{
    internal class StaticConstructor
    {
       static string? companyname;
        string? ename;
        int? id;
        public void PrintDetail()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Company Name: {companyname}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Employee Name: {ename}");
            Console.WriteLine($"Employee Id: {id}");
        }
        static void Main(string[] args)
        {
            StaticConstructor s1= new StaticConstructor();
            StaticConstructor s2= new StaticConstructor();
            companyname = "NareshIt";
            s1.ename = "Ravi";
            s1.id = 101;
            s1.PrintDetail();
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine("-----------------------");
            Console.ForegroundColor= ConsoleColor.White;

            s2.ename = "Sita";
            s2.id = 102;
            s2.PrintDetail();

        }
    }
}
