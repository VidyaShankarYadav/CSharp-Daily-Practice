using System.Xml.Linq;

namespace DelegateDemo
{
    internal class DelDemo3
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
            SayDelegate sd1 = delegate (string Name)
            {
                return $"hello {Name}";
            };

            Console.WriteLine(sd1("Aman"));

            //calling non-static Methods
            DelDemo3 dd3 = new DelDemo3();
            Calculator1 c = delegate (int a, int b)
            {
                Console.WriteLine($"product is: {a * b}");
            };
            c(10, 20);
        }
    }
}
