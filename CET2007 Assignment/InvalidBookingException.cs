using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class InvalidBookingException : Exception
    {
        private string roomId;
        public string RoomId
        {
            get { return roomId; }
        }
        public InvalidBookingException(string message)
            : base(message)
        {
        }

        public InvalidBookingException(string message, string roomId)
            : base(message)
        {
            this.roomId = roomId;
        }
    }
}
