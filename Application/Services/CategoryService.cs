using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class CategoryService(ICategoryRepository categories) : ICategoryService
{
    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync() =>
        new(HttpStatusCode.OK, "List of categories.", await categories.ListAsync(Mappings.Category));
}
