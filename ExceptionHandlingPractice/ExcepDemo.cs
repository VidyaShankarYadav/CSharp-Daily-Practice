namespace ExceptionHandlingPractice
{
    internal class ExcepDemo
    {
        static void Main(string[] args)
        {
            //Console.Write("Enter First Number: ");
            //int x = int.Parse(Console.ReadLine());

            //Console.Write("Enter Second Number: ");
            //int y = int.Parse(Console.ReadLine());

            //int z = x / y;
            //Console.WriteLine("the division of two number is: " + z);

            try
            {
                int[] arr = { 70, 80, 90 };
                for (int i = 0; i <= arr.Length; i++)
                {
                    Console.WriteLine(arr[i]);
                }
            }
            //try
            //{
            //    Console.Write("Enter First Number: ");
            //    int x = int.Parse(Console.ReadLine());

            //    Console.Write("Enter Second Number: ");
            //    int y = int.Parse(Console.ReadLine());
            //    if (y == 4)
            //        return;

            //    int z = x / y;
            //    Console.ForegroundColor = ConsoleColor.Green;
            //    Console.WriteLine("the division of two number is: " + z);
            //    Console.ForegroundColor = ConsoleColor.White;

            //}
            catch (DivideByZeroException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("any number cannt be divided by zero");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("please provide an integer value");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("please provide the number within the integer range");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.WriteLine("End of program");
        }
    }
}
