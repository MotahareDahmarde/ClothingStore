using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Brand> _brandRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProductHandler(
        IProductRepository productRepository,
        IRepository<Category> categoryRepository,
        IRepository<Brand> brandRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductDto>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Request.CategoryId);
        if (category is null)
            throw new NotFoundException(nameof(Category), request.Request.CategoryId);

        var brand = await _brandRepository.GetByIdAsync(request.Request.BrandId);
        if (brand is null)
            throw new NotFoundException(nameof(Brand), request.Request.BrandId);

        var product = _mapper.Map<Product>(request.Request);
        product.CreatedAt = DateTime.UtcNow;

        foreach (var imageUrl in request.Request.ImageUrls)
        {
            product.Images.Add(new ProductImage
            {
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow
            });
        }

        foreach (var variantRequest in request.Request.Variants)
        {
            product.Variants.Add(new ProductVariant
            {
                Size = variantRequest.Size,
                Color = variantRequest.Color,
                Sku = variantRequest.Sku,
                Price = variantRequest.Price,
                StockQuantity = variantRequest.StockQuantity,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var productDto = _mapper.Map<ProductDto>(product);
        productDto = productDto with { Category = category.Name, Brand = brand.Name };

        return Result<ProductDto>.Success(productDto, "Product created successfully.");
    }
}
