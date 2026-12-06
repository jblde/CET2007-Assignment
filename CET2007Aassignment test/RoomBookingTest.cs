using CET2007_Assignment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace CET2007Aassignment_test
{
    [TestClass]
    public class RoomBookingTests
    {
        [TestMethod]
        public void ComputerLabManyStudents_Test()
        {
            ComputerLab lab = new ComputerLab("L201", "Computer Lab 1", 31, new List<string> { "Projector", "PC" }, 20);
            Teaching teaching = new Teaching("CET2007", 25, new List<string> { "Projector" }, new DateTime(2026, 12, 7), new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));

            bool result = lab.IsSuitable(teaching);

            Assert.IsFalse(result);
        }
        [TestMethod]
        public void SessionOverlap_Test()
        {
            DateTime date = new DateTime(2026, 12, 6);
            Teaching morning = new Teaching("CET2007", 20, new List<string>(), date, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Teaching afternoon = new Teaching("CET2007", 20, new List<string>(), date, new TimeSpan(11, 0, 0), new TimeSpan(13, 0, 0));

            bool overlaps = morning.OverlapsWith(afternoon);

            Assert.IsTrue(overlaps);
        }
        [TestMethod]
        public void OverlappingTimeSlot_ThrowsInvalidBookingException()
        {
            RoomScheduler scheduler = new RoomScheduler();
            scheduler.AddRoom(new StandardRoom("R101", "Room 101", 35, new List<string> { "Projector" }));
            DateTime date = new DateTime(2026, 12, 7);
            Teaching firstSession = new Teaching("CET2007", 20, new List<string> { "Projector" }, date, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Teaching clashSession = new Teaching("CET2008", 15, new List<string> { "Projector" }, date, new TimeSpan(11, 0, 0), new TimeSpan(13, 0, 0));
            scheduler.CreateBooking("R101", firstSession);

            Assert.ThrowsException<InvalidBookingException>(() =>
                scheduler.CreateBooking("R101", clashSession));
        }
        [TestMethod]
        public void SearchRoomById_NonExistentId_ReturnsNull()
        {
            RoomScheduler scheduler = new RoomScheduler();
            scheduler.AddRoom(new StandardRoom("R101", "Room 101", 35, new List<string>()));
            Room result = scheduler.SearchRoomById("R912");
            Assert.IsNull(result);
        }
        [TestMethod]
        public void SortRoomsByCapacity_UnsortedRooms_SortsAscending()
        {
            RoomScheduler scheduler = new RoomScheduler();
            scheduler.AddRoom(new LectureTheatre("LT01", "maintheatre", 150, new List<string>(), true));
            scheduler.AddRoom(new ComputerLab("L201", "Lab 201", 30, new List<string>(), 25));
            scheduler.AddRoom(new StandardRoom("R101", "Room 101", 50, new List<string>()));
            scheduler.SortRoomsByCapacity();
            Assert.AreEqual(30, scheduler.Rooms[0].Capacity);
            Assert.AreEqual(50, scheduler.Rooms[1].Capacity);
            Assert.AreEqual(150, scheduler.Rooms[2].Capacity);
        }
        [TestMethod]
        public void CreateBooking_NonExistentRoom_ThrowsExceptionWithCustomMessage()
        {
            RoomScheduler scheduler = new RoomScheduler();
            Teaching teaching = new Teaching("CET2007", 20, new List<string>(), new DateTime(2026, 12, 7), new TimeSpan(9, 0, 0), new TimeSpan(11, 0, 0));
            InvalidBookingException ex = Assert.ThrowsException<InvalidBookingException>(() =>
                scheduler.CreateBooking("R866", teaching));

            Assert.AreEqual("Room 'R866' not found.", ex.Message);
        }
    }
}
