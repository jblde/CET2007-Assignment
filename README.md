# CET2007 Assignment
## University Room Booking System
Console application built using c# for scenario 3
##Purpose of the application
This application helps university staff to manage rooms and bookings. It supports three types of rooms which are standard room, lecture theatre and computerlab
The application can search for rooms by room Id or name. It can also sort rooms.
All rooms and bookings are saved to bookings-data.Json
All system activity and errors are written to a text log file

## Design choices
I used the Factory Pattern by creating a RoomFactory class with a Create Room()method so that creating StandardRoom, ComputerLab, and LectureTheatre objects happens in one central place instead of inside Program.cs or LoadFromJson().
I also used the Singleton Pattern for BookingLogger using a private constructor and a GetInstance() method. I did this to ensure the entire application uses a single logger instance when writing timestamped events to logs.txt.
I created an interface called Isuitable which Room implements. This ensures every room supports checks for suitability consistently.

### Search and Sorting Algorithms

My application stores both rooms and bookings inside RoomScheduler.
For searching, I wrote manual linear search methods to find rooms by ID or name.
I also wrote a manual bubble sort method  to sort rooms .

### Error Handling and Exceptions

To prevent errors and stop the program from crashing, I added  input validation alongside try-catch blocks and a custom exception class called InvalidBookingException.
InvalidBookingException is thrown when a room ID does not exist, when a room is not suitable for a teaching session, or when a booking clashes with an existing time slot.
I also handled file errors such as FileNotFoundException inside SaveToJson() and LoadFromJson(), and ArgumentException for invalid room types in RoomFactory. 

## How to run
Download the repository from Github and open Cet2007 in visual studio 2026
Start the application, make sure Cet 2007 assignment is the startup project
