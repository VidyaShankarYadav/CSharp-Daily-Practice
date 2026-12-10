namespace InterfacePractice
{
    internal class Student: IPrintableStudent
    {
        public int Marks;
        public string Name;
       public Student(int Marks, string Name)
        {
            this.Marks = Marks;
            this.Name = Name;
        }
        public void Print()
        {
            Console.WriteLine($"Student: {Name},Marks: {Marks}");
        }
    };
    internal class Invoice: IPrintableStudent
    {
        public int InvoiceNo,Ammount;
        public Invoice(int InvoiceNo, int Ammount)
        {
            this.InvoiceNo = InvoiceNo;
            this.Ammount = Ammount;
        }
        public void Print()
        {
            Console.WriteLine($"Invoice No: {InvoiceNo}, Ammount: {Ammount}");
        }

        static void Main(string[] args)
        {
            Student s = new Student(85, "Kiran");
            Invoice i = new Invoice(5001, 2500);
            i.Print(); s.Print();

            //OR
            Console.WriteLine("---------------------");
            IPrintableStudent[] arr = { s, i };
            foreach (var item in arr)
            {
                item.Print();
            }
        }
    }
}
