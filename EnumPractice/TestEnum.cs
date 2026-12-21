namespace EnumPractice
{
    public enum PriorityLevel { Low, Medium, High }
    internal class Ticket
    {
        PriorityLevel _Priority = PriorityLevel.Low;
        public PriorityLevel Priority
        {
            get { return _Priority; }
            set { _Priority = value; }
        }
        static void Main(string[] args)
        {
            Ticket t = new Ticket();
            Console.WriteLine("default priority: " + t.Priority);
            Console.Write("enter your priority number: ");
             int num = int.Parse(Console.ReadLine());
            Console.WriteLine("priority: "+ (PriorityLevel)num);

        }
    }
}
