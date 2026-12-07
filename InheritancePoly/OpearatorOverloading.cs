using System.Numerics;

namespace InheritancePoly
{
    internal class Matrix
    {
        public int a,b,c,d;
        public Matrix(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        public override string ToString()
        {
            return $"{a} {b}\n{c} {d}";
        }
        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            Matrix obj = new Matrix(m1.a + m2.a, m1.b + m2.b, m1.c + m2.c, m1.d + m2.d);
                return obj;
        }
        public static Matrix operator -(Matrix m1, Matrix m2)
        {
            Matrix obj = new Matrix(m1.a - m2.a, m1.b - m2.b, m1.c - m2.c, m1.d - m2.d);
            return obj;
        }
        public static  bool operator ==(Matrix m1,Matrix m2)
        {
            if (m1.a == m2.a && m1.b == m2.b && m1.c == m2.c && m1.d == m2.d)
                return true;
            else
                return false;
        }
        public static bool operator !=(Matrix m1, Matrix m2)
        {
            if (m1.a != m2.a || m1.b != m2.b || m1.c != m2.c || m1.d != m2.d)
                return false;
            else
                return true;
        }

        static void Main(string[] args)
        {
            Matrix m1 = new Matrix(20, 19, 8, 17);
            Matrix m2 = new Matrix(15, 14, 13, 12);
            Matrix m3 = new Matrix(10, 9, 8, 7);
            Matrix m4 = new Matrix(5, 4, 3, 2);
            Matrix m7 = new Matrix(5, 4, 3, 2);
            Console.WriteLine(m1+"\n");
            Console.WriteLine(m2+ "\n");
            Console.WriteLine(m3 + "\n");
            Console.WriteLine(m4 + "\n");
            Matrix m5 = m1 + m2;
            Matrix m6= m1 - m2+m3;
            Console.WriteLine(m5 + "\n");
            Console.WriteLine();
            Console.WriteLine(m6 + "\n");
            Console.WriteLine();
            Console.WriteLine(m1==m2);
            Console.WriteLine();
            Console.WriteLine(m4==m7);
            Matrix m8 = new Matrix(1, 1, 1, 1);
            Matrix m9 = m3 + m4 + m8;
            Console.WriteLine(m9);
           
        }
    }
}
