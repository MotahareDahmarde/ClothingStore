using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesQuery : PagedRequest, IRequest<Result<PagedResult<CategoryDto>>>
{
    public new string? SearchTerm { get; init; }
}
