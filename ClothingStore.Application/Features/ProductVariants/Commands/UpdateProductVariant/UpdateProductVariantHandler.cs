using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.UpdateProductVariant;

public class UpdateProductVariantHandler : IRequestHandler<UpdateProductVariantCommand, Result<ProductVariantDto>>
{
    private readonly IProductVariantRepository _variantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductVariantHandler(
        IProductVariantRepository variantRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _variantRepository = variantRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductVariantDto>> Handle(
        UpdateProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await _variantRepository.GetByIdAsync(request.Id);
        if (variant is null)
            throw new NotFoundException(nameof(ProductVariant), request.Id);

        variant.Size = request.Request.Size;
        variant.Color = request.Request.Color;
        variant.Sku = request.Request.Sku;
        variant.Price = request.Request.Price;
        variant.StockQuantity = request.Request.StockQuantity;
        variant.IsActive = request.Request.IsActive;
        variant.UpdatedAt = DateTime.UtcNow;

        _variantRepository.Update(variant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var variantDto = _mapper.Map<ProductVariantDto>(variant);
        return Result<ProductVariantDto>.Success(variantDto, "Product variant updated successfully.");
    }
}
