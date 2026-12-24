using System.ComponentModel.DataAnnotations;

namespace Domain.Interfaces;

public class EventFilter
{
    public string? City { get; set; }
    public int? CategoryId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Search { get; set; }
    [RegularExpression("^(date|price|title)$")] public string SortBy { get; set; } = "date";
    [RegularExpression("^(asc|desc)$")] public string SortDir { get; set; } = "asc";
    [Range(1, 100000)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 10;
}
