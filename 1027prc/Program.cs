using System;
using System.Drawing;
using System.Runtime.ConstrainedExecution;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1, 2, 3
            int[] data = { 10, 4, 25, 2, 18, 7 };
            Array arr = new Array(data);

            arr.Show();
            arr.Show("Array elements:");

            Console.WriteLine($"Max: {arr.Max()}");
            Console.WriteLine($"Min: {arr.Min()}");
            Console.WriteLine($"Avg: {arr.Avg()}");
            Console.WriteLine($"Search 18: {arr.Search(18)}");
            Console.WriteLine($"Search 99: {arr.Search(99)}");

            arr.SortAsc();
            arr.Show("Sorted asc:");

            arr.SortDesc();
            arr.Show("Sorted desc:");

            arr.SortByParam(true);
            arr.Show("SortByParam(true):");

            arr.SortByParam(false);
            arr.Show("SortByParam(false):");

            Console.WriteLine("==========");

            // Task 4
            IShape[] shapes = new IShape[3];
            shapes[0] = new Circle(5);
            shapes[1] = new Rectangle(4, 6);
            shapes[2] = new Triangle(3, 4, 5);

            for (int i = 0; i < shapes.Length; i++)
            {
                Console.WriteLine($"Shape {i + 1} Area: {shapes[i].CalculateArea()}, Perimeter: {shapes[i].CalculatePerimeter()}");
            }

            Console.WriteLine("==========");

            // Task 5
            IDrivable[] vehicles = new IDrivable[2];
            vehicles[0] = new Car("Audi");
            vehicles[1] = new Motorcycle("Yamaha");

            for (int i = 0; i < vehicles.Length; i++)
            {
                vehicles[i].StartEngine();
                vehicles[i].Drive();
                vehicles[i].StopEngine();
            }
        }
    }
}