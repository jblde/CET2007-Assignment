using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class RoomRecord
    {
        public string RoomType { get; set; }
        public string RoomId { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<string> Equipment { get; set; }
        public int Workstations { get; set; }
        public bool HasMicrophone { get; set; }
    }

    public class BookingRecord
    {
        public string BookingId { get; set; }
        public string RoomId { get; set; }
        public string ModuleName { get; set; }
        public int NumberOfStudents { get; set; }
        public List<string> RequiredEquipment { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
    public class UniversityBookingData
    {
        public List<RoomRecord> Rooms { get; set; }
        public List<BookingRecord> Bookings { get; set; }

        public UniversityBookingData()
        {
            Rooms = new List<RoomRecord>();
            Bookings = new List<BookingRecord>();
        }
    }
}
