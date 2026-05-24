//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    internal class Circle

//    {
//        private double radius;
//        public Circle()
//        {
//            radius = 0;
//        }
//        public Circle(double r)
//        {
//            this.radius = r;
//        }
//        public double GetArea()
//        {
//            return Math.PI * radius;
//        }
//        public double GetCircumference()
//        {
//            return 2 * Math.PI * radius;
//        }
//        public void Display()
//        {
//            Console.WriteLine("Radius: " + radius);
//            Console.WriteLine("Area: " + GetArea());
//            Console.WriteLine("Circumference: " + GetCircumference());
//        }
//    }
//    class question1
//    {
//        static void Main(string[] args)
//        {
//            Circle c1 = new Circle(5);
//            Console.WriteLine("Circle with radius 5:");
//            c1.Display();

//            // Circle object using default constructor
//            Circle c2 = new Circle();
//            Console.WriteLine("\nCircle with default radius:");
//            c2.Display();

//            Console.ReadLine();

//        }
//    }
//}
