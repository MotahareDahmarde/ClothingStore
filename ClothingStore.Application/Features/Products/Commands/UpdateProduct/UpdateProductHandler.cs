using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Brand> _brandRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductHandler(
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
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product is null)
            throw new NotFoundException(nameof(Product), request.Id);

        var category = await _categoryRepository.GetByIdAsync(request.Request.CategoryId);
        if (category is null)
            throw new NotFoundException(nameof(Category), request.Request.CategoryId);

        var brand = await _brandRepository.GetByIdAsync(request.Request.BrandId);
        if (brand is null)
            throw new NotFoundException(nameof(Brand), request.Request.BrandId);

        product.Name = request.Request.Name;
        product.Description = request.Request.Description;
        product.Price = request.Request.Price;
        product.BrandId = request.Request.BrandId;
        product.IsActive = request.Request.IsActive;
        product.CategoryId = request.Request.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var productDto = _mapper.Map<ProductDto>(product);
        productDto = productDto with { Category = category.Name, Brand = brand.Name };

        return Result<ProductDto>.Success(productDto, "Product updated successfully.");
    }
}
