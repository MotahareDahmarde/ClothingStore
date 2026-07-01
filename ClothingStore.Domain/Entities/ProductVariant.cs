using ClothingStore.Domain.Common;

namespace ClothingStore.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
