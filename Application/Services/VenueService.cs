using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class VenueService(IVenueRepository venues, IUnitOfWork uow) : IVenueService
{
    public async Task<ApiResponse<VenueDto>> CreateAsync(VenueCreateDto dto)
    {
        var venue = new Venue { Name = dto.Name, Address = dto.Address, City = dto.City, Capacity = dto.Capacity };
        await venues.AddAsync(venue);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.Created, "Added venue.", new VenueDto
        { Id = venue.Id, Name = venue.Name, Address = venue.Address, City = venue.City, Capacity = venue.Capacity });
    }

    public async Task<ApiResponse<List<VenueDto>>> GetAllAsync() =>
        new(HttpStatusCode.OK, "List of venues.", await venues.ListAsync(Mappings.Venue));

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var venue = await venues.GetAsync(id);
        if (venue is null) return new(HttpStatusCode.NotFound, "Venue not found.");
        if (await venues.HasEventsAsync(id)) return new(HttpStatusCode.Conflict, "Venue has events.");
        venues.Remove(venue);
        await uow.SaveChangesAsync();
        return new(HttpStatusCode.NoContent, "Deleted venue.");
    }
}
