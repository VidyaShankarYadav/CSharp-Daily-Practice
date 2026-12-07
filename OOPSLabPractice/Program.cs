namespace OOPSLabPractice
{
    //internal class Program
    //{
    //    public void Math(ref int x)
    //    {
    //        int result = x + 5;
    //        x = result;
    //    }
    //    public void Math2(int x, out int y)
    //    {
    //        y = x + 5;
    //    }
    //    static void Main()
    //    {
    //        Program p = new Program();
    //        p.Math2(10, out int yresult);
    //        Console.WriteLine(yresult);
    //        Console.WriteLine("-----------------------------------");
    //        int y = 10;
    //        p.Math(ref y);
    //        Console.WriteLine(y);
    //    }
    //}


    class Program
    {
        public static void Calculate(int a, int b, out int sum, out int product, out int diffrerence, out double quotient)
        {
            sum = a + b;
            product = a * b;
            diffrerence = a - b;
            quotient = a / b;
        }

        static void Main()
        {
            Program p = new Program();
            Program.Calculate(20, 10, out int sum1, out int product1, out int diffrerence1, out double quotient1);
            Console.WriteLine($"{sum1},{product1}{diffrerence1}{quotient1}");
        }
    }
}

