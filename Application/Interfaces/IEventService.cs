using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface IEventService
{
    Task<ApiResponse<PagedResult<EventDto>>> SearchAsync(EventFilter filter);
    Task<ApiResponse<EventDetailsDto>> GetAsync(int id);
    Task<ApiResponse<EventDetailsDto>> CreateAsync(EventCreateDto dto);
    Task<ApiResponse<EventDetailsDto>> UpdateAsync(int id, EventUpdateDto dto);
    Task<ApiResponse<bool>> PublishAsync(int id);
    Task<ApiResponse<bool>> CancelAsync(int id);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<TicketTypeDto>> AddTicketTypeAsync(int id, TicketTypeCreateDto dto);
    Task<ApiResponse<PagedResult<ReviewDto>>> GetReviewsAsync(int id, PageQuery query);
    Task<ApiResponse<ReviewDto>> AddReviewAsync(int id, ReviewCreateDto dto);
}
