//Question 3
//Write a C# program to create a class Student with two members: int id and string name, and a method Display() that prints them. Create two instances s1 and s2 and test that they have separate memory.
//Steps:
//1.Assign 101 and "Ravi" to s1, and 102 and "Sita" to s2.
//2.	Call Display() on both instances.
//3.	Change the name of s1 to "Kiran" and call Display() on both instances again.
//Expected Output:
//101 Ravi
//102 Sita
//101 Kiran
//102 Sita

namespace OOPSLabPractice
{
    internal class ConstructorPractice
    {
        int? id;
        string? name;
        public void Display()
        {
            id = 101;
            name = "Aman";
            Console.WriteLine(id);
            Console.WriteLine(name);
        }

        static void Main(string[] args)
        {
            ConstructorPractice cp=new ConstructorPractice();
            cp.Display();
        }
    }
}
