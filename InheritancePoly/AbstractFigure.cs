namespace InheritancePoly
{
    internal abstract class AbstractFigure
    {
        public int Length, Width;
        public const float pi = 3.14f;
        public abstract void GetArea();
    }

    internal class Circle:AbstractFigure
    {
        public Circle(int Radius)
        {
            Length=Radius;
        }
        public override void GetArea()
        {
            Console.WriteLine($"The area of the circle is : {2*pi*Length}");
        }
    }
    internal class Rectangle1:AbstractFigure
    {
        public Rectangle1(int Length, int Width)
        {
            this.Length = Length;
            this.Width = Width;
        }
        public override void GetArea()
        {
            Console.WriteLine($"The Area of Rectangle is : {Length*Width}");
        }
        static void Main(string[] args)
        {
            
            //Rectangle1 r1 = new Rectangle1(10, 20);
            //r1.GetArea();
            AbstractFigure f;
            f = new Rectangle1(10, 20);
            f.GetArea();
            f = new Circle(12);
            f.GetArea();
        }
    }
}