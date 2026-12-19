using System;

namespace ushtrimeUML
{
	public class Circle : Shape
	{
		public double Radius;

		public Circle(string color, double radius)
			: base(color)
		{
			this.Radius = radius;
		}

		public override double CalculateArea()
		{
			return Math.PI * Math.Pow(Radius, 2);
		}

		public override double CalculatePerimeter()
		{
			return 2 * Math.PI * Radius;
		}
	}
}