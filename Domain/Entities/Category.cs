using Domain.Enums;

namespace Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<Event> Events { get; set; } = [];
}
