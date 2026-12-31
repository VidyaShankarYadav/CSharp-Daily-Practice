namespace Collections
{
    internal class HashTabeDemo
    {
        static void Main(string[] args)
        {
            Hashtable h = new Hashtable();
            h.Add("Emp-Id", 1001);
            h.Add("Emp-Name", "Scott");
            h.Add("Job", "CEO");
            h.Add("Mgr-Id", null);
            h.Add("Salary", 50000.00);
            h.Add("Commission", 0.00f);
            h.Add("Dept-Id", 10);
            h.Add("Dept-Name", "Administration");
            h.Add("Location", "Mumbai");
            h.Add("Status", true);
            h.Add("PAN", "AKYPM 1234K");
            h.Add("Aadhar No.", "1234 5678 9012");
            h.Add("Mobile", "98392 14256");
            h.Add("Home Phone", "2718 6547");

            h.Add("Email", "Scott@gmail.com");
            Console.WriteLine(h["Emp-Id"]);

            foreach (object obj in h.Keys)
            {
                Console.WriteLine(obj + ": " + h[obj]);
            }
            Console.WriteLine("\n");


                        Hashtable std = new Hashtable();
                        std.Add(101, "aman"); std.Add(102, "pagla"); std.Add(103, "yuvraj");
            Console.WriteLine(std[101]);

            foreach (var item in std.Keys)
            {
                Console.WriteLine(item + " " + std[item]);
            }
        }
    }
}
