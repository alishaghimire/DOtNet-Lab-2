//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{
//    class Time
//    {
//        public int Hours;
//        public int Minutes;
//        public int Seconds;

//        // Default constructor
//        public Time()
//        {
//            Hours = 0;
//            Minutes = 0;
//            Seconds = 0;
//        }
//        // Parameterized constructor
//        public Time(int h, int m, int s)
//        {
//            Hours = h;
//            Minutes = m;
//            Seconds = s;
//            NormalizeTime();
//        }

//        // Copy constructor
//        public Time(Time t)
//        {
//            Hours = t.Hours;
//            Minutes = t.Minutes;
//            Seconds = t.Seconds;
//        }
//        private void NormalizeTime()
//        {
//            if (Seconds >= 60)
//            {
//                Minutes += Seconds / 60;
//                Seconds %= 60;
//            }
//            if (Minutes >= 60)
//            {
//                Hours += Minutes / 60;
//                Minutes %= 60;
//            }
//            if (Seconds < 0)
//            {
//                Minutes -= (Math.Abs(Seconds) / 60 + 1);
//                Seconds = 60 - (Math.Abs(Seconds) % 60);
//            }
//            if (Minutes < 0)
//            {
//                Hours -= (Math.Abs(Minutes) / 60 + 1);
//                Minutes = 60 - (Math.Abs(Minutes) % 60);
//            }
//        }

//        // Method to add two time objects
//        public Time Add(Time t)
//        {
//            return new Time(Hours + t.Hours, Minutes + t.Minutes, Seconds + t.Seconds);
//        }
//        public Time Subtract(Time t)
//        {
//            return new Time(Hours - t.Hours, Minutes - t.Minutes, Seconds - t.Seconds);
//        }

//        // Display time
//        public void Display()
//        {
//            Console.WriteLine($"{Hours:D2}:{Minutes:D2}:{Seconds:D2}");
//        }
//    }


//    internal class DigitalClockAppqn6
//    {
//        static void Main(string[] args)
//        {
//            Time t1 = new Time(2, 45, 50);
//            Time t2 = new Time(1, 20, 30);

//            Console.WriteLine("Time 1:");
//            t1.Display();

//            Console.WriteLine("Time 2:");
//            t2.Display();

//            Time sum = t1.Add(t2);
//            Console.WriteLine("Addition Result:");
//            sum.Display();
//            Time diff = t1.Subtract(t2);
//            Console.WriteLine("Subtraction Result:");
//            diff.Display();
//        }
//    }
//}
