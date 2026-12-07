namespace DailyLabPractice
{
    internal class FindElement
    {
        static void Main(string[] args)
        {
            int[] arr = new int[6];
            for (int i = 0; i < 6; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.Write("Enter The Element To search: ");
            int search = int.Parse(Console.ReadLine());
            int count = 0;

            for (int i = 0; i < 6; i++)
            {
                if (arr[i] == search)
                    count++;
            }
            Console.WriteLine($"{search} occured {count} times");

        }
    }
}
