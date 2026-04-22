using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public static class SeedData
{
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        InMemoryStore.Rooms.Clear();
        InMemoryStore.Reservations.Clear();

        InMemoryStore.Rooms.AddRange(new List<Room>
        {
            new() { Id = 1, Name = "Sala A101", BuildingCode = "A", Floor = 1, Capacity = 18, HasProjector = true, IsActive = true },
            new() { Id = 2, Name = "Sala A202", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true },
            new() { Id = 3, Name = "Sala B015", BuildingCode = "B", Floor = 0, Capacity = 12, HasProjector = false, IsActive = true },
            new() { Id = 4, Name = "Lab C301", BuildingCode = "C", Floor = 3, Capacity = 24, HasProjector = true, IsActive = false },
            new() { Id = 5, Name = "Sala B210", BuildingCode = "B", Floor = 2, Capacity = 40, HasProjector = true, IsActive = true }
        });

        InMemoryStore.Reservations.AddRange(new List<Reservation>
        {
            new() { Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska", Topic = "Warsztaty z HTTP", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
            new() { Id = 2, RoomId = 2, OrganizerName = "Piotr Nowak", Topic = "Konsultacje ASP.NET", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "planned" },
            new() { Id = 3, RoomId = 3, OrganizerName = "Katarzyna Zielińska", Topic = "Szkolenie z Postmana", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 0), Status = "confirmed" },
            new() { Id = 4, RoomId = 5, OrganizerName = "Marek Krawczyk", Topic = "Warsztaty REST", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "confirmed" },
            new() { Id = 5, RoomId = 2, OrganizerName = "Joanna Wiśniewska", Topic = "Spotkanie organizacyjne", Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 30), Status = "cancelled" },
            new() { Id = 6, RoomId = 1, OrganizerName = "Tomasz Lewandowski", Topic = "Konsultacje projektowe", Date = new DateOnly(2026, 5, 14), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(13, 0), Status = "planned" }
        });

        _initialized = true;
    }
}
