namespace OOPSLabPractice
{
    internal class SwapNumber
    {
        public static void Swap(ref int num1, ref int num2)
        {
            int a = num2;
            int b = num1;
            num1 = a;
            num2 = b;
        }
        static void Main()
        {
            //Console.Write("Enter num1: ");
            //int num1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter num2: ");
            //int num2 = int.Parse(Console.ReadLine());
            //Console.WriteLine($"Before Swapping: num1= {num1}, num2={num2}");
            int num1=10;
            int num2=20;

            SwapNumber.Swap(ref num1, ref num2);
            Console.WriteLine($"After Swapping: num1= {num1}, num2={num2}");
        }
    }
}
