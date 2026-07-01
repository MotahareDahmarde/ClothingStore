using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(CreateProductRequest Request) : IRequest<Result<ProductDto>>;
