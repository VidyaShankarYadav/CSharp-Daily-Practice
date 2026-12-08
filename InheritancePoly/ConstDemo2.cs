namespace InheritancePoly
{
    internal class Student
    {
        public int RollNo;
        public string Name;

        public Student()
        {
        }

        public Student(int RollNo)
        {
            this.RollNo = RollNo;
        }

        public Student(string Name)
        {
            this.Name = Name;
        }

        public Student(int RollNo, string Name)
        {
            this.RollNo = RollNo;
            this.Name = Name;
        }
        public void Display()
        {
            Console.WriteLine($"Name: {Name}\nRoll No.: {RollNo}\n");
        }
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Student s2 = new Student("Aman");
            Student s3 = new Student(101);
            Student s4 = new Student(102, "Ravi");
            s1.Display();
            s2.Display();
            s3.Display();
            s4.Display();
        }
    }
}
