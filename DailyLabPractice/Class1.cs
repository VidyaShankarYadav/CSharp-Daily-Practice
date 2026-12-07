using System;
using System.Collections.Generic;
using System.Text;

namespace DailyLabPractice
{
    internal class Class1
    {
        static void Main()
        {
            int[] arr = { 10, 20, 10, 30, 20, 10 };

            for (int i = 0; i < arr.Length; i++)
            {
                int count = 0;
                bool found = false;

                // Count occurrences
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                    }
                }
                // Check whether element appeared before
                for (int k = 0; k < i; k++)
                {
                    if (arr[i] == arr[k])
                    {
                        found = true;
                        break;
                    }
                }

                if (found == true)
                    continue;


                Console.WriteLine(arr[i] + " = " + count);
            }
        }
    }
}
