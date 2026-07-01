using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(int Id, UpdateProductRequest Request) : IRequest<Result<ProductDto>>;
