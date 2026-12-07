namespace OOPSLabPractice
{
    internal class Factorial
    {
        public void Fact(ref int x)
        {
            int result = 1;
            if(x==0|| x == 1)
            {
                result = 1;
                x = result;
            }
            else
            {
                for(int i = 2; i <= x; i++)
                {
                    result = result * i;
                }
                x = result;
            }
        }
        static void Main(string[] args)
        {
            Factorial f = new Factorial();
            int y = 5;
            f.Fact(ref y);
            Console.WriteLine(y);
        }
    }
}
