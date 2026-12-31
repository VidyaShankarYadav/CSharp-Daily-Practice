namespace Collections
{
    internal class ArrayList1
    {
        static void Main()
        {
            ArrayList al = new ArrayList();
            al.Add("aman"); al.Add(false); al.Add(32.67); al.Add('a'); al.Add(70);
            foreach (object item in al)
                Console.WriteLine(item + " ");

            Console.WriteLine("capacity: " + al.Capacity);

            al.Remove(false); al.Remove("aman");
            foreach (object item in al)
                Console.WriteLine(item + " ");

            Console.WriteLine("capacity: " + al.Capacity);

            al.RemoveAt(2);
            al.RemoveRange(2,0);
            al.Insert(2, "aman");
            foreach (object item in al)
                Console.WriteLine(item + " ");
            Console.WriteLine(" \n");

            Console.WriteLine("new elements");
            al.Add("aman"); al.Add(false); al.Add(32.67); al.Add('a'); al.Add(70);
            foreach (object item in al)
                Console.Write(item + " ");
            al.RemoveRange(1, 3);
            Console.WriteLine("\n");
            foreach (object item in al)
                Console.Write(item + " ");

        }
    }
}
