using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProductsByCategory;

public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryQuery, Result<PagedResult<ProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsByCategoryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ProductDto>>> Handle(
        GetProductsByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var pagedProducts = await _productRepository.GetPagedAsync(
            request.CategoryId,
            null,
            null,
            null,
            null,
            null,
            false,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var productDtos = _mapper.Map<List<ProductDto>>(pagedProducts.Items);

        var result = new PagedResult<ProductDto>(
            productDtos,
            pagedProducts.TotalCount,
            pagedProducts.PageNumber,
            pagedProducts.PageSize);

        return Result<PagedResult<ProductDto>>.Success(result);
    }
}
