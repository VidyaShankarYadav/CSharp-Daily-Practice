namespace OOPSLabPractice
{
    using System;
    class Student4
    {
        public string Name;
        public int Age;
       
        public Student4(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }
    }
    class DisplayService
    {
        public void Display(Student4 s1)
        {
            Console.WriteLine($"Student Name: {s1.Name}, Age: {s1.Age}");
        }
        public void Display(params Student4[] s2)
        {
            Console.WriteLine("Student List:");
            foreach (Student4 i in s2)
            {
                Console.WriteLine($"Name: {i.Name}, Age: {i.Age}");
            }
        }
        public void Dispay7()
        {
            Console.WriteLine("display called");
        }
        static void Main()
        {
            //    Student4 s1 = new Student4("john", 25);
            //    Student4 s2 = new Student4("sam", 23);
            //    Console.WriteLine(s1);
            DisplayService d = new DisplayService();
            //    d.Display(s1);
            //    d.Display(s1, s2);
            d.Dispay7();
            Console.WriteLine();
        }
    }
}
