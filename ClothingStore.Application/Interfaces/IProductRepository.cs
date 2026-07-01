using ClothingStore.Application.Common.Models;
using ClothingStore.Domain.Entities;

namespace ClothingStore.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByIdWithDetailsAsync(int id);
    Task<PagedResult<Product>> GetPagedAsync(
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        bool? isActive,
        string? searchTerm,
        string? sortBy,
        bool isDescending,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<List<Product>> GetByBrandIdAsync(int brandId, CancellationToken cancellationToken = default);
    Task<PagedResult<Product>> GetPagedByBrandIdAsync(
        int brandId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
