using System;

namespace Homework
{
    internal class Triangle : IShape
    {
        private double _a;
        private double _b;
        private double _c;

        public Triangle(double a, double b, double c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public double CalculateArea()
        {
            double p = (_a + _b + _c) / 2.0;
            return Math.Sqrt(p * (p - _a) * (p - _b) * (p - _c));
        }

        public double CalculatePerimeter()
        {
            return _a + _b + _c;
        }
    }
}