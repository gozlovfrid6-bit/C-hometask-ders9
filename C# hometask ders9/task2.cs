using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders9
{
    public abstract class Shape
    {
        public abstract double GetArea();
    }

    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class RightTriangle : Shape
    {
        public double BaseLength { get; set; }
        public double Height { get; set; }

        public RightTriangle(double baseLength, double height)
        {
            BaseLength = baseLength;
            Height = height;
        }

        public override double GetArea()
        {
            return 0.5 * BaseLength * Height;
        }
    }

    public class Trapezium : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double Height { get; set; }

        public Trapezium(double sideA, double sideB, double height)
        {
            SideA = sideA;
            SideB = sideB;
            Height = height;
        }

        public override double GetArea()
        {
            return 0.5 * (SideA + SideB) * Height;
        }
    }
}
