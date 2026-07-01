using ClothingStore.Application.Common.Models;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.DeleteProductVariant;

public record DeleteProductVariantCommand(int Id) : IRequest<Result>;
