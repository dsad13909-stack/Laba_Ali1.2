using System;

namespace GeometryShapes
{

    public class Rhombus : Shape
    {

        public double Side { get; set; }

        public double Height { get; set; }

        public Rhombus(string name, double side, double height) : base(name)
        {
            Side = side;
            Height = height;
        }
        public override double Area()
        {
            return Side * Height;
        }
        public override double Perimeter()
        {
            return 4 * Side;
        }
        public double Area(double diagonal1, double diagonal2)
        {
            return (diagonal1 * diagonal2) / 2;
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Сторона: {Side}, Высота: {Height}");
            Console.WriteLine($"Площадь: {Area()}, Периметр: {Perimeter()}");
        }
    }
}