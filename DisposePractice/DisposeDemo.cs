using System.Text;

namespace DisposePractice
{

    internal class DisposeDemo1:IDisposable
    {
        FileStream fs;

        public DisposeDemo1(string FilePath)
        {
            fs = new FileStream(FilePath, FileMode.Open);
        }

        public void Dispose()
        {
            if (fs != null)
                fs.Dispose();
        }

        public void WriteLine(string str)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            fs.Write(bytes);
        }
    }
    internal class DisposeTest1
    {
        static void Main(string[] args)
        {
            //DisposeDemo1 d = new DisposeDemo1("D:\\DotNet Full Stack\\SQL CLASS\\Test.txt");
            //d.WriteLine("helloaman yadav");
            //d.Dispose();
            //DisposeDemo1 d1 = new DisposeDemo1("D:\\DotNet Full Stack\\SQL CLASS\\Test1.txt");
            //d1.WriteLine("helloaman yadav");
            //d1.Dispose();
            using (DisposeDemo1 d3 = new DisposeDemo1("D:\\DotNet Full Stack\\SQL CLASS\\Test1.txt"))
            {
                d3.WriteLine("hello world");
            }

            Console.WriteLine("created");
        }
    }
}


