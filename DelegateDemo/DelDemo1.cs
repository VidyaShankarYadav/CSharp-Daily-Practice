namespace DelegateDemo
{
    //public delegate void Calculator1(int a, int b);
    internal class DelDemo1
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"Add: {a + b}");
        }
        public void Sub(int x, int y)
        {
            Console.WriteLine($"Sub: {x - y}");
        }
        public static void Mul(int x, int y)
        {
            Console.WriteLine($"Mul: {x * y}");
        }
        public void Mod(int x,int y)
        {
            Console.WriteLine($"mod: {x%y}");
        }
        static void Main()
        {
            DelDemo1 dd = new DelDemo1();
            Calculator1 c = dd.Add;
            Calculator1 c1 = Mul;
            c += dd.Sub;
            c += dd.Mod;
            c1 += c;
            c1(10,30);
        }
    }
}
