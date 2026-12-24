using Domain.Enums;

namespace Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int AttendeeId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public Attendee? Attendee { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = [];

    // Tickets[].TicketType must be loaded
    public void Release(OrderStatus status)
    {
        Status = status;
        foreach (var ticket in Tickets)
            ticket.TicketType!.SoldCount--;
    }
}
