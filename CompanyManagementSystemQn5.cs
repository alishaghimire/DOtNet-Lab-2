//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    struct Company
//    {
//        public string Name;
//        public string Address;
//        public string Phone;
//        public double Salary;

//        // Constructor to initialize values
//        public Company(string name, string address, string phone, double salary)
//        {
//            Name = name;
//            Address = address;
//            Phone = phone;
//            Salary = salary;
//        }
//        public void Display()
//        {
//            Console.WriteLine("Company Name: " + Name);
//            Console.WriteLine("Address: " + Address);
//            Console.WriteLine("Phone: " + Phone);
//            Console.WriteLine("Salary Details: " + Salary);
//            Console.WriteLine("-----------------------------");
//        }
//    }
//    internal class CompanyManagementSystemQn5
//    {
//        static void Main(string[] args)
//        {
//            // Create company objects using struct
//            Company c1 = new Company("ABC Pvt. Ltd.", "Kathmandu", "9812345678", 50000);
//            Company c2 = new Company("XYZ Enterprises", "Lalitpur", "9823456789", 60000);

//            // Display details
//            c1.Display();
//            c2.Display();
//        }
//    }
//}
