namespace InterfacePractice
{
    internal interface IStudent1
    {
        void DisplayDetails();
    }
    internal class Student1:IStudent1
    {
        public string Name;
        public int RollNo;
        public Student1(string Name, int RollNo)
        {
            this.Name = Name;
            this.RollNo = RollNo;
        }
        public void DisplayDetails()
        {
            Console.WriteLine($" Student Name: {Name}\n Student RollNo.: {RollNo}");
        }
        static void Main(string[] args)
        {
            Console.Write("Enter Name: ");
            string Name = Console.ReadLine();
            Console.Write("Enter RollNo.: ");
            int RollNo = int.Parse(Console.ReadLine());
            Student1 s1 = new Student1(Name, RollNo);
            s1.DisplayDetails();
        }
    }
}
