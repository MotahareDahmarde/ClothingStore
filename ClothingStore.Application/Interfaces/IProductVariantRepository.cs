using ClothingStore.Domain.Entities;

namespace ClothingStore.Application.Interfaces;

public interface IProductVariantRepository : IRepository<ProductVariant>
{
    Task<IEnumerable<ProductVariant>> GetByProductIdAsync(int productId);
}
