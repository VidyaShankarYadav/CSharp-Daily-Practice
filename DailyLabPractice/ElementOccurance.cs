namespace DailyLabPractice
{
    internal class ElementOccurance
    {
        static void Main(string[] args)
        {
            //Console.Write("Enter the size of array: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            int[] arr = { 1, 2, 2, 3, 3, 4 };
            int n = arr.Length;
            bool[] visited = new bool[n];
            for (int i = 0; i < arr.Length; i++)
            {
                if (visited[i])
                    continue;
                int count = 1;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                        visited[j] = true;
                    }
                }
                Console.WriteLine($" {arr[i]} occured {count} times");
            }
        }
    }
}
