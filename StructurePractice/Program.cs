namespace StructurePractice
{
    //internal struct Student
    //{
    //    public int RollNo, Marks;
    //    public string Name;

    //    public Student(int RollNo,int Marks,string Name)
    //    {
    //        this.RollNo = RollNo;
    //        this.Marks = Marks;
    //        this.Name = Name;
    //    }
    //    public void Details()
    //    {
    //        Console.WriteLine($" Name: {Name}\n Roll No: {RollNo}\n Marks: {Marks}");
    //    }
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Enter Name: ");
    //        string Name = (Console.ReadLine());
    //        Console.Write("Enter Roll No: ");
    //        int RollNo = int.Parse(Console.ReadLine());
    //        Console.Write("Enter Marks No: ");
    //        int Marks = int.Parse(Console.ReadLine());
    //        Student s=new Student(RollNo,Marks,Name);
    //        s.Details();
    //    }
    //}
    internal class Finalizer
    {
        #region Finalizer
        public Finalizer()
        {
            Console.WriteLine("Construvtor is called");
        }
        ~Finalizer()
        {
            Console.WriteLine("finalizer is called");
        }
        #endregion
        static void Main(string[] args)
        {
            Finalizer f = new Finalizer();
            Finalizer f1 = new Finalizer();
            Finalizer f2 = new Finalizer();
            f = null;f1 = null;GC.Collect();
            Console.ReadLine();
        }
    }

}
