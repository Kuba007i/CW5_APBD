using cw5.Data;
using cw5.Models;

namespace cw5.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var res = DataStore.Reservations.AsQueryable();

        if (date.HasValue)
            res = res.Where(r => r.Date.Date == date.Value.Date);

        if (!string.IsNullOrEmpty(status))
            res = res.Where(r => r.Status == status);

        if (roomId.HasValue)
            res = res.Where(r => r.RoomId == roomId);

        return Ok(res.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        return Ok(res);
    }

    [HttpPost]
    public IActionResult Create(Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null)
            return NotFound("Room does not exist");

        if (!room.IsActive)
            return Conflict("Room is inactive");

        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest("EndTime must be later than StartTime");

        bool conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date.Date == reservation.Date.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime);

        if (conflict)
            return Conflict("Time conflict");

        reservation.Id = DataStore.Reservations.Max(r => r.Id) + 1;
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Reservation updated)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        res.RoomId = updated.RoomId;
        res.OrganizerName = updated.OrganizerName;
        res.Topic = updated.Topic;
        res.Date = updated.Date;
        res.StartTime = updated.StartTime;
        res.EndTime = updated.EndTime;
        res.Status = updated.Status;

        return Ok(res);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        DataStore.Reservations.Remove(res);
        return NoContent();
    }
}