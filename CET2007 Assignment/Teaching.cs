using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class Teaching
    {
        private string moduleName;
        private int numberOfStudents;
        private List<string> requiredEquipment;
        private DateTime date;
        private TimeSpan startTime;
        private TimeSpan endTime;

        public string ModuleName
        {
            get { return moduleName; }
            set { moduleName = value; }
        }
        public int NumberOfStudents
        {
            get { return numberOfStudents; }
            set { numberOfStudents = value; }
        }
        public List<string> RequiredEquipment
        {
            get { return requiredEquipment; }
            set { requiredEquipment = value; }
        }
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }
        public TimeSpan StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }
        public TimeSpan EndTime
        {
            get { return endTime; }
            set { endTime = value; }
        }
        public Teaching(string moduleName, int numberOfStudents, List<string> requiredEquipment, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            this.moduleName = moduleName;
            this.numberOfStudents = numberOfStudents;
            this.requiredEquipment = requiredEquipment;
            this.date = date;
            this.startTime = startTime;
            this.endTime = endTime;
        }
        public bool OverlapsWith(Teaching other)
        {
            if (this.date != other.date)
            {
                return false;
            }
            return this.startTime < other.endTime && this.endTime > other.startTime;
        }
    }

}
