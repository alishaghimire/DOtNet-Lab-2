//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{



//    class Student
//    {
//        // Auto-implemented Property
//        public string Name { get; set; }

//        // Read-only Property
//        public int Roll { get; }

//        // Write-only style Property
//        private int marks;
//        public int Marks
//        {
//            set { marks = value; }
//        }

//        // Full Property
//        private string faculty;
//        public string Faculty
//        {
//            get { return faculty; }
//            set { faculty = value; }
//        }

//        public Student(int roll)
//        {
//            Roll = roll;
//        }

//        public void Display()
//        {
//            Console.WriteLine("Name: " + Name);
//            Console.WriteLine("Roll: " + Roll);
//            Console.WriteLine("Marks: " + marks);
//            Console.WriteLine("Faculty: " + Faculty);
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Student s = new Student(10);

//            s.Name = "Alisha";
//            s.Marks = 85;
//            s.Faculty = "BCA";

//            s.Display();

//            Console.ReadLine();
//        }
//    }
//}

