using AutoMapper;
using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, Result<PagedResult<CategoryDto>>>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public GetCategoriesHandler(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<CategoryDto>>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var pagedCategories = await _categoryRepository.GetPagedAsync(
            request.SearchTerm,
            request.SortBy,
            request.IsDescending,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var categoryDtos = _mapper.Map<List<CategoryDto>>(pagedCategories.Items);

        var result = new PagedResult<CategoryDto>(
            categoryDtos,
            pagedCategories.TotalCount,
            pagedCategories.PageNumber,
            pagedCategories.PageSize);

        return Result<PagedResult<CategoryDto>>.Success(result);
    }
}
