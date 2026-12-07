namespace OOPSLabPractice
{
    internal class Person
    {
        public int Id;
        public string Name, Phone, Address;

        public Person(int Id, string Name, string Phone, string Address)
        {
            this.Id = Id;
            this.Name = Name;
            this.Phone = Phone;
            this.Address = Address;
            Console.WriteLine($"Person Constructor is called => Name: {Name}");
        }
    }
    internal class Student3 : Person
    {
        public string Class;
        public char Section;
        public double Fees;
        public Student3(string Class, char Section, double Fees, int Id, string Name, string Phone, string Address) : base(Id, Name, Phone, Address)
        {
            this.Class = Class;
            this.Section = Section;
            this.Fees = Fees;
            Console.WriteLine($"Student Constructor is Called: Class: {Class}, Section: {Section}");
        }
        static void Main(string[] args)
        {
            Student3 s3=new Student3("10th",'A',2500,101,"Gautam Gandu","7979197998","Bhopal");
        }

    }
}
