namespace Collections
{
    internal class ArrayListDdemo1
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add("aman"); list.Add(false); list.Add(32.67); list.Add('a'); list.Add(70);

            ArrayList copy = new ArrayList(list);
            Console.WriteLine("capacity: "+ copy.Capacity);
            copy.Add("new");
            Console.WriteLine("capacity: "+ copy.Capacity);
            copy.TrimToSize();
            Console.WriteLine("capacity: "+ copy.Capacity);

        }
    }
}
