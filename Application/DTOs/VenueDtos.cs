using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class VenueCreateDto
{
    [Required, MaxLength(100)] public string Name { get; set; } = null!;
    [Required, MaxLength(200)] public string Address { get; set; } = null!;
    [Required, MaxLength(100)] public string City { get; set; } = null!;
    [Range(1, 1000000)] public int Capacity { get; set; }
}

public class VenueDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public int Capacity { get; set; }
}
