using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductImages.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.UpdateProductImage;

public class UpdateProductImageHandler : IRequestHandler<UpdateProductImageCommand, Result<ProductImageDto>>
{
    private readonly IRepository<ProductImage> _imageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductImageHandler(
        IRepository<ProductImage> imageRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProductImageDto>> Handle(
        UpdateProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var image = await _imageRepository.GetByIdAsync(request.Id);
        if (image is null)
            throw new NotFoundException(nameof(ProductImage), request.Id);

        image.ImageUrl = request.Request.ImageUrl;
        image.UpdatedAt = DateTime.UtcNow;

        _imageRepository.Update(image);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var imageDto = _mapper.Map<ProductImageDto>(image);
        return Result<ProductImageDto>.Success(imageDto, "Product image updated successfully.");
    }
}
