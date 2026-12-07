namespace DailyLabPractice
{
    internal class SumAndAverage
    {
        static void Main(string[] args)
        {
            int[] arr = { 2,3 };
            double sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            double average = sum/arr.Length;
            Console.WriteLine($"Sum is {sum}");
            Console.WriteLine($"Average is {average}");
        }
    }
}
