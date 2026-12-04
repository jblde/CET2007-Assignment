using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using Microsoft.SqlServer.Server;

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
        public List<Booking> Bookings
        {
            get { return bookings; }
        }
        public RoomScheduler()
        {
            this.rooms = new List<Room>();
            this.bookings = new List<Booking>();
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
        public void SaveToJson(string filepath)
        {
            try
            {
                UniversityBookingData data = new UniversityBookingData();
                foreach (Room room in this.rooms)
                {
                    RoomRecord rd = new RoomRecord();
                    rd.RoomId = room.RoomId;
                    rd.Name = room.Name;
                    rd.Capacity = room.Capacity;
                    rd.Equipment = room.Equipment;

                    if (room is ComputerLab)
                    {
                        ComputerLab lab = (ComputerLab)room;
                        rd.RoomType = "Lab";
                        rd.Workstations = lab.Workstations;
                    }
                    else if (room is LectureTheatre)
                    {
                        LectureTheatre theatre = (LectureTheatre)room;
                        rd.RoomType = "Lecture";
                        rd.HasMicrophone = theatre.HasMicrophoneSystem;
                    }
                    else
                    {
                        rd.RoomType = "Standard";
                    }
                    data.Rooms.Add(rd);

                }
                foreach (Booking booking in this.bookings)
                {
                    BookingRecord br = new BookingRecord();
                    br.BookingId = booking.BookingId;
                    br.RoomId = booking.Room.RoomId;
                    br.ModuleName = booking.Teaching.ModuleName;
                    br.NumberOfStudents = booking.Teaching.NumberOfStudents;
                    br.RequiredEquipment = booking.Teaching.RequiredEquipment;
                    br.Date = booking.Teaching.Date;
                    br.StartTime = booking.Teaching.StartTime;
                    br.EndTime = booking.Teaching.EndTime;
                    data.Bookings.Add(br);
                }
                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filepath, json);
                BookingLogger.GetInstance().Log($"Room and booking info saved successfully.");
            }
            catch (IOException ex)
            {
                BookingLogger.GetInstance().Log(" File I/O Error while saving JSON data: " + ex.Message);
            }
            catch (Exception ex)
            {
                BookingLogger.GetInstance().Log("Unexpected error while saving JSON data: " + ex.Message);
            }
        }
        public void LoadFromJson(string filepath)
        {
            try
            {
                string jsonData = File.ReadAllText(filepath);
                UniversityBookingData data = JsonSerializer.Deserialize<UniversityBookingData>(jsonData);
                this.rooms.Clear();
                this.bookings.Clear();
                if (data != null)
                {
                    foreach (RoomRecord rd in data.Rooms)
                    {
                       Room room = RoomFactory.CreateRoom(rd.RoomType, rd.RoomId, rd.Name, rd.Capacity, rd.Equipment, rd.Workstations, rd.HasMicrophone);
                        this.rooms.Add(room);
                    }
                    foreach (BookingRecord br in data.Bookings)
                    {
                        Room linkedRoom = SearchRoomById(br.RoomId);
                        if (linkedRoom != null)
                        {
                            Teaching teaching = new Teaching(br.ModuleName, br.NumberOfStudents, br.RequiredEquipment, br.Date, br.StartTime, br.EndTime);
                            this.bookings.Add (new Booking(br.BookingId, linkedRoom, teaching));
                        }
                    }
                }
                BookingLogger.GetInstance().Log($"Room and booking info loaded successfully.");
            }
            catch (FileNotFoundException)

            {
                File.WriteAllText(filepath, "{}");
                BookingLogger.GetInstance().Log($"File not found - created a new JSON file:");
            }
            catch (JsonException ex)
            {
                BookingLogger.GetInstance().Log("Malformed JSON: " + ex.Message);
            }
            catch (Exception ex)
            {
                BookingLogger.GetInstance().Log("Unexpected error while loading JSON data: " + ex.Message);
            }
        }
    }
}
