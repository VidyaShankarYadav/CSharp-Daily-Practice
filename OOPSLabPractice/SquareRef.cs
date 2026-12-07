//Question 4: ref Parameter – Square of a Number
//Write a C# program to find the square of a number using the ref keyword, so that the same variable holds the square after the method call.
//Steps:
//1.Create a class named RefSquare.
//2.Define a method Square that accepts an integer parameter using the ref keyword and replaces its value with the square of that number.
//3.	In the Main method, declare an integer variable with the value 7.
//4.	Display the value before calling the method, call the method, and display the value again.
//Expected Output:
//Value before method call: 7
//Value after method call: 49

namespace OOPSLabPractice
{
    internal class SquareRef
    {

        public void Square(ref int i)
        {
            int result = i * i;
            i = result;
        }
        static void Main(string[] args)
        {
            SquareRef s = new SquareRef();
            int y = 10;
            s.Square(ref y);
            Console.WriteLine(y);
        }
    }
}
