namespace DelegateDemo
{
    //public delegate int Calculator(int n);
    internal class DelDemo2
    {
        public int Square(int n)
        {
            return n*n;
        }
        public static int Cube(int n)
        {
            return n*n*n;
        }
        static void Main(string[] args)
        {
            DelDemo2 dd = new DelDemo2();
            Calculator c1 = dd.Square;
            Console.WriteLine(c1(10));
            Calculator c = Cube;
            Console.WriteLine(c(10));
        }
    }
}
