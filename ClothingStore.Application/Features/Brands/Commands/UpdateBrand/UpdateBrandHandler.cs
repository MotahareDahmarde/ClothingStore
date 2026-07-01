using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.UpdateBrand;

public class UpdateBrandHandler : IRequestHandler<UpdateBrandCommand, Result<BrandDto>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateBrandHandler(
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<BrandDto>> Handle(
        UpdateBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.GetByIdAsync(request.Id);
        if (brand is null)
            throw new NotFoundException(nameof(Brand), request.Id);

        brand.Name = request.Request.Name;
        brand.UpdatedAt = DateTime.UtcNow;

        _brandRepository.Update(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var brandDto = _mapper.Map<BrandDto>(brand);
        return Result<BrandDto>.Success(brandDto, "Brand updated successfully.");
    }
}
