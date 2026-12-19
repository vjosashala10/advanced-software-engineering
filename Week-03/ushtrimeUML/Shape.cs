namespace ushtrimeUML
{
	public abstract class Shape
	{
		public string Color;

		public Shape(string color)
		{
			this.Color = color;
		}

		public abstract double CalculateArea();

		public abstract double CalculatePerimeter();
	}
}