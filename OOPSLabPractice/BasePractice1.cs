namespace OOPSLabPractice
{
    internal class BasePractice1
    {
        public void BasePrint()
        {
            Console.WriteLine("Parent base printed");
        }
    }

    internal class BasePractice2:BasePractice1
    {
        public void BasePrint2()
        {
            Console.WriteLine("child class called");
            base.BasePrint();
        }
        static void Main(string[] args)
        {
            BasePractice2 b1=new BasePractice2();
            b1.BasePrint2();

            
        }
    }
}
