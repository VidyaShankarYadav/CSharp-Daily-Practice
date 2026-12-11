namespace InterfacePractice
{
    internal interface IVehicle
    {
        void Start();
        void Stop();
    }
    internal class Car1:IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Car Started");
        }
        public void Stop()
        {
            Console.WriteLine("CAr Stopped");
        }
        static void Main(string[] args)
        {
            Car1 c = new Car1();
            c.Start();
            c.Stop();
        }
    }
}
