
//Question 3: Tuple – Student Details
//Write a C# program that returns the name, age and marks of a student from a method using a Tuple.
//Steps:
//1.Create a class named StudentTuple.
//2.Define a method GetStudent that returns the student name (string), age (int) and marks (double) as a Tuple.
//3.	In the Main method, call the method and store the returned values.
//4.	Display the student details.
//Expected Output:
//Name: Ravi
//Age: 21

namespace OOPSLabPractice
{
    internal class TupleStudent
    {
        public (string,int,double) StudentTuple()
        {
            string name = "Aman";
            int age = 24;
            double marks = 343.54;
            return(name, age, marks);
        }
        static void Main(string[] args)
        {
            TupleStudent ts= new TupleStudent();
            var(name,age,marks)=ts.StudentTuple();
            Console.WriteLine("name:"+name);
            Console.WriteLine("age:"+age);
            Console.WriteLine("marks:"+marks);
        }
    }
}
