namespace OOPSLabPractice
{
    internal class PersonInheritance
    {
        public int id;
        public string? Name, Address, Phone;

    }
    internal class Students : PersonInheritance
    {
        public string Class;
        public char Section;
        public float Marks, Fees;

        public Students(int id, string Name, string Address, string Phone, string Class, char Section, float Marks, float Fees)
        {
            this.id = id;
            this.Address = Address;
            this.Name = Name;
            this.Phone = Phone;
            this.Class = Class;
            this.Section = Section;
            this.Marks = Marks;
            this.Fees = Fees;
        }
        public void PrintStudent()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("-----------Students Detail-------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" id: {id}\n name: {Name}\n Address: {Address}\n Phone: {Phone}\n Class: {Class}\n Section: {Section}\n Marks: {Marks}\n Fees: {Fees}" );

        }
    }
    internal class Staff : PersonInheritance
    {
        public string? Designation;
        public double Salary;
    }
    internal class Teaching : Staff
    {
        public string? Subject, Qualification;
        public Teaching(int id, string Name, string Address, string Phone, string Subject, string Qualification, string Designation,double Salary)
        {
            this.id = id;
            this.Address = Address;
            this.Name = Name;
            this.Phone = Phone;
            this.Subject = Subject;
            this.Qualification = Qualification;
            this.Designation=Designation;
            this.Salary=Salary;
        }
        public void PrintTeaching()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("-----------Teaching Staff Detail-------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" id: {id}\n Address: {Address}\n Name: {Name}\n Phone: {Phone}\n Subject: {Subject}\n Qualification: {Qualification}\n Designation: {Designation}");

        }
    }
    internal class NonTeaching : Staff
    {
        public int MgrId;
        public string DName;
        public NonTeaching(int id,int MgrId, string Name, string Address,string DName,string Designation, string Phone, double Salary)
        { 
            this.id=id;
            this.MgrId= MgrId;
            this.Name=Name;
            this.Address=Address;
            this.DName=DName;
            this.Phone=Phone;
            this.Salary = Salary;
            this.Designation = Designation;
        }
        public void PrintNonTeaching()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("-----------Non-Teaching Staff Detail-------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" Id: {id}\n Manager Id: {MgrId}\n Name: {Name}\n Address: {Address}\n Department Name: {DName}\n Designation: {Designation}\n Phone: {Phone}\n Salary: {Salary}");

        }
        static void Main(string[] args)
        {
            Students s1 = new Students(101, "Aman", "Varanasi", "7985409649", "10th", 'A', 86.21f, 2500f);
            s1.PrintStudent();

            Teaching t = new Teaching(101, "Aman", "bhopal", "7985405095", "Maths", "B.Tech", "Math Teaher", 550000.00);
            t.PrintTeaching();

            NonTeaching n=new NonTeaching(103,110,"Aman","varanasi","clerk","Hr","95555665665",55000.00);
            n.PrintNonTeaching();
            Console.ReadLine();
        }
    }
}
