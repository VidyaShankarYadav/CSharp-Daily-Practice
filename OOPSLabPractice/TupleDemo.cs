//Question 1: Tuple – Smallest and Largest Number
//Write a C# program to find the smallest and the largest of three numbers using a Tuple.
//Steps:
//1.Create a class named TupleDemo.
//2.Define a method GetMinMax that accepts three integer values and returns both the smallest and the largest number as a Tuple.
//3.	In the Main method, call GetMinMax with the values 45, 12 and 78.
//4.	Display the returned values.
//Expected Output:
//Smallest Number: 12
//Largest Number: 78

namespace OOPSLabPractice
{
    internal class TupleDemo
    {
        public (int, int) GetMinMax(int x, int y, int z)
        {
            int largest = (x > y)
                ? ((x > z) ? x : z) : ((y > z) ? y : z);
            int smallest = (x < y) ? ((x < z) ? x : z) : ((y < z) ? y : z);
            return (smallest, largest);
            
        }
        static void Main(string[] args)
        {
            TupleDemo gm = new TupleDemo();
            var (min, max) = gm.GetMinMax(10, 20, 270);
            Console.WriteLine(min+ " "+ max);

        }
    }
}
