global using System.Collections;

namespace Collections
{
    internal class StackDemo1
    {
        static void Main(string[] args)
        {
            Stack s = new Stack();
            s.Push("hello"); s.Push("Aman"); s.Push(10); s.Push(20.35); s.Push(true);

            foreach (object obj in s)
                Console.Write(obj + " ");
            Console.WriteLine("\n");

            s.Pop();
            foreach (object obj in s)
                Console.Write(obj + " ");

            Console.WriteLine(s.Pop());


        }
    }
}
