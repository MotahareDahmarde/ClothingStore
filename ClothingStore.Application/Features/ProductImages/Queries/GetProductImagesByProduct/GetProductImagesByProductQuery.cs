using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Queries.GetProductImagesByProduct;

public record GetProductImagesByProductQuery(int ProductId)
    : IRequest<Result<List<ProductImageDto>>>;
