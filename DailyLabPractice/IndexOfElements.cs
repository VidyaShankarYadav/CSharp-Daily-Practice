namespace DailyLabPractice
{
    internal class IndexOfElements
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the size of array: ");
            int size = int.Parse(Console.ReadLine());
            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.Write("Enter Element To Search: ");
            int search = int.Parse(Console.ReadLine());
            for (int i = 0; i < size; i++)
            {
                if (arr[i]==search)
                    Console.WriteLine($"{search} found at {i}nd index");
            }
        }
    }
}
