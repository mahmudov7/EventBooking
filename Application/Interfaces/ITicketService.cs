using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface ITicketService
{
    Task<ApiResponse<TicketDto>> GetAsync(Guid code);
    Task<ApiResponse<bool>> CheckInAsync(Guid code);
}
