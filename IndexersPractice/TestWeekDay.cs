namespace IndexersPractice
{
    internal class TestWeekDay
    {
        string[] _Days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        public string this[int key]
        {
            get
            {
                return _Days[key];
            }
        }
    }
        internal class WeekDay
        {
            static void Main(string[] args)
            {
                TestWeekDay t = new TestWeekDay();
                for (int i = 0; i < t[i].Length ; i++)
                {
                    Console.Write(t[i] + " ,");
                }
            }
        }
    }

