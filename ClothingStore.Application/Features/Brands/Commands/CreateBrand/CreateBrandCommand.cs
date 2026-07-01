using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.CreateBrand;

public record CreateBrandCommand(CreateBrandRequest Request) : IRequest<Result<BrandDto>>;
