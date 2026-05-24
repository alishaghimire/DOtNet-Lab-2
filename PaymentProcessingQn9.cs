//using System;

//namespace AlishaKhatri_Lab2
//{
//    abstract class Payment
//    {
//        protected string customerName;
//        protected double amount;

//        public Payment(string customerName, double amount)
//        {
//            this.customerName = customerName;
//            this.amount = amount;
//        }

//        public abstract void ProcessPayment();
//        public abstract void DisplayPaymentDetails();
//    }

//    class CreditCard : Payment
//    {
//        public CreditCard(string customerName, double amount)
//            : base(customerName, amount)
//        {
//        }

//        public override void ProcessPayment()
//        {
//            Console.WriteLine("Processing Credit Card Payment...");
//        }

//        public override void DisplayPaymentDetails()
//        {
//            Console.WriteLine("Customer Name: " + customerName);
//            Console.WriteLine("Amount: " + amount);
//            Console.WriteLine("Payment Type: Credit Card");
//        }
//    }

//    class DebitCard : Payment
//    {
//        public DebitCard(string customerName, double amount)
//            : base(customerName, amount)
//        {
//        }

//        public override void ProcessPayment()
//        {
//            Console.WriteLine("Processing Debit Card Payment...");
//        }

//        public override void DisplayPaymentDetails()
//        {
//            Console.WriteLine("Customer Name: " + customerName);
//            Console.WriteLine("Amount: " + amount);
//            Console.WriteLine("Payment Type: Debit Card");
//        }
//    }

//    class DigitalWallet : Payment
//    {
//        public DigitalWallet(string customerName, double amount)
//            : base(customerName, amount)
//        {
//        }

//        public override void ProcessPayment()
//        {
//            Console.WriteLine("Processing Digital Wallet Payment...");
//        }

//        public override void DisplayPaymentDetails()
//        {
//            Console.WriteLine("Customer Name: " + customerName);
//            Console.WriteLine("Amount: " + amount);
//            Console.WriteLine("Payment Type: Digital Wallet");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Payment p1 = new CreditCard("Alisha", 5000);
//            Payment p2 = new DebitCard("Ram", 3000);
//            Payment p3 = new DigitalWallet("Sita", 2000);

//            p1.ProcessPayment();
//            p1.DisplayPaymentDetails();

//            Console.WriteLine();

//            p2.ProcessPayment();
//            p2.DisplayPaymentDetails();

//            Console.WriteLine();

//            p3.ProcessPayment();
//            p3.DisplayPaymentDetails();

//            Console.ReadLine();
//        }
//    }
//}