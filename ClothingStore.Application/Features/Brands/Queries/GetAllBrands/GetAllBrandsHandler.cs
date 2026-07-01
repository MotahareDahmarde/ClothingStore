using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetAllBrands;

public class GetAllBrandsHandler : IRequestHandler<GetAllBrandsQuery, Result<List<BrandDto>>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IMapper _mapper;

    public GetAllBrandsHandler(IBrandRepository brandRepository, IMapper mapper)
    {
        _brandRepository = brandRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<BrandDto>>> Handle(
        GetAllBrandsQuery request,
        CancellationToken cancellationToken)
    {
        var brands = await _brandRepository.GetAllAsync();
        var brandDtos = _mapper.Map<List<BrandDto>>(brands);
        return Result<List<BrandDto>>.Success(brandDtos);
    }
}
