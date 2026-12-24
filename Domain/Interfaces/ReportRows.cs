namespace Domain.Interfaces;

public class SalesRow
{
    public int TicketTypeId { get; set; }
    public int Sold { get; set; }
    public decimal Revenue { get; set; }
    public int CheckedIn { get; set; }
}

public class TopEventRow
{
    public int EventId { get; set; }
    public string Title { get; set; } = null!;
    public decimal Revenue { get; set; }
    public int Sold { get; set; }
}
