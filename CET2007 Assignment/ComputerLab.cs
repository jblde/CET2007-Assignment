using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    
        public class ComputerLab: Room
        {
            private int workstations;
            public int Workstations
            {
                get { return workstations; }
                set { workstations = value; }
            }
            public ComputerLab(string id, string name, int capacity, List<string> equipment, int workstations) : base(id, name, capacity, equipment)
            {
                this.workstations = workstations;
            }
            public override bool IsSuitable(Teaching teaching)
            {
                return base.IsSuitable(teaching) && this.workstations >= teaching.NumberOfStudents;
            }
            public override string ToString()
            {
                return $"Computer Lab: {base.ToString()}, Workstations: {this.workstations}";
            }
        }
}
