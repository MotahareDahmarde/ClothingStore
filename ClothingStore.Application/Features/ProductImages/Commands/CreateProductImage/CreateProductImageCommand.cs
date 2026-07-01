using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.CreateProductImage;

public record CreateProductImageCommand(CreateProductImageRequest Request)
    : IRequest<Result<ProductImageDto>>;
