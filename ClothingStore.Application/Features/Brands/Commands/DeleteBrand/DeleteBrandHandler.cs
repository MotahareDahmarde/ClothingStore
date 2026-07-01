using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.Brands.Commands.DeleteBrand;

public class DeleteBrandHandler : IRequestHandler<DeleteBrandCommand, Result>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBrandHandler(
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.GetByIdAsync(request.Id);
        if (brand is null)
            throw new NotFoundException(nameof(Brand), request.Id);

        _brandRepository.Delete(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Brand deleted successfully.");
    }
}
