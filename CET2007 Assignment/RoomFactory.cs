using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class RoomFactory
    {
        public static Room CreateRoom(string roomType, string id, string name, int capacity, List<string> equipment, int workstations=0, bool hasMic = false)
        {
            switch (roomType.ToLower())
            {
                case "standard":
                    return new StandardRoom(id, name, capacity, equipment);
                case "lab":
                    return new ComputerLab(id, name, capacity, equipment,workstations);
                case "lecture":
                    return new LectureTheatre(id, name, capacity, equipment, hasMic);
                default:
                    throw new ArgumentException("Invalid room type");
            }
        }
    }
}
