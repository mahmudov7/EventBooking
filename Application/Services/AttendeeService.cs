using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class AttendeeService(IAttendeeRepository attendees, IOrderRepository orders, ITicketRepository tickets, IUnitOfWork uow) : IAttendeeService
{
    public async Task<ApiResponse<AttendeeDto>> CreateAsync(AttendeeCreateDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await attendees.EmailExistsAsync(email)) return new(HttpStatusCode.Conflict, "Email already exists.");
        var a = new Attendee { FullName = dto.FullName, Email = email, RegisteredAt = DateTime.UtcNow };
        await attendees.AddAsync(a);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.Created, "Added attendee.", new AttendeeDto
        { Id = a.Id, FullName = a.FullName, Email = a.Email, RegisteredAt = a.RegisteredAt });
    }

    public async Task<ApiResponse<PagedResult<AttendeeDto>>> GetPageAsync(PageQuery q)
    {
        var (items, total) = await attendees.PageAsync(q.Page, q.PageSize, Mappings.Attendee);
        return new(HttpStatusCode.OK, "List of attendees.", new(items, q.Page, q.PageSize, total));
    }

    public async Task<ApiResponse<AttendeeProfileDto>> SaveProfileAsync(int id, AttendeeProfileDto dto)
    {
        var attendee = await attendees.GetWithProfileAsync(id);
        if (attendee is null) return new(HttpStatusCode.NotFound, "Attendee not found.");
        attendee.Profile ??= new AttendeeProfile { AttendeeId = id };
        attendee.Profile.DateOfBirth = dto.DateOfBirth;
        attendee.Profile.City = dto.City;
        attendee.Profile.Bio = dto.Bio;
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.OK, "Profile saved.", dto);
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetOrdersAsync(int id, PageQuery q)
    {
        if (!await attendees.ExistsAsync(id)) return new(HttpStatusCode.NotFound, "Attendee not found.");
        var (items, total) = await orders.PageByAttendeeAsync(id, q.Page, q.PageSize, Mappings.Order);
        return new(HttpStatusCode.OK, "Order history.", new(items, q.Page, q.PageSize, total));
    }

    public async Task<ApiResponse<List<TicketDto>>> GetTicketsAsync(int id)
    {
        if (!await attendees.ExistsAsync(id)) return new(HttpStatusCode.NotFound, "Attendee not found.");
        return new(HttpStatusCode.OK, "Attendee tickets.", await tickets.ListByAttendeeAsync(id, Mappings.Ticket));
    }
}
