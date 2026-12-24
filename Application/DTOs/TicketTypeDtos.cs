using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class TicketTypeCreateDto
{
    [Required, MaxLength(100)] public string Name { get; set; } = null!;
    [Range(0, 99999999)] public decimal Price { get; set; }
    [Range(0, 1000000)] public int Quantity { get; set; }
}

public class TicketTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int SoldCount { get; set; }
    public int Available { get; set; }
}
