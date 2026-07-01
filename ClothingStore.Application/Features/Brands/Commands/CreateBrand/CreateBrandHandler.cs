using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.CreateBrand;

public class CreateBrandHandler : IRequestHandler<CreateBrandCommand, Result<BrandDto>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateBrandHandler(
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<BrandDto>> Handle(
        CreateBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = new Brand
        {
            Name = request.Request.Name,
            CreatedAt = DateTime.UtcNow
        };

        await _brandRepository.AddAsync(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var brandDto = _mapper.Map<BrandDto>(brand);
        return Result<BrandDto>.Success(brandDto, "Brand created successfully.");
    }
}
