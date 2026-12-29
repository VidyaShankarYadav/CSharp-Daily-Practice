namespace DelegateDemo
{
    public delegate void MathDelegate2(int x, int y);
    public delegate string SayHi2(string Name);
    public delegate void CalcDelegte2(int a, int b, int c);
    internal class LambdaDemo1
    {
        static void Main(string[] args)
        {
            MathDelegate2 md = (int a, int b) => Console.WriteLine($"Addition is: {a + b}");
            md(10, 30);

            SayHi2 sh = Name => $"hello {Name}";
            Console.WriteLine(sh("Gautam"));

            CalcDelegte2 cd=(int x,int y,int z)=> Console.WriteLine($"Multiplication is: {x*y*z}");
            cd(10, 1, 3);

        }
    }
}
