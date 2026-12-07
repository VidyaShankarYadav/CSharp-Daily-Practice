namespace OOPSLabPractice
{
    
    class Patient
    {
        public int PatientId, Age;
        public string Name;

        public void AcceptData()
        {
            Console.Write("Enter Patient ID: ");
            PatientId = int.Parse(Console.ReadLine());
            Console.Write("Enter Patient Name: ");
            Name = Console.ReadLine();
            Console.Write("Enter Patient Age: ");
            Age = int.Parse(Console.ReadLine());
        }
    }

    internal class Hospital : Patient
    {
        public string HospitalName, DoctorAssigned;
        public int RoomNumber;

        public void AcceptHospitalData()
        {
            Console.Write("Enter Hospital Name: ");
            HospitalName = Console.ReadLine();
            Console.Write("Enter Room Number: ");
            RoomNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Doctor's Name: ");
            DoctorAssigned = Console.ReadLine();
        }

        public override string ToString()
        {
            return $" Patient Id: {PatientId}\n Name: {Name}\n Age: {Age}\n Hospital Name: {HospitalName}\n Room Number: {RoomNumber}\n Doctor Assigned: {DoctorAssigned}";
        }

        static void Main()
        {
            Hospital h = new Hospital();
            h.AcceptData();
            h.AcceptHospitalData();
            Console.WriteLine(h.ToString());
        }
    }
}


