namespace DeconstructorPractice
{
    internal class Dest
    {
        int? Id;
        string? Name, Designation;
        double? Salary;
        public  Dest( int? Id,  string? Name,  string? Designation,  double? Salary)
        {
            this.Id = Id;
            this.Name = Name;
            this.Designation = Designation;
            this.Salary = Salary;
        }

        public void Deconstruct(out int? Id,out string? Name,out string? Designation,out double? Salary)
        {
            Id = this.Id;
            Name = this.Name;
            Designation = this.Designation;
            Salary = this.Salary;
        }
    }
    internal class DeconstructorDemo
    {
        static void Main(string[] args)
        {
            Dest obj = new Dest(101,"aman","manager",5500.00);
            var(Id1,Name,Designation,Salary) = obj;
            var (_, _, Designation1, Salary1) = obj;
            Console.WriteLine($"");
        }
    }
}
