using Domain.Enums;

namespace Domain.Entities;

public class Venue
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public int Capacity { get; set; }
    public ICollection<Event> Events { get; set; } = [];
}
