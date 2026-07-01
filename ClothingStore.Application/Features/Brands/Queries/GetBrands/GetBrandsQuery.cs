using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetBrands;

public class GetBrandsQuery : PagedRequest, IRequest<Result<PagedResult<BrandDto>>>
{
    public new string? SearchTerm { get; init; }
}
