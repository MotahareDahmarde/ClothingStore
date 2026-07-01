using AutoMapper;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Domain.Entities;

namespace ClothingStore.Application.Common.Mappings;

public class BrandProfile : Profile
{
    public BrandProfile()
    {
        CreateMap<Brand, BrandDto>();
    }
}
