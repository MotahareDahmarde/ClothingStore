using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.UpdateProductImage;

public record UpdateProductImageCommand(int Id, UpdateProductImageRequest Request)
    : IRequest<Result<ProductImageDto>>;
