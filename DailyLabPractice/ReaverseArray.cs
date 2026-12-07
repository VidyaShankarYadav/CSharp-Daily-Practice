using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class ReaverseArray
    {
        static void Main(string[] args)
        {
            int[] arr = { 2, 3, 54, 56, 6 };
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            for (int i = arr.Length-1; i >=0; i--)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
}
