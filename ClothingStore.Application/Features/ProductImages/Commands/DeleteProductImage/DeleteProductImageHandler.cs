using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductImages.Commands.DeleteProductImage;

public class DeleteProductImageHandler : IRequestHandler<DeleteProductImageCommand, Result>
{
    private readonly IRepository<ProductImage> _imageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductImageHandler(
        IRepository<ProductImage> imageRepository,
        IUnitOfWork unitOfWork)
    {
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var image = await _imageRepository.GetByIdAsync(request.Id);
        if (image is null)
            throw new NotFoundException(nameof(ProductImage), request.Id);

        _imageRepository.Delete(image);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Product image deleted successfully.");
    }
}
