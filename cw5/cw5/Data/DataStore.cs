using cw5.Models;

namespace cw5.Data;

public static class DataStore
{
    public static List<Room> Rooms = new List<Room>
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 202", BuildingCode = "B", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Room 10", BuildingCode = "A", Floor = 0, Capacity = 10, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Room 305", BuildingCode = "C", Floor = 3, Capacity = 50, HasProjector = true, IsActive = false }
    };

    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Jan Kowalski",
            Topic = "REST API",
            Date = DateTime.Today,
            StartTime = new TimeSpan(10,0,0),
            EndTime = new TimeSpan(12,0,0),
            Status = "confirmed"
        }
    };
}