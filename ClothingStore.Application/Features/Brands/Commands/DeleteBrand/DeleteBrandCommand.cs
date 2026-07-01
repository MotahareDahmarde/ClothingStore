using ClothingStore.Application.Common.Models;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.DeleteBrand;

public record DeleteBrandCommand(int Id) : IRequest<Result>;
