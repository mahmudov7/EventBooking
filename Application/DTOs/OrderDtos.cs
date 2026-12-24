using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateOrderDto
{
    public int AttendeeId { get; set; }
    [Required, MinLength(1)] public List<OrderItemDto> Items { get; set; } = [];
}

public class OrderItemDto
{
    public int TicketTypeId { get; set; }
    [Range(1, 5)] public int Quantity { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TicketDto> Tickets { get; set; } = [];
}

public class TicketDto
{
    public Guid Code { get; set; }
    public string EventTitle { get; set; } = null!;
    public string TicketTypeName { get; set; } = null!;
    public decimal Price { get; set; }
    public bool IsCheckedIn { get; set; }
}
