namespace InterfacePractice
{
    internal class Duck : IFlyable, ISwimmable
    {
        public void Fly()
        {
            Console.WriteLine("Duck is Flying");
        }

        public void Swim()
        {
            Console.WriteLine("Duck is Swimming");
        }
    }
    internal class Fish : ISwimmable
    {
        public void Swim()
        {
            Console.WriteLine("Fish is swimming");
        }
        static void Main(string[] args)
        {
            Duck d = new Duck();
            d.Swim(); d.Fly();

            Fish f = new Fish();
            f.Swim();
        }
    }
}
