using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efficient_Ticketing_System
{
	class Program
	{
		static void Main(string[] args)
		{
            Console.WriteLine("Question 3: Priority Queue System\n");

            q3_PriorityQueue queue = new q3_PriorityQueue();

            queue.Enqueue(new q3_Patient("Alice", 2));
            queue.Enqueue(new q3_Patient("Bob", 4));
            queue.Enqueue(new q3_Patient("Charlie", 1));
            queue.Enqueue(new q3_Patient("Diana", 3));
            queue.Enqueue(new q3_Patient("Ethan", 4));
            queue.Enqueue(new q3_Patient("Faith", 0));

            queue.DisplayAll();

            Console.WriteLine("\n=== Serving Patients ===");
            while (!queue.IsEmpty())
            {
                queue.Dequeue();
            }

            Console.WriteLine("\nAll patients have been served.");
            Console.ReadLine();
        }
	}
}
