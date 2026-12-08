namespace InheritancePoly
{
    internal class Address
    {
        public string? City;
        public int PinCode;

        public Address(string? City, int PinCode)
        {
            this.City = City;
            this.PinCode = PinCode;
        }
        public Address(Address ad)
        {
            City = ad.City;
            PinCode = ad.PinCode;
        }
    }

    internal class Person:Address
    {
        public string Name,Address;
        public Person(string Name, string Address, string? City, int PinCode):base(City,PinCode)
        {
            this.Name = Name;
            this.Address = Address;
        }
        public Person(Person p, string? City, int PinCode) : base(City, PinCode)
        {
            Name = p.Name;
           Address = p.Address;
        }
        public void ChangeCity(string City)
        {
            Console.WriteLine($"City: {City}");
        }
        public void Printetail()
        {
            
        }
        static void Main(string[] args)
        {
            
        }

    }
}
