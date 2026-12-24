using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class EventService(IEventRepository events, IVenueRepository venues, IOrganizerRepository organizers,
    ICategoryRepository categories, IAttendeeRepository attendees, IOrderRepository orders,
    ITicketRepository tickets, IUnitOfWork uow) : IEventService
{
    public async Task<ApiResponse<PagedResult<EventDto>>> SearchAsync(EventFilter f)
    {
        var (items, total) = await events.SearchAsync(f, Mappings.Event);
        return new(HttpStatusCode.OK, "List of events.", new(items, f.Page, f.PageSize, total));
    }

    public async Task<ApiResponse<EventDetailsDto>> GetAsync(int id)
    {
        var ev = await events.GetDetailsAsync(id);
        return ev is null
            ? new(HttpStatusCode.NotFound, "Event not found.")
            : new(HttpStatusCode.OK, "Event details.", ev.ToDetailsDto());
    }

    public async Task<ApiResponse<EventDetailsDto>> CreateAsync(EventCreateDto dto)
    {
        var (list, error) = await CheckReferencesAsync(dto);
        if (error is not null) return new(HttpStatusCode.NotFound, error);
        var ev = new Event { Status = EventStatus.Draft };
        Apply(ev, dto, list);
        await events.AddAsync(ev);
        await uow.SaveChangesAsync();
        var created = await events.GetDetailsAsync(ev.Id);
        return new(HttpStatusCode.Created, "Added event.", created!.ToDetailsDto());
    }

    public async Task<ApiResponse<EventDetailsDto>> UpdateAsync(int id, EventUpdateDto dto)
    {
        var ev = await events.GetForEditAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        if (ev.Status != EventStatus.Draft) return new(HttpStatusCode.Conflict, "Only Draft events can be edited.");
        var (list, error) = await CheckReferencesAsync(dto);
        if (error is not null) return new(HttpStatusCode.NotFound, error);
        Apply(ev, dto, list);
        ev.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync();
        var updated = await events.GetDetailsAsync(id);
        return new(HttpStatusCode.OK, "Updated event.", updated!.ToDetailsDto());
    }

    public async Task<ApiResponse<bool>> PublishAsync(int id)
    {
        var ev = await events.GetAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        if (ev.Status != EventStatus.Draft) return new(HttpStatusCode.Conflict, "Only Draft events can be published.");
        if ((await events.GetEventTicketTypesAsync(id)).Count == 0)
            return new(HttpStatusCode.Conflict, "Event has no ticket types.");
        ev.Status = EventStatus.Published;
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Published event.", true);
    }

    public Task<ApiResponse<bool>> CancelAsync(int id) => uow.InTransactionAsync<ApiResponse<bool>>(async () =>
    {
        var ev = await events.GetAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        if (ev.Status is EventStatus.Cancelled or EventStatus.Completed)
            return new(HttpStatusCode.Conflict, "Event cannot be cancelled.");
        ev.Status = EventStatus.Cancelled;
        foreach (var order in await orders.GetActiveByEventAsync(id))
            order.Release(OrderStatus.Cancelled);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Cancelled event.", true);
    });

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ev = await events.GetAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        ev.IsDeleted = true;
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.NoContent, "Deleted event.");
    }

    public async Task<ApiResponse<TicketTypeDto>> AddTicketTypeAsync(int id, TicketTypeCreateDto dto)
    {
        var ev = await events.GetAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        if (ev.Status is EventStatus.Cancelled or EventStatus.Completed)
            return new(HttpStatusCode.Conflict, "Event is closed.");
        var type = new TicketType { EventId = id, Name = dto.Name, Price = dto.Price, Quantity = dto.Quantity };
        await events.AddTicketTypeAsync(type);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.Created, "Added ticket type.", type.ToDto());
    }

    public async Task<ApiResponse<PagedResult<ReviewDto>>> GetReviewsAsync(int id, PageQuery q)
    {
        if (!await events.ExistsAsync(id)) return new(HttpStatusCode.NotFound, "Event not found.");
        var (items, total) = await events.PageReviewsAsync(id, q.Page, q.PageSize, Mappings.Review);
        return new(HttpStatusCode.OK, "Event reviews.", new(items, q.Page, q.PageSize, total));
    }

    public async Task<ApiResponse<ReviewDto>> AddReviewAsync(int id, ReviewCreateDto dto)
    {
        var ev = await events.GetAsync(id);
        if (ev is null) return new(HttpStatusCode.NotFound, "Event not found.");
        if (!await attendees.ExistsAsync(dto.AttendeeId)) return new(HttpStatusCode.NotFound, "Attendee not found.");
        if (ev.Status == EventStatus.Cancelled || ev.EndDate > DateTime.UtcNow)
            return new(HttpStatusCode.Conflict, "Event has not finished.");
        if (!await tickets.HasCheckedInAsync(dto.AttendeeId, id))
            return new(HttpStatusCode.Conflict, "Attendee has no checked-in ticket.");
        if (await events.HasReviewAsync(id, dto.AttendeeId))
            return new(HttpStatusCode.Conflict, "Review already exists.");
        var r = new Review { EventId = id, AttendeeId = dto.AttendeeId, Rating = dto.Rating, Comment = dto.Comment };
        await events.AddReviewAsync(r);
        await uow.SaveChangesAsync();
        var (items, _) = await events.PageReviewsAsync(id, 1, int.MaxValue, Mappings.Review);
        return new(HttpStatusCode.Created, "Added review.", items.Single(x => x.Id == r.Id));
    }

    private async Task<(List<Category> Categories, string? Error)> CheckReferencesAsync(EventCreateDto dto)
    {
        if (await venues.GetAsync(dto.VenueId) is null) return ([], "Venue not found.");
        if (!await organizers.ExistsAsync(dto.OrganizerId)) return ([], "Organizer not found.");
        var ids = dto.CategoryIds.Distinct().ToList();
        var list = await categories.GetByIdsAsync(ids);
        return list.Count == ids.Count ? (list, null) : ([], "Category not found.");
    }

    private static void Apply(Event ev, EventCreateDto dto, List<Category> list)
    {
        ev.Title = dto.Title;
        ev.Description = dto.Description;
        ev.StartDate = dto.StartDate;
        ev.EndDate = dto.EndDate;
        ev.VenueId = dto.VenueId;
        ev.OrganizerId = dto.OrganizerId;
        ev.Categories.Clear();
        foreach (var c in list) ev.Categories.Add(c);
    }
}
