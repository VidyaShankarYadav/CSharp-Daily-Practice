using System.Reflection.Metadata.Ecma335;

namespace DelegateDemo
{
    internal class AnymsDemo2
    {
        double _radius;
        const double _pi = 3.14;

        public AnymsDemo2(double radius) => _radius = radius; //constuctor
        ~AnymsDemo2() => Console.WriteLine("Filalizer called"); //finalizer
        public void deconstruct(out double radius) => radius = _radius; //deconstructor
        public double pi => _pi; //GET
        public double radius          //get and set 
        {
            get => _radius;
            set => _radius = value;
        }
        public void GetArea(double radius) => Console.WriteLine($"area of circle is: {2 * pi * radius}");
        public string GetPerimeter(double radius) => $"Perimeter of circe is: {2 * pi * radius}";

        static void Main(string[] args)
        {
            AnymsDemo2 ad = new AnymsDemo2(12.35);
            Console.WriteLine(ad.radius);
            ad.GetArea(10);
            Console.WriteLine(ad.GetPerimeter(10.34));
            
        }
    }
}
