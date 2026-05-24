//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    class Calculator
//    {
//        // Static methods for operations
//        public static double Add(double a, double b)
//        {
//            return a + b;
//        }

//        public static double Subtract(double a, double b)
//        {
//            return a - b;
//        }

//        public static double Multiply(double a, double b)
//        {
//            return a * b;
//        }
//        public static double Divide(double a, double b)
//        {
//            if (b == 0)
//            {
//                Console.WriteLine("Error: Division by zero!");
//                return double.NaN; // Not a Number
//            }
//            return a / b;
//        }
//    }
//    internal class CalculatorQn2
//    {
//        static void Main(string[] args)
//        {
//            Console.Write("Enter first number: ");
//            double num1 = Convert.ToDouble(Console.ReadLine());

//            Console.Write("Enter second number: ");
//            double num2 = Convert.ToDouble(Console.ReadLine());

//            Console.Write("Enter operator (+, -, *, /): ");
//            char op = Convert.ToChar(Console.ReadLine());

//            double result = 0;

//            switch (op)
//            {
//                case '+':
//                    result = Calculator.Add(num1, num2);
//                    break;
//                case '-':
//                    result = Calculator.Subtract(num1, num2);
//                    break;
//                case '*':
//                    result = Calculator.Multiply(num1, num2);
//                    break;
//                case '/':
//                    result = Calculator.Divide(num1, num2);
//                    break;
//                default:
//                    Console.WriteLine("Invalid operator!");
//                    return;
//            }
//            Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
//        }
//    }
//}
