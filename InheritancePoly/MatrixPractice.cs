namespace InheritancePoly
{
    internal class MatrixPractice
    {
       public int a, b, c, d, e, f, g, h, i; 
        public override string ToString()
        {
            return $" {a} {b} {c}\n {d} {e} {f}\n {g} {h} {i}";
        }
        public MatrixPractice(int a, int b, int c, int d, int e, int f, int g, int h, int i)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
        }
       public static MatrixPractice operator +(MatrixPractice m1, MatrixPractice m2)
        {
            MatrixPractice obj = new MatrixPractice(m1.a + m2.a, m1.b + m2.b, m1.c + m2.c, m1.d + m2.d, m1.e + m2.e, m1.f + m2.f, m1.g + m2.g, m1.h + m2.h, m1.i + m2.i);
            return obj;
        }
       public static MatrixPractice operator -(MatrixPractice m1, MatrixPractice m2)
        {
            MatrixPractice obj = new MatrixPractice(m1.a - m2.a, m1.b - m2.b, m1.c - m2.c, m1.d - m2.d, m1.e - m2.e, m1.f - m2.f, m1.g - m2.g, m1.h - m2.h, m1.i - m2.i);
            return obj;
        }
        public static bool operator ==(MatrixPractice m1, MatrixPractice m2)
        {
            if (m1.a == m2.a && m1.b == m2.b && m1.c == m2.c && m1.d == m2.d && m1.e == m2.e && m1.f == m2.f && m1.g == m2.g && m1.h == m2.h && m1.i == m2.i)
                return true;
            else
                return false;
        }
        public static bool operator !=(MatrixPractice m1, MatrixPractice m2)
        {
            if (m1.a != m2.a || m1.b != m2.b || m1.c != m2.c || m1.d != m2.d || m1.e != m2.e || m1.f != m2.f || m1.g != m2.g || m1.h != m2.h || m1.i != m2.i)
                return false;
            else
                return true;
        }
        static void Main()
        {
            MatrixPractice m1 = new MatrixPractice(10, 20, 30, 40, 50, 60, 70, 80, 90);
            MatrixPractice m2 = new MatrixPractice(10, 20, 30, 40, 50, 60, 70, 80, 190);
            Console.WriteLine(m1 == m2);
        }
    }
}
