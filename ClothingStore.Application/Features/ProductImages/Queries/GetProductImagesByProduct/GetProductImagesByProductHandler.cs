using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Queries.GetProductImagesByProduct;

public class GetProductImagesByProductHandler
    : IRequestHandler<GetProductImagesByProductQuery, Result<List<ProductImageDto>>>
{
    private readonly IRepository<ProductImage> _imageRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IMapper _mapper;

    public GetProductImagesByProductHandler(
        IRepository<ProductImage> imageRepository,
        IRepository<Product> productRepository,
        IMapper mapper)
    {
        _imageRepository = imageRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<ProductImageDto>>> Handle(
        GetProductImagesByProductQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product is null)
            throw new NotFoundException(nameof(Product), request.ProductId);

        var images = await _imageRepository.GetAllAsync();
        var productImages = images.Where(i => i.ProductId == request.ProductId).ToList();
        var imageDtos = _mapper.Map<List<ProductImageDto>>(productImages);

        return Result<List<ProductImageDto>>.Success(imageDtos);
    }
}
