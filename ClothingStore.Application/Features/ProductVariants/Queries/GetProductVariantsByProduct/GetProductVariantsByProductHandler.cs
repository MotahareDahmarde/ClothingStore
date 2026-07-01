using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using MediatR;

namespace ClothingStore.Application.Features.ProductVariants.Queries.GetProductVariantsByProduct;

public class GetProductVariantsByProductHandler
    : IRequestHandler<GetProductVariantsByProductQuery, Result<List<ProductVariantDto>>>
{
    private readonly IProductVariantRepository _variantRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IMapper _mapper;

    public GetProductVariantsByProductHandler(
        IProductVariantRepository variantRepository,
        IRepository<Product> productRepository,
        IMapper mapper)
    {
        _variantRepository = variantRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<ProductVariantDto>>> Handle(
        GetProductVariantsByProductQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product is null)
            throw new NotFoundException(nameof(Domain.Entities.Product), request.ProductId);

        var variants = await _variantRepository.GetByProductIdAsync(request.ProductId);
        var variantDtos = _mapper.Map<List<ProductVariantDto>>(variants);
        return Result<List<ProductVariantDto>>.Success(variantDtos);
    }
}
