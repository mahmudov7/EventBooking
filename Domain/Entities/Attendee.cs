using Domain.Enums;

namespace Domain.Entities;

public class Attendee
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime RegisteredAt { get; set; }
    public AttendeeProfile? Profile { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<Ticket> Tickets { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
