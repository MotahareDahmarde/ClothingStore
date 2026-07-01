using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetBrandById;

public record GetBrandByIdQuery(int Id) : IRequest<Result<BrandDto>>;
