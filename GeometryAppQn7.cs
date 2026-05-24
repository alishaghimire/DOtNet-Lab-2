//using System;

//namespace AlishaKhatri_Lab2
//{
//    abstract class Shape
//    {
//        public abstract double Area();
//        public abstract double Perimeter();
//    }

//    // Circle class
//    class Circle : Shape
//    {
//        private double radius;

//        public Circle(double r)
//        {
//            radius = r;
//        }

//        public override double Area()
//        {
//            return Math.PI * radius * radius;
//        }

//        public override double Perimeter()
//        {
//            return 2 * Math.PI * radius;
//        }
//    }

//    // Rectangle class (fixed)
//    class Rectangle : Shape
//    {
//        private double length, width;

//        public Rectangle(double l, double w)
//        {
//            length = l;
//            width = w;
//        }

//        public override double Area()
//        {
//            return length * width;
//        }

//        public override double Perimeter()
//        {
//            return 2 * (length + width);
//        }
//    }

//    // Triangle class
//    class Triangle : Shape
//    {
//        private double a, b, c;

//        public Triangle(double side1, double side2, double side3)
//        {
//            a = side1;
//            b = side2;
//            c = side3;
//        }

//        public override double Area()
//        {
//            double s = (a + b + c) / 2; // semi-perimeter
//            return Math.Sqrt(s * (s - a) * (s - b) * (s - c)); // Heron's formula
//        }

//        public override double Perimeter()
//        {
//            return a + b + c;
//        }
//    }

//    internal class GeometryAppQn7
//    {
//        static void Main(string[] args)
//        {
//            Shape circle = new Circle(5);
//            Console.WriteLine("Circle -> Area: " + circle.Area() + ", Perimeter: " + circle.Perimeter());

//            Shape rectangle = new Rectangle(4, 6);
//            Console.WriteLine("Rectangle -> Area: " + rectangle.Area() + ", Perimeter: " + rectangle.Perimeter());

//            Shape triangle = new Triangle(3, 4, 5);
//            Console.WriteLine("Triangle -> Area: " + triangle.Area() + ", Perimeter: " + triangle.Perimeter());
//        }
//    }
//}
