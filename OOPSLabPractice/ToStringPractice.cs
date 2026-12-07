namespace OOPSLabPractice
{
    using System;
    internal class Citizen
    {
        public string Name, Address;
        public long AdharNumber;
        public void AcceptCitizenData()
        {
            Console.Write("Enter Name: ");
             Name = Console.ReadLine();
            Console.Write("Enter Aadhar Number: ");
             AdharNumber = long.Parse(Console.ReadLine());
            Console.Write("Enter Address:  ");
             Address = Console.ReadLine();
        }

    }

    internal class Voter : Citizen
    {
        public string VoterID, PollingBooth;

        public void AccepVoterData()
        {
            Console.Write("Enter VoterID: ");
             VoterID = Console.ReadLine();

            Console.Write("Enter Polling Booth: ");
             PollingBooth = Console.ReadLine();
        }
        public override string ToString()
        {
            return $"Name: {Name}\n AdharNumber: {AdharNumber}\n Address: {Address}\n VoterID: {VoterID}\n PollingBooth: {PollingBooth}";
        }
        static void Main()
        {
            Voter v = new Voter();
            v.AcceptCitizenData();
            v.AccepVoterData();
            Console.WriteLine(v.ToString());


        }
    }
}
