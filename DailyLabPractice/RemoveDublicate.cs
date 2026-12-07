namespace DailyLabPractice
{
    internal class RemoveDublicate
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 3, 54, 54, 2, 2, 8 };
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        continue;
                    } 
                }
                Console.WriteLine(arr[i]);
            }
        }
    }
}
