using Domain.Enums;

namespace Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int AttendeeId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public Event? Event { get; set; }
    public Attendee? Attendee { get; set; }
}
