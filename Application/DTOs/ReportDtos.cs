using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class TicketTypeSalesDto
{
    public int TicketTypeId { get; set; }
    public string Name { get; set; } = null!;
    public int Sold { get; set; }
    public decimal Revenue { get; set; }
    public double OccupancyPercent { get; set; }
    public double CheckInPercent { get; set; }
}

public class TopEventDto
{
    public int EventId { get; set; }
    public string Title { get; set; } = null!;
    public int Sold { get; set; }
    public decimal Revenue { get; set; }
}
