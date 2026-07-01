using ClothingStore.Application.Common.Models;
using MediatR;

namespace ClothingStore.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest<Result>;
