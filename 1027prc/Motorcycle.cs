using System;

namespace Homework
{
    internal class Motorcycle : IDrivable
    {
        private string _model;

        public Motorcycle(string model)
        {
            _model = model;
        }

        public void StartEngine()
        {
            Console.WriteLine($"Motorcycle {_model}: engine started");
        }

        public void StopEngine()
        {
            Console.WriteLine($"Motorcycle {_model}: engine stopped");
        }

        public void Drive()
        {
            Console.WriteLine($"Motorcycle {_model} is driving");
        }
    }
}