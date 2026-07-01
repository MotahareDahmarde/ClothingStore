using ClothingStore.Application.Common.Models;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.DeleteProductImage;

public record DeleteProductImageCommand(int Id) : IRequest<Result>;
