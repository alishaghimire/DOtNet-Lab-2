//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{


//    class BCASubjects
//    {
//        private string[] subjects = new string[5];

//        // Indexer
//        public string this[int index]
//        {
//            get { return subjects[index]; }
//            set { subjects[index] = value; }
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            BCASubjects sub = new BCASubjects();

//            sub[0] = "  MIS and E-Business";
//            sub[1] = "  Computer Graphics";
//            sub[2] = "  DotNet Technology";
//            sub[3] = "  Introduction to Management ";
//            sub[4] = "  Computer Networking";

//            Console.WriteLine("BCA 5th Semester Subjects:");

//            for (int i = 0; i < 5; i++)
//            {
//                Console.WriteLine(sub[i]);
//            }

//            Console.ReadLine();
//        }
//    }
//}

