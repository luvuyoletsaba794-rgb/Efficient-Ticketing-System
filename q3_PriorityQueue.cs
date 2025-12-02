using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efficient_Ticketing_System
{
	public class q3_PriorityQueue
	{
        private Queue<q3_Patient>[] queues;

        public q3_PriorityQueue()
        {
            queues = new Queue<q3_Patient>[5];
            for (int i = 0; i < 5; i++)
            {
                queues[i] = new Queue<q3_Patient>();
            }
        }

        public void Enqueue(q3_Patient patient)
        {
            if (patient.Priority < 0 || patient.Priority > 4)
            {
                Console.WriteLine("Invalid priority. Must be between 0 and 4.");
                return;
            }

            queues[patient.Priority].Enqueue(patient);
            Console.WriteLine("✅ Added " + patient.Name + " with priority " + patient.Priority);
        }

        public q3_Patient Dequeue()
        {
            for (int i = 4; i >= 0; i--)
            {
                if (queues[i].Count > 0)
                {
                    q3_Patient patient = queues[i].Dequeue();
                    Console.WriteLine("➡️  Serving " + patient.Name + " (Priority " + patient.Priority + ")");
                    return patient;
                }
            }

            Console.WriteLine("⚠️ No patients left to serve.");
            return null;
        }

        public void DisplayAll()
        {
            Console.WriteLine("\n=== Current Patient Queue ===");

            for (int i = 4; i >= 0; i--)
            {
                Console.WriteLine("\nPriority " + i + ":");
                if (queues[i].Count == 0)
                {
                    Console.WriteLine("  (empty)");
                }
                else
                {
                    foreach (q3_Patient p in queues[i])
                    {
                        Console.WriteLine("  " + p.ToString());
                    }
                }
            }
        }

        public bool IsEmpty()
        {
            for (int i = 0; i < queues.Length; i++)
            {
                if (queues[i].Count > 0)
                    return false;
            }
            return true;
        }
    }
}
