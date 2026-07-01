using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Queries.GetBrandById;

public class GetBrandByIdHandler : IRequestHandler<GetBrandByIdQuery, Result<BrandDto>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IMapper _mapper;

    public GetBrandByIdHandler(IBrandRepository brandRepository, IMapper mapper)
    {
        _brandRepository = brandRepository;
        _mapper = mapper;
    }

    public async Task<Result<BrandDto>> Handle(
        GetBrandByIdQuery request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.GetByIdAsync(request.Id);
        if (brand is null)
            throw new NotFoundException(nameof(Brand), request.Id);

        var brandDto = _mapper.Map<BrandDto>(brand);
        return Result<BrandDto>.Success(brandDto);
    }
}
