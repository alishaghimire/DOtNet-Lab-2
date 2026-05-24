//using System;
//namespace AlishaKhatri_Lab2
//{ 
//// Single-Level Inheritance
//class Animal
//{
//    public void Eat() => Console.WriteLine("Animal Eats");
//}
//class Dog : Animal
//{
//    public void Bark() => Console.WriteLine("Dog Barks");
//}

//// Multi-Level Inheritance
//class A
//{
//    public void ShowA() => Console.WriteLine("Hello this is class A");
//}
//class B : A
//{
//    public void ShowB() => Console.WriteLine("Hello this is Class B");
//}
//class C : B
//{
//    public void ShowC() => Console.WriteLine("Hello this is Class C");
//}

//// Hierarchical Inheritance
//class Parent
//{
//    public void Display() => Console.WriteLine("Parent Class");
//}
//class Child1 : Parent
//{
//    public void Show1() => Console.WriteLine("Child1");
//}
//class Child2 : Parent
//{
//    public void Show2() => Console.WriteLine("Child2");
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Single-Level Inheritance");
//        Dog d = new Dog();
//        d.Eat();
//        d.Bark();

//        Console.WriteLine("\nMulti-Level Inheritance");
//        C c = new C();
//        c.ShowA();
//        c.ShowB();
//        c.ShowC();

//        Console.WriteLine("\nHierarchical Inheritance");
//        Child1 c1 = new Child1();
//        c1.Display();
//        c1.Show1();

//        Child2 c2 = new Child2();
//        c2.Display();
//        c2.Show2();
//    }
//}
//}