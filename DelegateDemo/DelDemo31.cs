namespace DelegateDemo
{
    internal class DelDemo31
    {
        //public void Products(int a, int b)
        //{
        //    Console.WriteLine($"product is: {a * b}");
        //}
        //public static string SayName(string Name)
        //{
        //    return $"hello {Name}";
        //}
        static void Main()
        {
            SayDelegate sd1 = Name => $"hello {Name}";
            Console.WriteLine(sd1("Aman"));

            //calling non-static Methods
            DelDemo3 dd3 = new DelDemo3();
            Calculator1 c = (int a, int b)=> Console.WriteLine($"product is: {a * b}");
            c(10, 20);
        }
    }

}
