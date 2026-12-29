using System.Runtime.InteropServices;

namespace DelegateDemo
{
    internal class AnonymousDemo
    {
        double _Radius;
        const float _Pi = 3.14f;

        public AnonymousDemo(double Radius)
        {
            _Radius = Radius;
        }
        ~AnonymousDemo()
        {
            Console.WriteLine("Finalizer called");
        }
        public void Deconstruct(out double Radius)
        {
            Radius = _Radius;
        }
        public float Pi
        {
            get { return _Pi; }
        }
        public double Radius
        {
            get { return _Radius; }
            set { _Radius = value; }
        }
        public double GetRadius()
        {
            return _Pi * _Radius * _Radius;
        }
        public double GetPerimeter()
        {
            return 2 * _Pi * _Radius;
        }
    }

    internal class AnonymousDemo1
    {
        double _Radius;
        const float _Pi = 3.14f;
        public AnonymousDemo1(double Radius)=> _Radius = Radius; //Constructor
        ~AnonymousDemo1()=>  Console.WriteLine("Finalizer called");// Finalizer
        public void Deconstruct(out double Radius)=>Radius = _Radius;//Deconstructor
        public float Pi=>_Pi; //get
        public double Radius  //get and set
        {
            get => _Radius;
            set => _Radius = value;
        }
        public double GetRadius()=> _Pi * _Radius * _Radius;  //method1
        public double GetPerimeter()=>2 * _Pi * _Radius;  //method2
    }
}
