//As we are aware that Constructors are responsible for initializing fields in a class; Non - Static Constructor will 
//initialize Non-Static and Readonly Fields, whereas Static Constructor will initialize Static and Constant fields


namespace OOPSLabPractice
{
    internal class ConstructorDemo
    {
        int count;
       
        public ConstructorDemo()
        {
            count++;
        }

        static void Main()
        {
            //Console.WriteLine($"Total Product before instance is creted: {count}");
            
            ConstructorDemo cd = new ConstructorDemo();
            ConstructorDemo cd1 = new ConstructorDemo();
            ConstructorDemo cd2 = new ConstructorDemo();
            ConstructorDemo cd3 = new ConstructorDemo();
            Console.WriteLine($"Total Product before instance is creted: {cd3.count}");
            //Console.WriteLine($"Total Product before instance is creted: {cd3.count}");


        }
    }
}
