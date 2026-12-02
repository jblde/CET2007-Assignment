using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public abstract class Room: Isuitable
    {
        private string roomId;
        private string name;
        private int capacity;
        private List<string> equipment;

        public string RoomId
        {
            get { return roomId; }
            set { roomId = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Capacity
        {
            get { return capacity; }
            set { capacity = value; }
        }
        public List<string> Equipment
        {
            get { return equipment; }
            set { equipment = value; }
        }
        public Room(string id, string name, int capacity, List<string> equipment)
        {
            this.roomId = id;
            this.name = name;
            this.capacity = capacity;
            this.equipment = equipment;
        }
        public bool HasRequiredEquipment(List<string>reqEquipment)
        {
            if (reqEquipment == null)
            {
                return true;
            }
            foreach (string item in reqEquipment)
                            {
                if (!this.equipment.Contains(item))
                {
                    return false;
                }
            }
            return true;
        }
        public virtual bool IsSuitable(Teaching teaching)
        {
            return this.capacity >= teaching.NumberOfStudents && HasRequiredEquipment(teaching.RequiredEquipment);
        }
        public override string ToString()
        {
            string equipmentList = string.Join(", ", this.equipment);
            return  $"ID: {this.roomId}, Name: {this.name}, Capacity: {this.capacity}, Equipment: {equipmentList}";
        }

    }
}
