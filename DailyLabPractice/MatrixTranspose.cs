using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class MatrixTranspose
    {
        static void Main(string[] args)
        {
            //int[,] arr = new int[3, 2];
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        arr[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            int[,] arr = {
                              {1,2 },
                              {4,5 },
                              {7,8 }
                          };
            Console.WriteLine("Original Matrix:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("Transposed Matrix:");


            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(arr[j, i] + " ");
                }
                 Console.WriteLine();
            }
        }
    }
}
