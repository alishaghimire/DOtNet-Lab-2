//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    class GenericClass<T>
//    {
//        public T Data;

//        public GenericClass(T data)
//        {
//            Data = data;
//        }

//        public void Show()
//        {
//            Console.WriteLine("Data: " + Data);
//        }
//    }

//    class Program
//    {
//        // Generic Method
//        static void Display<T>(T value)
//        {
//            Console.WriteLine("Value: " + value);
//        }

//        static void Main()
//        {
//            GenericClass<int> obj1 = new GenericClass<int>(100);
//            obj1.Show();

//            GenericClass<string> obj2 = new GenericClass<string>("Hello");
//            obj2.Show();

//            Display<int>(50);
//            Display<string>("Generic Method");
//        }
//    }
//}
