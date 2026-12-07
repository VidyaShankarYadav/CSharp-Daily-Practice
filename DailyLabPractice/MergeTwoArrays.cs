using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class MergeTwoArrays
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 4, 5, 6 };
            int[] arr3 = new int[6];

            for(int i = 0; i < 3; i++)
            {
                Console.Write(arr1[i]+ "hello ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(arr2[j] + " ");
                }
            }
        }
    }
}
