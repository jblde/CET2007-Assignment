using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class StandardRoom: Room
    {
        public StandardRoom(string id, string name, int capacity, List<string> equipment) : base(id, name, capacity, equipment)
        {
        }

        public override bool IsSuitable(Teaching teaching)
        {
            return base.IsSuitable(teaching);
        }
        public override string ToString()
        {
            return $"Standard Room: {base.ToString()}";
        }
    }
}
