namespace InheritancePoly
{
    //internal class Student
    //{
    //    public string Name;
    //    public int Age;
    //    public Student(string Name, int Age)
    //    {
    //        this.Name= Name;
    //        this.Age=Age;
    //    }
    //}

    //internal class DisplayService
    //{
    //    public void Display(Student s)
    //    {
    //        Console.WriteLine($"Name: {s.Name}\nAge: {s.Age}");
    //    }
    //    public void Display(params Student[] arr)
    //    {
    //        foreach (Student i in arr)
    //        {
    //            Console.WriteLine($"Name: {i.Name}\nAge: {i.Age}");
    //        }
    //    }
    //    static void Main(string[] args)
    //    {
    //        Student s = new Student("Aman", 24);
    //        Student s1 = new Student("Aman", 24);
    //        DisplayService d= new DisplayService();
    //        d.Display(s);
    //        d.Display(s,s1);

    //    }
    //}
    class Params
    {
        public void Display(params double[] args)
        {
            double sum = 0;
            foreach (double i in args)
            {
                sum += i;
            }
            //for (int i = 0; i < args.Length; i++)
            //{
            //    sum += args[i];
            //}
            Console.WriteLine($"SUM: {sum}");
        }
        static void Main(string[] args)
        {
            Params p = new Params();
            //double[] arr = { 10, 23, 43 };
            p.Display(10,23,43);
        }
    }
}
