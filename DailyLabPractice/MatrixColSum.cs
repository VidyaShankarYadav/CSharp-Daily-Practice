using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class MatrixColSum
    {
        static void Main(string[] args)
        {


            int[,] arr = {
                        {1,2,3 },
                        {4,5,6 },
                        {7,8,9 }
            };

            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        arr[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            Console.WriteLine("Column-wise Sum:");
            for (int i = 0; i < 3; i++)
            {
                int colsum = 0;
                for (int j = 0; j < 3; j++)
                {
                    colsum += arr[j, i];
                }
                Console.Write(colsum + " ");
            }
        }
    }
}

