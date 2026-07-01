using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetAllBrands;

public record GetAllBrandsQuery : IRequest<Result<List<BrandDto>>>;
