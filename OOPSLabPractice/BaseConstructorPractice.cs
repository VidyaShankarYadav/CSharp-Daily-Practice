namespace OOPSLabPractice
{
    internal class Student
    {
        public int RollNumber;
        public string Name, Class;

        public Student(int RollNumber, string Name, string Class)
        {
            this.RollNumber = RollNumber;
            this.Name = Name;
            this.Class = Class;
        }
    }

    internal class Marks : Student
    {
        public int Maths, Science;

        public Marks(int Maths, int Science, int RollNumber, string Name, string Class) : base(RollNumber, Name, Class)
        {
            this.Maths = Maths;
            this.Science = Science;
        }

        public override string ToString()
        {
            return $" Roll Number: {RollNumber}\n Name: {Name}\n Class: {Class}\n Maths: {Maths}\n Science: {Science}\n Total Marks: {Maths + Science}";
        }

        static void Main()
        {
            Marks m = new Marks(10, 20, 101, "Amna", "10th");
            Console.WriteLine(m.ToString());
        }
    }
}
