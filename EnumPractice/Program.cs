namespace EnumPractice
{
    public enum Days
    {
        Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            foreach (Days k in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine((int)k + " "+  (Days)k);
            }
            //Days d = Days.Monday;
            Days d = (Days)0;
            Console.WriteLine(d);
        }
    }
}
