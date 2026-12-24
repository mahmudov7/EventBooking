using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class EventCreateDto : IValidatableObject
{
    [Required, MaxLength(100)] public string Title { get; set; } = null!;
    [MaxLength(2000)] public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int VenueId { get; set; }
    public int OrganizerId { get; set; }
    [Required] public List<int> CategoryIds { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("EndDate must be after StartDate.", [nameof(EndDate)]);
    }
}

public class EventUpdateDto : EventCreateDto;

public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public string City { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal? MinPrice { get; set; }
}

public class EventDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = null!;
    public int VenueId { get; set; }
    public int OrganizerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public VenueDto Venue { get; set; } = null!;
    public string OrganizerName { get; set; } = null!;
    public List<CategoryDto> Categories { get; set; } = [];
    public List<TicketTypeDto> TicketTypes { get; set; } = [];
    public double? AverageRating { get; set; }
    public int ReviewsCount { get; set; }
}
