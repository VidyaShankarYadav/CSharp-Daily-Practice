using System.Threading.Channels;

namespace DelegateDemo
{
    public delegate void MathDelegate1(int x, int y);
    public delegate string SayHi(string Name);
    public delegate void CalcDelegte(int a, int b, int c);

    internal class AnynmsDemo1
    {
        static void Main(string[] args)
        {
            MathDelegate1 md = delegate (int a, int b)
            {
                Console.WriteLine($"addition is: {a + b}");
            };
            md(10, 20);


            SayHi sh = delegate (string Name)
            {
                return $"hello {Name}";
            };
            Console.WriteLine(sh("Aman"));

            CalcDelegte cd = delegate (int x, int y, int z)
            {
                Console.WriteLine($"product is: {x*y*z}");
            };
            cd(10, 3, 4); cd(10, 3, 5);
        }
    }
}
