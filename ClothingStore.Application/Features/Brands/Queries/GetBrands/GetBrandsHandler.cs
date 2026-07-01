using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetBrands;

public class GetBrandsHandler : IRequestHandler<GetBrandsQuery, Result<PagedResult<BrandDto>>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IMapper _mapper;

    public GetBrandsHandler(IBrandRepository brandRepository, IMapper mapper)
    {
        _brandRepository = brandRepository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<BrandDto>>> Handle(
        GetBrandsQuery request,
        CancellationToken cancellationToken)
    {
        var pagedBrands = await _brandRepository.GetPagedAsync(
            request.SearchTerm,
            request.SortBy,
            request.IsDescending,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var brandDtos = _mapper.Map<List<BrandDto>>(pagedBrands.Items);

        var result = new PagedResult<BrandDto>(
            brandDtos,
            pagedBrands.TotalCount,
            pagedBrands.PageNumber,
            pagedBrands.PageSize);

        return Result<PagedResult<BrandDto>>.Success(result);
    }
}
