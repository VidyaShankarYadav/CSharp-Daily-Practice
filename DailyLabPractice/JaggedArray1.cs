namespace DailyLabPractice
{
    internal class JaggedArray1
    {
        static void Main(string[] args)
        {
            int[][] arr = {
                        new int[4]{22,25,27,28},
                        new int[3]{14,12,16},
                        new int[5]{2,3,45,65,6}
            };
            for(int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j]+ " ");
                }
                Console.WriteLine();
            }

        }
    }
}
