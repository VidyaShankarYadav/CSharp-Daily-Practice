namespace InterfacePractice
{
    internal interface IShape
    {
        void GetArea();
    }
    internal class Rectangle:IShape
    {
        public double Length, Width;
        public Rectangle(double Length, double Width)
        {
            this.Length = Length;
            this.Width = Width;
        }
        public void GetArea()
        {
            double Area = Length * Width;
            Console.WriteLine($"The area of Rectangle is : {Area}");
        }
        static void Main(string[] args)
        {
            Console.Write("Enter the length of Rectangle: ");
            double Length = double.Parse(Console.ReadLine());
            Console.Write("Enter the width of Rectangle: ");
            double Width = double.Parse(Console.ReadLine());
            Rectangle r = new Rectangle(Length, Width);
            r.GetArea();
        }

    }
}
