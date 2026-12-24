using Domain.Enums;

namespace Domain.Entities;

public class TicketType
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int SoldCount { get; set; }
    public Event? Event { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = [];
}
