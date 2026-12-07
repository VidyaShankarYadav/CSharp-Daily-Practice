//Question 4: Initialization of Static and Non-Static Fields (Student)
//Problem Statement:
//Write a C# program to observe when static fields and non-static fields get initialized. Create a class named Student with a static field initialized with the college name at the time of declaration, and non-static fields for the student id and student name, which are initialized through a constructor.
//Steps:
//1.Create a class Student with a static field CollegeName(initialized with "ABC College") and non-static fields StudentId and StudentName.
//2.	Use a constructor to initialize StudentId and StudentName.
//3.	In the Main method, display the college name before creating any instance (without creating an instance of the class).
//4.Create two instances of the Student class with different values.
//5.Display the details of both students along with the college name.
//Expected Output:
//College Name : ABC College
 
//Student Id   : 1
//Student Name : Anil
//College Name : ABC College
 
//Student Id   : 2
//Student Name : Priya
//College Name : ABC College

namespace OOPSLabPractice
{
    internal class StudentConst
    {
        static string college = "ABC College";
        int? id;
        string? name;

        public StudentConst(int id, string name)
        {
            this.id = id;
            this.name = name;
            Console.WriteLine($"College Name: {college}");
            Console.WriteLine($"Student id: {id}");
            Console.WriteLine($"Sudent Name:{name}\n");
        }
        public 
        static void Main(string[] args)
        {
            Console.WriteLine($"college name: {college} \n");
            StudentConst sc1 = new StudentConst(101, "Suresh");
            StudentConst sc2 = new StudentConst(102, "Piya");
        }
    }
}
