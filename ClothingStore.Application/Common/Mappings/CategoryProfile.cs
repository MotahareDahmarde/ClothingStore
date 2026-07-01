using AutoMapper;
using ClothingStore.Application.Features.Categories.DTOs;
using ClothingStore.Domain.Entities;

namespace ClothingStore.Application.Common.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryDto>();
    }
}
