using Application.DTOs;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryDto>>> GetAllAsync();
}
