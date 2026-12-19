namespace PropertiesPractice
{
    internal class Result1
    {
        double _Marks;
        public double Marks
        {
            get
            {
                return _Marks;
            }
            set
            {
                if(value >= 0 && value <= 100)
                {
                    //value = _Marks;
                    _Marks = value;
                }
                else
                {
                    Console.WriteLine("invalid Marks");
                }
            }

        }

    }
        internal class TestResult
        {
            static void Main(string[] args)
            {
                Result1 r = new Result1();
                r.Marks = 85;
                Console.WriteLine(r.Marks);
            r.Marks = 150;
            Console.WriteLine(r.Marks);

            }
        }
}
