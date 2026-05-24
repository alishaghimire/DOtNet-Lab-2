using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlishaKhatri_Lab2
{

    class Program
    {
        static void Main()
        {
            // List
            List<int> list = new List<int>() { 10, 20, 30 };
            Console.WriteLine("List:");
            foreach (int i in list)
                Console.WriteLine(i);

            // Stack
            Stack<int> stack = new Stack<int>();
            stack.Push(1);
            stack.Push(2);
            Console.WriteLine("\nStack Pop: " + stack.Pop());

            // Queue
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(100);
            queue.Enqueue(200);
            Console.WriteLine("Queue Dequeue: " + queue.Dequeue());

            // LinkedList
            LinkedList<string> ll = new LinkedList<string>();
            ll.AddLast("A");
            ll.AddLast("B");
            Console.WriteLine("\nLinkedList:");
            foreach (string s in ll)
                Console.WriteLine(s);

            // Dictionary
            Dictionary<int, string> dict = new Dictionary<int, string>();
            dict.Add(1, "Ram");
            dict.Add(2, "Shyam");

            Console.WriteLine("\nDictionary:");
            foreach (var item in dict)
                Console.WriteLine(item.Key + " : " + item.Value);
        }
    }
}
