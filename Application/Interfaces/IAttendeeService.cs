using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface IAttendeeService
{
    Task<ApiResponse<AttendeeDto>> CreateAsync(AttendeeCreateDto dto);
    Task<ApiResponse<PagedResult<AttendeeDto>>> GetPageAsync(PageQuery query);
    Task<ApiResponse<AttendeeProfileDto>> SaveProfileAsync(int id, AttendeeProfileDto dto);
    Task<ApiResponse<PagedResult<OrderDto>>> GetOrdersAsync(int id, PageQuery query);
    Task<ApiResponse<List<TicketDto>>> GetTicketsAsync(int id);
}
