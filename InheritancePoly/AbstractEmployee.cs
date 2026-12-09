namespace InheritancePoly
{
   
    internal abstract class Vehicle2
    {
        public abstract void Start();
    }
    internal class Bike:Vehicle2
    {
        public override void Start()
        {
            Console.WriteLine("Your Bike does not have self start");
        }
    }
    internal class Car2:Vehicle2
    {
        public override void Start()
        {
            Console.WriteLine("Your car havea a  start");
        }

        static void Main(string[] args)
        {
            Vehicle2 f;
            Console.Write ("please enter a vehicle name: ");
            string VehicleName = Console.ReadLine();
            if (VehicleName.ToUpper() == "BIKE")
            {
                f = new Bike();
                f.Start();
            }
            else if (VehicleName.ToUpper() == "CAR")
            {
                f = new Car2();
                f.Start();
            }
            else
                Console.WriteLine("Enter valid vehicle name");

            
            
        }
    }
    
}
