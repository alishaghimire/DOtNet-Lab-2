//using System;

//namespace HospitalManagement
//{
//    // Abstract base class
//    abstract class Department
//    {
//        public string DepartmentName { get; set; }

//        public Department(string name)
//        {
//            DepartmentName = name;
//        }

//        // Abstract method to be implemented by each department
//        public abstract void GenerateReport(string patientName);
//    }

//    // Cardiology Department
//    class Cardiology : Department
//    {
//        public Cardiology() : base("Cardiology") { }

//        public override void GenerateReport(string patientName)
//        {
//            Console.WriteLine($"[Cardiology Report] Patient: {patientName}");
//            Console.WriteLine("Heart rate, ECG, and blood pressure analysis completed.");
//        }
//    }

//    // Neurology Department
//    class Neurology : Department
//    {
//        public Neurology() : base("Neurology") { }

//        public override void GenerateReport(string patientName)
//        {
//            Console.WriteLine($"[Neurology Report] Patient: {patientName}");
//            Console.WriteLine("Brain scan, reflex test, and nerve conduction study completed.");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Department cardio = new Cardiology();
//            Department neuro = new Neurology();

//            cardio.GenerateReport("Alisha Khatri");
//            Console.WriteLine();
//            neuro.GenerateReport("Binisha Luitel");
//        }
//    }
//}
