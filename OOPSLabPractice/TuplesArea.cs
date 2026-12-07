//Question 2: Tuple – Area and Perimeter of a Rectangle
//Write a C# program to calculate the area and perimeter of a rectangle and return both values from a single method using a Tuple.
//Steps:
//1.Create a class named RectangleTuple.
//2.Define a method GetAreaPerimeter that accepts length and width and returns the area and perimeter together as a Tuple.
//3.	In the Main method, call the method with length 10 and width 5.
//4.	Display the area and perimeter.
//Expected Output:
//Area: 50
//Perimeter: 30

namespace OOPSLabPractice
{
    internal class TuplesArea
    {
        public (double,double) Rectangle(double length,double breadth)
        {
            double area = length * breadth;
            double perimeter = 2 * (length + breadth);
            return(area, perimeter);
        }
        static void Main(string[] args)
        {
            TuplesArea ta=new TuplesArea();
            var (area1, perimeter1) = ta.Rectangle(20, 30);
            Console.WriteLine("area: "+ area1);
            Console.WriteLine("perimeter: "+ perimeter1);
        }
    }
}
