using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Commands.DeleteProductVariant;

public class DeleteProductVariantHandler : IRequestHandler<DeleteProductVariantCommand, Result>
{
    private readonly IProductVariantRepository _variantRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductVariantHandler(
        IProductVariantRepository variantRepository,
        IUnitOfWork unitOfWork)
    {
        _variantRepository = variantRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await _variantRepository.GetByIdAsync(request.Id);
        if (variant is null)
            throw new NotFoundException(nameof(ProductVariant), request.Id);

        _variantRepository.Delete(variant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Product variant deleted successfully.");
    }
}
