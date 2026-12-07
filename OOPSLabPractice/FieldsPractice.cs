//using System.Reflection.Metadata;

//Question 7: Static, Constant, Non-Static and ReadOnly Fields Together
//Write a C# program with a class Fields that contains all four types of fields: a non-static field x, a static field y
//with the value 200, a constant field pi with the value 3.14f and a readonly field flag. Observe which fields can be
//modified and which cannot.
//Steps:
//1.Create a class Fields with the fields x (non-static int), y(static int with the value 200), pi (constant float with
//the value 3.14f) and flag (readonly bool).
//2.	Create a constructor that takes two parameters and assigns them to x and flag.
//3.	In the Main method, display y and pi, then change y to 500 and display it again.
//4.	Display a line of dashes to separate the output.
//5.	Create two objects: s1 with the values 50 and true, and s2 with the values 150 and false.
//6.	Display the values of x of both objects, then the values of flag of both objects.
//7.	Change x of s1 to 100 and x of s2 to 300, and display them again.
//8.	Write the lines that try to modify pi, and the flag of both objects, but keep them as comments, because constant
//and readonly fields cannot be modified.
//Expected Output:
//Static field y is: 200
//Constant field pi is: 3.14
//Modified static field y is: 500
//--------------------------------------------------
//Non - Static Fields: 50 150
//ReadOnly Fields: True False
//Modified Non-Static Fields: 100 300





namespace OOPSLabPractice
{
    internal class Company
    {
        public int x;
        static int y = 200;
        const float pi = 3.14f;
        readonly bool flag;
        public Company(bool flag, int x)
        {
            this.flag= flag;
            this.x = x;
        }
        static void Main(string[] args)
        {
            
            Console.WriteLine($"Static Field y: {y}");
            y = 200;
            Console.WriteLine($"Modified Static field y: {y}");
            Console.WriteLine($"Constant Fieldpi: {pi}\n");

            Console.WriteLine("-------------------------------\n");

            Company c = new Company(true, 50);
            Company c1 = new Company(false, 150);
            Console.WriteLine($"Non-Static Field: {c.x}, {c1.x}");
            Console.WriteLine($"Readonly Field: {c.flag}, {c1.flag}");
            c.x = 100;
            c1.x = 300;
            Console.WriteLine($"Modified Non-Static field: {c.x}, {c1.x}");


        }
    }
   
}
