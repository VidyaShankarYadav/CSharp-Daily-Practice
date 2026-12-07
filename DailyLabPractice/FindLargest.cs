using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class FindLargest
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 34, 5, 6, 7 };
            int largest = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > largest)
                {
                    largest = arr[i];
                }
            }
            Console.WriteLine($"Largest is {largest}");
        }
    }
}
