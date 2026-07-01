using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.CreateProductImage;

public class CreateProductImageHandler : IRequestHandler<CreateProductImageCommand, Result<ProductImageDto>>
{
    private readonly IRepository<ProductImage> _imageRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProductImageHandler(
        IRepository<ProductImage> imageRepository,
        IRepository<Product> productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _imageRepository = imageRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductImageDto>> Handle(
        CreateProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Request.ProductId);
        if (product is null)
            throw new NotFoundException(nameof(Product), request.Request.ProductId);

        var image = new ProductImage
        {
            ImageUrl = request.Request.ImageUrl,
            ProductId = request.Request.ProductId,
            CreatedAt = DateTime.UtcNow
        };

        await _imageRepository.AddAsync(image);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var imageDto = _mapper.Map<ProductImageDto>(image);
        return Result<ProductImageDto>.Success(imageDto, "Product image created successfully.");
    }
}
