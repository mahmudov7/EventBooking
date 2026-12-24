using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface IVenueService
{
    Task<ApiResponse<VenueDto>> CreateAsync(VenueCreateDto dto);
    Task<ApiResponse<List<VenueDto>>> GetAllAsync();
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
