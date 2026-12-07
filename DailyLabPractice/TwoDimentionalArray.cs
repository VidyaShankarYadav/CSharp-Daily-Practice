namespace DailyLabPractice
{
    internal class TwoDimentionalArray
    {
        static void Main(string[] args)
        {
            int[,] arr1 = {
                            {1,2,3 },
                            {4,5,6 },
                            {7,8,9 }
                           };
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        arr1[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            int rowsum = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 2; j > 0; j--)
                {
                        rowsum += arr1[i, j];
                }
            }
            Console.WriteLine(rowsum);
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        if (i == j)
            //        {
            //            rowsum += arr1[i, j];
            //        }

            //    }
            //}
            //Console.WriteLine(rowsum);
        }
    }
}
