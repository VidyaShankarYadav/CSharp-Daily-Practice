namespace IndexersPractice
{
    internal class Number
    {
        int[] _arr = new int[5];
        public int this[int index]
        {
            get
            {
                return _arr[index];
            }
            set
            {
                _arr[index] = value;
            }
        }
    }
    internal class TestNumber
    {
        static void Main(string[] args)
        {
            Number n = new Number();
            //foreach (int i in n._arr)
            //{
            //    n._arr[i] = (i + 1) * 10;
            //}
            //for (int i = 0; i < n[i]; i++)
            //{
            //    n[i] = (i + 1) * 10;
            //}
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($" n[{i}] = {n[i]}");
            }

        }

    }

}

