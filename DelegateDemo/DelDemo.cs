namespace DelegateDemo
{
    //public delegate void AddDelegate(int x, int y);
    //public delegate string SayDelegate(string Name);
    internal class DelDemo
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"Add: {a+b}");
        }
        public static string SayHello(string Name)
        {
            return $"hello {Name}";
        }
        static void Main(string[] args)
        {
            DelDemo dd = new DelDemo();
            Calculator1 cd = dd.Add;  //dd.add becaus it is non static
            cd(10, 20);


            SayDelegate sd = SayHello;
            Console.WriteLine(sd("aman"));
        }
    }
}
