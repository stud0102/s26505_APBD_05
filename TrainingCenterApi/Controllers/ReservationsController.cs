using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> query = InMemoryStore.Reservations;

        if (date.HasValue)
        {
            query = query.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(query.OrderBy(r => r.Id));
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
        {
            return BadRequest(new { message = "Room does not exist." });
        }

        if (!room.IsActive)
        {
            return BadRequest(new { message = "Cannot create reservation for inactive room." });
        }

        if (HasTimeConflict(reservation))
        {
            return Conflict(new { message = "Reservation conflicts with an existing reservation for the same room." });
        }

        var newReservation = new Reservation
        {
            Id = InMemoryStore.Reservations.Any() ? InMemoryStore.Reservations.Max(r => r.Id) + 1 : 1,
            RoomId = reservation.RoomId,
            OrganizerName = reservation.OrganizerName,
            Topic = reservation.Topic,
            Date = reservation.Date,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            Status = reservation.Status
        };

        InMemoryStore.Reservations.Add(newReservation);

        return CreatedAtAction(nameof(GetById), new { id = newReservation.Id }, newReservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation is null)
        {
            return NotFound();
        }

        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room is null)
        {
            return BadRequest(new { message = "Room does not exist." });
        }

        if (!room.IsActive)
        {
            return BadRequest(new { message = "Cannot assign reservation to inactive room." });
        }

        if (HasTimeConflict(updatedReservation, id))
        {
            return Conflict(new { message = "Reservation conflicts with an existing reservation for the same room." });
        }

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound();
        }

        InMemoryStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private static bool HasTimeConflict(Reservation candidate, int? currentReservationId = null)
    {
        return InMemoryStore.Reservations.Any(existing =>
            existing.Id != currentReservationId &&
            existing.RoomId == candidate.RoomId &&
            existing.Date == candidate.Date &&
            !string.Equals(existing.Status, "cancelled", StringComparison.OrdinalIgnoreCase) &&
            candidate.StartTime < existing.EndTime &&
            candidate.EndTime > existing.StartTime);
    }
}
