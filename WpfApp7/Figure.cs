using System;

namespace GeometryShapes
{
    public abstract class Figure : IComparable<Figure>
    {
        public string Name { get; set; }

        protected Figure(string name)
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
        public int CompareTo(Figure other)
        {
            return this.Area().CompareTo(other.Area());
        }
        public virtual void Print()
        {
            Console.WriteLine($"Фигура: {Name}");
        }
    }
}