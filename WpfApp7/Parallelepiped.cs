using System;

namespace GeometryShapes
{

    public class Parallelepiped : Shape
    {

        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public Parallelepiped(string name, double length, double width, double height) : base(name)
        {
            Length = length;
            Width = width;
            Height = height;
        }
        public override double Area()
        {
            return 2 * (Length * Width + Length * Height + Width * Height);
        }

        public override double Perimeter()
        {
            return 4 * (Length + Width + Height);
        }
        public double Volume()
        {
            return Length * Width * Height;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Длина: {Length}, Ширина: {Width}, Высота: {Height}");
            Console.WriteLine($"Площадь поверхности: {Area()}, Периметр: {Perimeter()}, Объём: {Volume()}");
        }
    }
}