using System.Linq.Expressions;
using Application.DTOs;
using Domain.Entities;

namespace Application.Services;

public static class Mappings
{
    public static readonly Expression<Func<Venue, VenueDto>> Venue = v => new VenueDto
    { Id = v.Id, Name = v.Name, Address = v.Address, City = v.City, Capacity = v.Capacity };

    public static readonly Expression<Func<Organizer, OrganizerDto>> Organizer = o => new OrganizerDto
    { Id = o.Id, CompanyName = o.CompanyName, ContactEmail = o.ContactEmail, Phone = o.Phone };

    public static readonly Expression<Func<Category, CategoryDto>> Category = c => new CategoryDto
    { Id = c.Id, Name = c.Name };

    public static readonly Expression<Func<Event, EventDto>> Event = e => new EventDto
    {
        Id = e.Id,
        Title = e.Title,
        StartDate = e.StartDate,
        City = e.Venue!.City,
        Status = e.Status.ToString(),
        MinPrice = e.TicketTypes.Select(t => (decimal?)t.Price).Min()
    };

    public static readonly Expression<Func<Attendee, AttendeeDto>> Attendee = a => new AttendeeDto
    { Id = a.Id, FullName = a.FullName, Email = a.Email, RegisteredAt = a.RegisteredAt };

    public static readonly Expression<Func<Ticket, TicketDto>> Ticket = t => new TicketDto
    {
        Code = t.Code,
        EventTitle = t.TicketType!.Event!.Title,
        TicketTypeName = t.TicketType.Name,
        Price = t.Price,
        IsCheckedIn = t.IsCheckedIn
    };

    public static readonly Expression<Func<Order, OrderDto>> Order = o => new OrderDto
    {
        Id = o.Id,
        Status = o.Status.ToString(),
        TotalAmount = o.TotalAmount,
        CreatedAt = o.CreatedAt,
        Tickets = o.Tickets.AsQueryable().Select(Ticket).ToList()
    };

    public static readonly Expression<Func<Review, ReviewDto>> Review = r => new ReviewDto
    {
        Id = r.Id,
        AttendeeId = r.AttendeeId,
        AttendeeName = r.Attendee!.FullName,
        Rating = r.Rating,
        Comment = r.Comment,
        CreatedAt = r.CreatedAt
    };

    public static TicketTypeDto ToDto(this TicketType t) => new()
    { Id = t.Id, Name = t.Name, Price = t.Price, Quantity = t.Quantity, SoldCount = t.SoldCount, Available = t.Quantity - t.SoldCount };

    public static EventDetailsDto ToDetailsDto(this Event e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        Description = e.Description,
        StartDate = e.StartDate,
        EndDate = e.EndDate,
        Status = e.Status.ToString(),
        VenueId = e.VenueId,
        OrganizerId = e.OrganizerId,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt,
        IsDeleted = e.IsDeleted,
        Venue = new VenueDto
        {
            Id = e.Venue!.Id, Name = e.Venue.Name, Address = e.Venue.Address,
            City = e.Venue.City, Capacity = e.Venue.Capacity
        },
        OrganizerName = e.Organizer!.CompanyName,
        Categories = e.Categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToList(),
        TicketTypes = e.TicketTypes.Select(t => t.ToDto()).ToList(),
        AverageRating = e.Reviews.Count == 0 ? null : e.Reviews.Average(r => r.Rating),
        ReviewsCount = e.Reviews.Count
    };
}
