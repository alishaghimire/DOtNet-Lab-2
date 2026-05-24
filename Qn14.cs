//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{

//    class Contact
//    {
//        private string[] names = new string[5];
//        private string[] phoneNumbers = new string[5];

//        // Indexer
//        public string this[int index]
//        {
//            get
//            {
//                return names[index] + " - " + phoneNumbers[index];
//            }
//            set
//            {
//                string[] data = value.Split(',');

//                names[index] = data[0];
//                phoneNumbers[index] = data[1];
//            }
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Contact c = new Contact();

//            c[0] = "Alisha,9811111111";
//            c[1] = "Ram,9822222222";
//            c[2] = "Sita,9833333333";

//            Console.WriteLine("Contact Information:");

//            Console.WriteLine(c[0]);
//            Console.WriteLine(c[1]);
//            Console.WriteLine(c[2]);

//            Console.ReadLine();
//        }
//    }
//}

