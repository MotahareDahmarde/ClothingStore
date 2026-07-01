using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.UpdateBrand;

public record UpdateBrandCommand(int Id, UpdateBrandRequest Request) : IRequest<Result<BrandDto>>;
