using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class Booking
    {
        private string bookingId;
        private Room room;
        private Teaching teaching;

        public string BookingId
        {
            get { return bookingId; }
            set { bookingId = value; }
        }

        public Room Room
        {
            get { return room; }
            set { room = value; }
        }

        public Teaching Teaching
        {
            get { return teaching; }
            set { teaching = value; }
        }

        public Booking(string bookingId, Room room, Teaching teaching)
        {
            this.bookingId = bookingId;
            this.room = room;
            this.teaching = teaching;
        }

        public override string ToString()
        {
            return $"Booking ID: {this.bookingId}, Room: {this.room.Name} ({this.room.RoomId}), Module: {this.teaching.ModuleName}, Date: {this.teaching.Date:yyyy-MM-dd}, Time: {this.teaching.StartTime}-{this.teaching.EndTime}";
        }
    }
}
