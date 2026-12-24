using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class OrganizerService(IOrganizerRepository organizers, IEventRepository events, IUnitOfWork uow) : IOrganizerService
{
    public async Task<ApiResponse<OrganizerDto>> CreateAsync(OrganizerCreateDto dto)
    {
        var o = new Organizer { CompanyName = dto.CompanyName, ContactEmail = dto.ContactEmail, Phone = dto.Phone };
        await organizers.AddAsync(o);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.Created, "Added organizer.", new OrganizerDto
        { Id = o.Id, CompanyName = o.CompanyName, ContactEmail = o.ContactEmail, Phone = o.Phone });
    }

    public async Task<ApiResponse<List<OrganizerDto>>> GetAllAsync() =>
        new(HttpStatusCode.OK, "List of organizers.", await organizers.ListAsync(Mappings.Organizer));

    public async Task<ApiResponse<List<EventDto>>> GetEventsAsync(int id)
    {
        if (!await organizers.ExistsAsync(id)) return new(HttpStatusCode.NotFound, "Organizer not found.");
        return new(HttpStatusCode.OK, "Organizer events.", await events.ListByOrganizerAsync(id, Mappings.Event));
    }
}
