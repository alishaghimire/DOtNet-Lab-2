//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    class Student
//    {
//        public int Id;
//        public string Name;

//        // 1. Default Constructor
//        public Student()
//        {
//            Id = 0;
//            Name = "Unknown";
//            Console.WriteLine("Default Constructor called.");
//        }
//        // 2. Parameterized Constructor
//        public Student(int id, string name)
//        {
//            Id = id;
//            Name = name;
//            Console.WriteLine("Parameterized Constructor called.");
//        }

//        // 3. Copy Constructor
//        public Student(Student s)
//        {
//            Id = s.Id;
//            Name = s.Name;
//            Console.WriteLine("Copy Constructor called.");
//        }
//        public void Display()
//        {
//            Console.WriteLine($"ID: {Id}, Name: {Name}");
//        }
//    }


//    internal class ConstructorQn4
//    {
//        static void Main(string[] args)
//        {
//            // Using Default Constructor
//            Student s1 = new Student();
//            s1.Display();

//            // Using Parameterized Constructor
//            Student s2 = new Student(101, "Alisha");
//            s2.Display();

//            // Using Copy Constructor
//            Student s3 = new Student(s2);
//            s3.Display();
//        }

//    }
//}
