using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    internal class Program
    {
            private static string dataFilePath = "bookings_data.json";

            static void Main(string[] args)
            {
                RoomScheduler scheduler = new RoomScheduler();
                scheduler.LoadFromJson(dataFilePath);

                if (scheduler.Rooms.Count == 0)
                {
                    AddSomeRooms(scheduler);
                }

                bool running = true;
                while (running)
                {
                    DisplayMenu();
                    Console.Write("Pick an option: ");
                    string choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AddNewRoom(scheduler);
                            break;
                        case "2":
                            ViewAllRooms(scheduler);
                            break;
                        case "3":
                            SearchById(scheduler);
                            break;
                        case "4":
                            SearchByName(scheduler);
                            break;
                        case "5":
                            SortAndDisplayRooms(scheduler);
                            break;
                        case "6":
                            CreateNewBooking(scheduler);
                            break;
                        case "7":
                            ViewAllBookings(scheduler);
                            break;
                        case "8":
                            scheduler.SaveToJson(dataFilePath);
                            break;
                        case "9":
                            scheduler.LoadFromJson(dataFilePath);
                            break;
                        case "0":
                            scheduler.SaveToJson(dataFilePath);
                            Console.WriteLine("Data saved. Exiting system...");
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }

                    Console.WriteLine();
                }
            }
     
            private static void DisplayMenu()//creating menu
            {
                Console.WriteLine("Room Booking System");
                Console.WriteLine("1. Add New Room");
                Console.WriteLine("2. View All Rooms");
                Console.WriteLine("3. Search Room by ID");
                Console.WriteLine("4. Search Rooms by Name");
                Console.WriteLine("5. Sort and Display Rooms by Capacity");
                Console.WriteLine("6. Create New Booking");
                Console.WriteLine("7. View All Bookings");
                Console.WriteLine("8. Save Data to JSON");
                Console.WriteLine("9. Load Data from JSON");
                Console.WriteLine("0. Exit");
            }

            private static void AddSomeRooms(RoomScheduler scheduler)
            {
                scheduler.AddRoom(RoomFactory.CreateRoom(
                    "standard", "R101", "david goldman", 35,
                    new List<string> { "Projector", "Whiteboard" }
                ));

                scheduler.AddRoom(RoomFactory.CreateRoom(
                    "lab", "L201", "computing prospect 009", 30,
                    new List<string> { "Projector", "Whiteboard", "PCs" },
                    workstations: 25
                ));

                scheduler.AddRoom(RoomFactory.CreateRoom(
                    "lecture", "LT01", "Reg Vardy", 150,
                    new List<string> { "Projector", "Audio System", "Whiteboard" },
                    hasMic: true
                ));
            }
            
            private static void AddNewRoom(RoomScheduler scheduler)// Prompts the user for room details and adds to scheduler.
        {
            try
                {
                    Console.WriteLine("Add New Room");
                    Console.Write("Room Type (Standard / Lab / Lecture): ");
                    string type = Console.ReadLine();

                    Console.Write("Room ID: ");
                    string id = Console.ReadLine();

                    Console.Write("Room Name: ");
                    string name = Console.ReadLine();

                    int capacity = ReadValidInt("Capacity: ", 1);
                    List<string> equipment = ReadEquipmentList("Equipment: ");

                    int workstations = 0;
                    bool hasMic = false;

                    if (type.ToLower() == "lab" || type.ToLower() == "computerlab")//prompt depending on room type
                {
                        workstations = ReadValidInt("Number of Workstations: ", 1);
                    }
                    else if (type.ToLower() == "lecture" || type.ToLower() == "lecturetheatre")
                    {
                        hasMic = ReadValidBool("Has Microphone System? (y/n): ");
                    }

                    Room newRoom = RoomFactory.CreateRoom(type, id, name, capacity, equipment, workstations, hasMic);//create room using factory
                scheduler.AddRoom(newRoom);
                    Console.WriteLine("Room added successfully!");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);//catching errors
            }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected error: " + ex.Message);
                }
            }
            
            private static void ViewAllRooms(RoomScheduler scheduler)//Displays all rooms stored
        {
                Console.WriteLine("All Rooms");

                if (scheduler.Rooms.Count == 0)
                {
                    Console.WriteLine("No rooms found.");
                    return;
                }

                foreach (Room room in scheduler.Rooms)
                {
                    Console.WriteLine(room.ToString());
                }
            }
        
        private static void SearchById(RoomScheduler scheduler)//using linear ssearch to find rooms
        {
                Console.Write("Enter Room ID to search: ");
                string id = Console.ReadLine();

                Room found = scheduler.SearchRoomById(id);

                if (found != null)
                {
                    Console.WriteLine("Room found:");
                    Console.WriteLine(found.ToString());
                }
                else
                {
                    Console.WriteLine($"No room found with ID '{id}'.");
                }
            }
            
            private static void SearchByName(RoomScheduler scheduler)
            {
                Console.Write(" search using room name: ");
                string name = Console.ReadLine();

                List<Room> matches = scheduler.SearchRoomsByName(name);

                if (matches.Count == 0)
                {
                    Console.WriteLine($"No rooms matched '{name}'.");
                    return;
                }

                Console.WriteLine($"Found {matches.Count} matching room:");
                foreach (Room room in matches)
                {
                    Console.WriteLine(room.ToString());
                }
            }

            private static void SortAndDisplayRooms(RoomScheduler scheduler)
            {
                scheduler.SortRoomsByCapacity();
                Console.WriteLine("Rooms sorted by capacity:");
                ViewAllRooms(scheduler);
            }

            private static void CreateNewBooking(RoomScheduler scheduler)
            {
                try
                {
                    Console.WriteLine("Create a Booking   ");
                    ViewAllRooms(scheduler);
                    Console.WriteLine();

                    Console.Write("Enter Room ID to book: ");
                    string roomId = Console.ReadLine();

                    Console.Write("Module Name (e.g. CET2007): ");
                    string moduleName = Console.ReadLine();

                    int students = ReadValidInt("Number of Students: ", 1);
                    List<string> reqEquipment = ReadEquipmentList("Required Equipment  or leave blank: ");
                    DateTime date = ReadValidDate("Session Date (yyyy-MM-dd): ");
                    TimeSpan startTime = ReadValidTime("Start Time (HH:mm): ");
                    TimeSpan endTime = ReadValidTime("End Time (HH:mm): ");

                    while (endTime <= startTime)
                    {
                        Console.WriteLine("End time must be after start time.");
                        endTime = ReadValidTime("End Time (HH:mm): ");
                    }

                    Teaching teaching = new Teaching(moduleName, students, reqEquipment, date, startTime, endTime);
                    scheduler.CreateBooking(roomId, teaching);
                    Console.WriteLine("Booking confirmed!");
                }
                catch (InvalidBookingException ex)
                {
                    Console.WriteLine("Booking rejected: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected error while booking: " + ex.Message);
                }
            }

            private static void ViewAllBookings(RoomScheduler scheduler)
            {
                Console.WriteLine("All Bookings");

                if (scheduler.Bookings.Count == 0)
                {
                    Console.WriteLine("No bookings recorded yet.");
                    return;
                }

                foreach (Booking booking in scheduler.Bookings)
                {
                    Console.WriteLine(booking.ToString());
                }
            }

            private static int ReadValidInt(string prompt, int minValue)
            {
                while (true)
                {
                    try
                    {
                        Console.Write(prompt);
                        int value = int.Parse(Console.ReadLine());

                        if (value < minValue)
                        {
                            Console.WriteLine($"Value must be at least {minValue}.");
                            continue;
                        }

                        return value;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid number. Please enter a whole number.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Number is too large. Please try again.");
                    }
                }
            }

            private static DateTime ReadValidDate(string prompt)
            {
                while (true)
                {
                    try
                    {
                        Console.Write(prompt);
                        return DateTime.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g. 2026-12-06).");
                    }
                }
            }

            private static TimeSpan ReadValidTime(string prompt)
            {
                while (true)
                {
                    try
                    {
                        Console.Write(prompt);
                        return TimeSpan.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid time format. Please use HH:mm (e.g. 09:30).");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Time out of range. Please enter a valid 24-hour time (00:00 to 23:59).");
                    }
                }
            }

            private static bool ReadValidBool(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine().Trim().ToLower();

                    if (input == "y" || input == "yes") return true;
                    if (input == "n" || input == "no") return false;

                    Console.WriteLine("Please enter 'y' or 'n'.");
                }
            }

            private static List<string> ReadEquipmentList(string prompt)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                List<string> equipment = new List<string>();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string[] parts = input.Split(',');
                    foreach (string part in parts)
                    {
                        string cleaned = part.Trim();
                        if (cleaned != "")
                        {
                            equipment.Add(cleaned);
                        }
                    }
                }

                return equipment;
            }
    }
}
