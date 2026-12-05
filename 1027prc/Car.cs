using System;

namespace Homework
{
    internal class Car : IDrivable
    {
        private string _model;

        public Car(string model)
        {
            _model = model;
        }

        public void StartEngine()
        {
            Console.WriteLine($"Car {_model}: engine started");
        }

        public void StopEngine()
        {
            Console.WriteLine($"Car {_model}: engine stopped");
        }

        public void Drive()
        {
            Console.WriteLine($"Car {_model} is driving");
        }
    }
}