using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<Result<ProductDto>>;
