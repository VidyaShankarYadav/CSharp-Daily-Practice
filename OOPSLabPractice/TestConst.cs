//Question 3: Single Copy of a Static Field (Circle)
//Problem Statement:
//Write a C# program to prove that a static field has only one copy that is shared by all instances,
//whereas every instance has its own copy of a non-static field. Create a class named Circle with a
//static field for the value of PI and a non-static field for the radius.
//Steps:
//1.Create a class Circle with a static field PI and a non-static field Radius.
//2.	In the Main method, assign the value 3.14 to PI using the class name.
//3.Create three instances of the Circle class and assign the radius values 2, 5 and 7 to them.
//4.	Calculate and display the area of each circle using the shared PI value.
//Expected Output:
//Area of Circle 1 : 12.56
//Area of Circle 2 : 78.5
//Area of Circle 3 : 153.86

namespace OOPSLabPractice
{
    internal class TestConst
    {
        static float pi;
        static int count = 0;
        float radius;
        public TestConst()
        {
            count++;
        }
        public void Area()
        {
            float circlearea = pi * radius*radius;
            Console.WriteLine($"area of circle {count} is {circlearea}");
        }
        static void Main(string[] args)
        {
            pi = 3.14f;

            TestConst t = new TestConst();
            t.radius = 2;
            t.Area();

            TestConst t1 = new TestConst();
            t1.radius = 5;
            t1.Area();

            TestConst t2 = new TestConst();
            t2.radius = 7;
            t2.Area();

        }
    }
}
