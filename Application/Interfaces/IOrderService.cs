using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderDto dto);
    Task<ApiResponse<OrderDto>> GetAsync(int id);
    Task<ApiResponse<bool>> PayAsync(int id);
    Task<ApiResponse<bool>> CancelAsync(int id);
    Task<int> ExpireAsync();
}
