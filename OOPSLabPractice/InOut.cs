using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace OOPSLabPractice
{
    internal class InOut
    {
        public void Math(int a, int b, out int c,out int d)
        {
            c = a + b;
            d = a - b;
        }

        static void Main(string[] args)
        {
            InOut i = new InOut();
            //int c, d;
            i.Math(10,20,out int c,out int d);
            Console.WriteLine(c);
            Console.WriteLine(d);
        }
    }
}
