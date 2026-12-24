using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class AttendeeCreateDto
{
    [Required, MaxLength(100)] public string FullName { get; set; } = null!;
    [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = null!;
}

public class AttendeeDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime RegisteredAt { get; set; }
}

public class AttendeeProfileDto
{
    public DateTime? DateOfBirth { get; set; }
    [MaxLength(100)] public string? City { get; set; }
    [MaxLength(2000)] public string? Bio { get; set; }
}
