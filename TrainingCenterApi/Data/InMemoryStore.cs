using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public static class InMemoryStore
{
    public static List<Room> Rooms { get; } = new();
    public static List<Reservation> Reservations { get; } = new();
}
