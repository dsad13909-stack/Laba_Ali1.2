using System;

namespace GeometryShapes
{

    public class Ellipse : Shape
    {

        public double MajorAxis { get; set; }

        public double MinorAxis { get; set; }

        public Ellipse(string name, double majorAxis, double minorAxis) : base(name)
        {
            MajorAxis = majorAxis;
            MinorAxis = minorAxis;
        }

        public override double Area()
        {
            return Math.PI * MajorAxis * MinorAxis;
        }

        public override double Perimeter()
        {
            return Math.PI * (3 * (MajorAxis + MinorAxis) - Math.Sqrt((3 * MajorAxis + MinorAxis) * (MajorAxis + 3 * MinorAxis)));
        }
    }
}