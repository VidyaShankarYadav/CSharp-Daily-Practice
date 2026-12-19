namespace PropertiesPractice
{
    internal class Login
    {
        string _Password;

        
        public string Password
        {
            set { _Password = value; }
        }
        public void CheckPwd(string pwd)
        {
            if (pwd == _Password)
                Console.WriteLine("login successfull");
            else
                Console.WriteLine("wrong password");
        }

    }
        internal class TestPassword
        {
            static void Main(string[] args)
            {
                Login l = new Login();
                l.Password = "abc123";
                l.CheckPwd("abc123");
                
            }
        }
}
