using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProductsByCategory;

public record GetProductsByCategoryQuery(int CategoryId, int PageNumber = 1, int PageSize = 10)
    : IRequest<Result<PagedResult<ProductDto>>>;
