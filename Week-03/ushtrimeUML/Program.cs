using System;

namespace ushtrimeUML
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Square square = new Square("Red", 5);

            Console.WriteLine("SQUARE");
            Console.WriteLine("Color: " + square.Color);
            Console.WriteLine("Area: " + square.CalculateArea());
            Console.WriteLine("Perimeter: " + square.CalculatePerimeter());

            Console.WriteLine("-------------------");

            Rectangle rectangle = new Rectangle("Blue", 4, 6);

            Console.WriteLine("RECTANGLE");
            Console.WriteLine("Color: " + rectangle.Color);
            Console.WriteLine("Area: " + rectangle.CalculateArea());
            Console.WriteLine("Perimeter: " + rectangle.CalculatePerimeter());

            Console.WriteLine("-------------------");

            Circle circle = new Circle("Green", 3);

            Console.WriteLine("CIRCLE");
            Console.WriteLine("Color: " + circle.Color);
            Console.WriteLine("Area: " + circle.CalculateArea());
            Console.WriteLine("Perimeter: " + circle.CalculatePerimeter());
        }
    }
}