using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.UpdateProductVariant;

public record UpdateProductVariantCommand(int Id, UpdateProductVariantRequest Request)
    : IRequest<Result<ProductVariantDto>>;
