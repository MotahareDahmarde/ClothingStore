using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.CreateProductVariant;

public record CreateProductVariantCommand(CreateProductVariantRequest Request)
    : IRequest<Result<ProductVariantDto>>;
