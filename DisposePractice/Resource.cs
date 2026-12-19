namespace DisposePractice
{
    internal class Resource : IDisposable
    {
        private string Name;
        public Resource(string Name)
        {
            this.Name = Name;
            Console.WriteLine(Name + " opened");
        }

        public void Dispose()
        {
            Console.WriteLine(Name + " closed");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Resource r = new Resource(" raju ");
            r.Dispose();
            
        }
    }
}
