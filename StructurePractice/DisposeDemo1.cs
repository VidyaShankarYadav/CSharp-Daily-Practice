namespace StructurePractice
{
    internal class DisposeDemo1 : IDisposable
    {
        public void Dispose()
        {
            Console.WriteLine("dispose is called");
        }
    }
    internal class DisposeTest1
    {
        static void Main(string[] args)
        {
            DisposeDemo1 d = new DisposeDemo1();
            Console.WriteLine("objct is created");
            d.Dispose();
        }
    }
}
