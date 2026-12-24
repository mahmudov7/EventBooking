using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface IOrganizerService
{
    Task<ApiResponse<OrganizerDto>> CreateAsync(OrganizerCreateDto dto);
    Task<ApiResponse<List<OrganizerDto>>> GetAllAsync();
    Task<ApiResponse<List<EventDto>>> GetEventsAsync(int id);
}
