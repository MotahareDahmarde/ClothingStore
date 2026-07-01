using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Queries.GetProductVariantsByProduct;

public record GetProductVariantsByProductQuery(int ProductId)
    : IRequest<Result<List<ProductVariantDto>>>;
