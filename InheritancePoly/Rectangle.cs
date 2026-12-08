namespace InheritancePoly
{
    internal class Rectangle
    {
        public double Length,Breadth;
        public Rectangle(double Length, double Breadth)
        {
            this.Length=Length;
            this.Breadth=Breadth;
        }

        public Rectangle(Rectangle rec)
        {
            Length=rec.Length;
            Breadth=rec.Breadth;
        }
        public void Calculatearea()
        {
            double Area = Length * Breadth;
            Console.WriteLine($"Area of Rectanle is: {Area}");
        }

        static void Main(string[] args)
        {
            Rectangle r = new Rectangle(10, 5);
            r.Calculatearea();

            r.Breadth = 20;
            r.Length=20;
            Rectangle r2 = new Rectangle(r);
            r2.Calculatearea();
        }
    }
}
