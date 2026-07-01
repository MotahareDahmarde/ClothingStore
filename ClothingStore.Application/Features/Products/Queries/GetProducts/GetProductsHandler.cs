using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Products.Queries.GetProducts;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ProductDto>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var pagedProducts = await _productRepository.GetPagedAsync(
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            request.IsActive,
            request.SearchTerm,
            request.SortBy,
            request.IsDescending,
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
