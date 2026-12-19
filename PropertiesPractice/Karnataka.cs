namespace PropertiesPractice
{
    internal class Karnataka
    {
        string _State = "Karnataka";
        public string State
        {
            get { return _State; }
            private set { _State = value; }
        }
        static void Main(string[] args)
        {
            Karnataka k = new Karnataka();
            Console.WriteLine("original state: " + k.State);
            k.State = "Telangana";
            Console.WriteLine("Updated State: " + k.State);
        }
    }
    internal class TestKarnataka
    {
        static void Main(string[] args)
        {
            Karnataka k = new Karnataka();
            Console.WriteLine("original state: " + k.State);
            k.State = "Telangana";
            Console.WriteLine("Updated State: " + k.State);
        }



    }

}
