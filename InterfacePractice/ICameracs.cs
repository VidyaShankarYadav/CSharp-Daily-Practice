namespace InterfacePractice
{
    internal interface ICamera
    {
        void TakePhoto();
    }
    internal interface IMusicPlayer
    {
        void PlayMusic();
    }
    internal class Smartphone : ICamera, IMusicPlayer
    {
        public void PlayMusic()
        {
            Console.WriteLine("photo captured");
        }

        public void TakePhoto()
        {
            Console.WriteLine("music played");
        }
        static void Main(string[] args)
        {
            Smartphone s = new Smartphone();
            s.PlayMusic(); s.TakePhoto();
        }
    }
}
