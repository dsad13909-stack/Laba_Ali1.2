using System;

namespace GeometryShapes
{

    public abstract class Shape : IComparable<Shape>
    {

        public string Name { get; set; }

        protected Shape(string name)
        {
            Name = name;
        }
        public virtual double Area()
        {
            return 0;
        }
        public virtual double Perimeter()
        {
            return 0;
        }
        public virtual void PrintInfo()
        {
            Console.WriteLine($"Фигура: {Name}");
        }
        public int CompareTo(Shape other)
        {
            return Area().CompareTo(other.Area());
        }
    }
}