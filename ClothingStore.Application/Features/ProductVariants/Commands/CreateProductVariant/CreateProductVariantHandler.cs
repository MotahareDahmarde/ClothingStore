using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.CreateProductVariant;

public class CreateProductVariantHandler : IRequestHandler<CreateProductVariantCommand, Result<ProductVariantDto>>
{
    private readonly IProductVariantRepository _variantRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProductVariantHandler(
        IProductVariantRepository variantRepository,
        IRepository<Product> productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _variantRepository = variantRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductVariantDto>> Handle(
        CreateProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Request.ProductId);
        if (product is null)
            throw new NotFoundException(nameof(Product), request.Request.ProductId);

        var variant = new ProductVariant
        {
            Size = request.Request.Size,
            Color = request.Request.Color,
            Sku = request.Request.Sku,
            Price = request.Request.Price,
            StockQuantity = request.Request.StockQuantity,
            IsActive = true,
            ProductId = request.Request.ProductId,
            CreatedAt = DateTime.UtcNow
        };

        await _variantRepository.AddAsync(variant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var variantDto = _mapper.Map<ProductVariantDto>(variant);
        return Result<ProductVariantDto>.Success(variantDto, "Product variant created successfully.");
    }
}
