namespace Collections
{
    internal class GenericClass1<T>
    {
        public T Add(T a, T b)
        {
            dynamic d1 = a;
            dynamic d2 = b;
            return d1 + d2;
        }
        //public void Sub(int a, int b)
        //{
        //    Console.WriteLine($"Sub: {a + b}");
        //}
        //public void Div(int a, int b)
        //{
        //    Console.WriteLine($"Div: {a + b}");
        //}
        //public void Mul(int a, int b)
        //{
        //    Console.WriteLine($"Mul: {a + b}");
        //}
    }
    internal class GenericClass
    {
        static void Main(string[] args)
        {
            GenericClass1<int> gc = new GenericClass1<int>();
            Console.WriteLine(gc.Add(10, 20));
        }

    }
}
