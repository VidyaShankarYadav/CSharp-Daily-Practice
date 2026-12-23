namespace DeconstructorPractice
{
    internal class Point
    {
        int X, Y;
        public Point(int X, int Y)
        {
           this.X=X;
           this.Y=Y;
        }
        public void Deconstruct(out int X,out int Y)
        {
            X = this.X;
            Y = this.Y;
        }
    }
    internal class TestPoint
    {
        static void Main(string[] args)
        {
            Point p = new Point(10,20);
            var (X1, Y1) = p;
            Console.WriteLine($"x: {X1}\ny: {Y1}\n");
            (int x2,int y2) = p;
            Console.WriteLine($"x: {x2}\ny: {y2}\n");
            (var x3, var y3) = p;
            Console.WriteLine($"x: {x3}\ny: {y3}\n");
        }
    }
}
