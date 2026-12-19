namespace PropertiesPractice
{
    public class Student
    {
        public double _Radius = 55.85;
        public double Radius
        {
            get { return _Radius; }
            set { _Radius = value; }
        }

    }
    internal class TestStudent
    {
        static void Main(string[] args)
        {
            Student p = new Student();
            Console.WriteLine(p._Radius);
            p.Radius = 34.54;
            Console.WriteLine(p.Radius);
        }
    }
}
