//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AlishaKhatri_Lab2
//{

//    class Vehicle
//    {
//        protected string name;
//        protected float speed;

//        public Vehicle(string name)
//        {
//            this.name = name;
//        }

//        public virtual float Move(float distance)
//        {
//            return distance / speed;
//        }

//        public string GetName()
//        {
//            return name;
//        }

//        public virtual string Describe()
//        {
//            return "This is a vehicle";
//        }
//    }

//    class MotorVehicle : Vehicle
//    {
//        protected int number_of_wheels;
//        protected float engine_volume;

//        public MotorVehicle(string name)
//            : base(name)
//        {
//        }

//        public virtual string Honk_Horn()
//        {
//            return "Beep Beep!";
//        }
//    }

//    class Truck : MotorVehicle
//    {
//        private float horsepower;

//        public Truck(string name, float horsepower)
//            : base(name)
//        {
//            this.horsepower = horsepower;
//        }

//        public override string Describe()
//        {
//            return "Truck with horsepower: " + horsepower;
//        }

//        public override string Honk_Horn()
//        {
//            return "Truck Horn!";
//        }
//    }

//    class Car : MotorVehicle
//    {
//        private int num_doors;

//        public Car(string name, int num_doors)
//            : base(name)
//        {
//            this.num_doors = num_doors;
//        }

//        public override string Describe()
//        {
//            return "Car with doors: " + num_doors;
//        }

//        public override string Honk_Horn()
//        {
//            return "Car Horn!";
//        }
//    }

//    class Airplane : Vehicle
//    {
//        private float wingspan;
//        private int capacity;

//        public Airplane(string name, float wingspan, int capacity)
//            : base(name)
//        {
//            this.wingspan = wingspan;
//            this.capacity = capacity;
//        }

//        public void Landing_gear(bool raised)
//        {
//            if (raised)
//                Console.WriteLine("Landing gear raised");
//            else
//                Console.WriteLine("Landing gear lowered");
//        }

//        public override float Move(float distance)
//        {
//            speed = 800;
//            return distance / speed;
//        }

//        public override string Describe()
//        {
//            return "Airplane with capacity: " + capacity;
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Truck t = new Truck("Volvo Truck", 500);
//            Console.WriteLine(t.Describe());
//            Console.WriteLine(t.Honk_Horn());

//            Car c = new Car("Toyota", 4);
//            Console.WriteLine(c.Describe());
//            Console.WriteLine(c.Honk_Horn());

//            Airplane a = new Airplane("Boeing", 60, 200);
//            Console.WriteLine(a.Describe());
//            a.Landing_gear(true);

//            Console.ReadLine();
//        }
//    }
//}

