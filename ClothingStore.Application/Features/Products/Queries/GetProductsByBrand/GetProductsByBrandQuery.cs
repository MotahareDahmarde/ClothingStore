using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProductsByBrand;

public record GetProductsByBrandQuery(int BrandId, int PageNumber = 1, int PageSize = 10)
    : IRequest<Result<PagedResult<ProductDto>>>;
