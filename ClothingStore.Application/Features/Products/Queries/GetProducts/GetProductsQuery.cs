using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProducts;

public class GetProductsQuery : PagedRequest, IRequest<Result<PagedResult<ProductDto>>>
{
    public int? CategoryId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? IsActive { get; init; }
}
