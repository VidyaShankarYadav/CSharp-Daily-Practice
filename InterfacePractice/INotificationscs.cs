namespace InterfacePractice
{
    internal interface INotificationscs
    {
        void Send();
    }
    internal class SMSNotification : INotificationscs
    {
       public void Send()
        {
            Console.WriteLine("SMS Notifiation Sent.");
        }
    }
    internal class EmailNotification :INotificationscs
    {
        public void Send()
        {
            Console.WriteLine("Email Notification Sent.");
        }
        static void Main(string[] args)
        {
            EmailNotification e = new EmailNotification();
            e.Send();
            SMSNotification s = new SMSNotification();
            s.Send();
        }
    }
}
