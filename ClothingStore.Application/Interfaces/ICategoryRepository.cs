using ClothingStore.Application.Common.Models;
using ClothingStore.Domain.Entities;

namespace ClothingStore.Application.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<PagedResult<Category>> GetPagedAsync(
        string? searchTerm,
        string? sortBy,
        bool isDescending,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
