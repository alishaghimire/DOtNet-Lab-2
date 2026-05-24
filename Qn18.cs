//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{

//    class Number
//    {
//        public int Value;

//        public Number(int value)
//        {
//            Value = value;
//        }

//        // ++ Operator
//        public static Number operator ++(Number n)
//        {
//            n.Value++;
//            return n;
//        }

//        // -- Operator
//        public static Number operator --(Number n)
//        {
//            n.Value--;
//            return n;
//        }

//        // + Operator
//        public static Number operator +(Number a, Number b)
//        {
//            return new Number(a.Value + b.Value);
//        }

//        // - Operator
//        public static Number operator -(Number a, Number b)
//        {
//            return new Number(a.Value - b.Value);
//        }

//        // * Operator
//        public static Number operator *(Number a, Number b)
//        {
//            return new Number(a.Value * b.Value);
//        }

//        // / Operator
//        public static Number operator /(Number a, Number b)
//        {
//            return new Number(a.Value / b.Value);
//        }

//        // == Operator
//        public static bool operator ==(Number a, Number b)
//        {
//            return a.Value == b.Value;
//        }

//        // != Operator
//        public static bool operator !=(Number a, Number b)
//        {
//            return a.Value != b.Value;
//        }

//        public override bool Equals(object obj)
//        {
//            return false;
//        }

//        public override int GetHashCode()
//        {
//            return Value.GetHashCode();
//        }

//        static void Main()
//        {
//            Number n1 = new Number(10);
//            Number n2 = new Number(5);

//            Console.WriteLine("Addition: " + (n1 + n2).Value);
//            Console.WriteLine("Subtraction: " + (n1 - n2).Value);
//            Console.WriteLine("Multiplication: " + (n1 * n2).Value);
//            Console.WriteLine("Division: " + (n1 / n2).Value);

//            n1++;
//            Console.WriteLine("After ++ : " + n1.Value);

//            n2--;
//            Console.WriteLine("After -- : " + n2.Value);

//            Console.WriteLine("n1 == n2 : " + (n1 == n2));
//            Console.WriteLine("n1 != n2 : " + (n1 != n2));
//        }
//    }
//}
