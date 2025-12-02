using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efficient_Ticketing_System
{
	public class q3_Patient
	{
        public string Name { get; set; }
        public int Priority { get; set; }

        public q3_Patient(string name, int priority)
        {
            Name = name;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"Patient: {Name} | Priority: {Priority}";
        }
    }
}
