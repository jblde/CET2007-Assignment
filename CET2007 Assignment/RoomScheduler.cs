using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace CET2007_Assignment
{
    public class RoomScheduler
    {
        private List<Room> rooms;
        private List<Booking> bookings;

        public List<Room> Rooms
        {
            get { return rooms; }
        }
        public RoomScheduler()
        {
            this.rooms = new List<Room>();
        }
        public void AddRoom(Room room)
        {
            if (room == null)
            {
                throw new ArgumentNullException("Room cannot be empty.");
            }
            this.rooms.Add(room);
            BookingLogger.GetInstance().Log($"Room added: {room.RoomId} - {room.Name}");
        }
        public Room SearchRoomById(string id)//linear search by ID
        {
            for (int i= 0; i< this.rooms.Count; i++)
            {
                if (this.rooms[i].RoomId.ToLower() == id.ToLower())
                {
                    return this.rooms[i];
                }
            }
            return null;

        }
        public List<Room> SearchRoomsByName(string name)//linear search by name
        {
            List<Room> results = new List<Room>();
            for (int i = 0; i <= this.rooms.Count - 1; i++)
            {
                if (this.rooms[i].Name.ToLower().Contains(name.ToLower()))
                {
                    results.Add(this.rooms[i]);
                }
            }
            return results;
        }
        public void SortRoomsByCapacity()
        {
            for (int i=0; i < this.rooms.Count -1; i++)
            {
                for (int j=0; j< this.rooms.Count -i -1; j++)
                {
                    if (this.rooms[j].Capacity > this.rooms[j + 1].Capacity)
                    {
                        Room temp = this.rooms[j];
                        this.rooms[j] = this.rooms[j + 1];
                        this.rooms[j + 1] = temp;
                    }
                }
            }
        }
        public bool CheckRoomSuitability(string roomId, Teaching teaching)
        {
            Room room = SearchRoomById(roomId);
            return room.IsSuitable(teaching);
        }
        public bool HasTimeOverlap(string roomId, Teaching teaching)
        {
            for (int i = 0; i< this.bookings.Count; i++)
            {
                Booking existing = this.bookings[i];
                if (existing.Teaching.OverlapsWith(teaching))
                {
                    return true;
                }
            }
            return false;
        }
        public bool CreateBooking(string roomId, Teaching teaching)
        {
            Room room = SearchRoomById(roomId);
            if (room == null)
            {
                BookingLogger.GetInstance().Log($"Booking failed: Room '{roomId}' not found.");
                throw new InvalidBookingException($"Room '{roomId}' not found.");
            }
            if (!room.IsSuitable(teaching))
            {
                BookingLogger.GetInstance().Log($"Booking failed: Room '{roomId}' cant be used for the {teaching.ModuleName}.");
                throw new InvalidBookingException($"Room '{roomId}' cant be used for the session.", roomId);
            }
            if (HasTimeOverlap(roomId, teaching))
            {
                BookingLogger.GetInstance().Log($"Booking failed: Room '{roomId}' is already booked for the {teaching.ModuleName}.");
                throw new InvalidBookingException($"Room '{roomId}' is already booked for the session.", roomId);
            }
            string bookingId = "B" + (this.bookings.Count + 1);
            Booking newBooking = new Booking(bookingId, room, teaching);
            this.bookings.Add(newBooking);
            
            BookingLogger.GetInstance().Log($"Booking created: {bookingId} for room '{roomId}' ({teaching.ModuleName})");
            return true;
        }
    }
}
