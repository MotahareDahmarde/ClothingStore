namespace ClothingStore.Application.Features.ProductVariants.DTOs;

public record ProductVariantDto
{
    public int Id { get; init; }
    public string Size { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public bool IsActive { get; init; }
    public int ProductId { get; init; }
}

public class CreateProductVariantRequest
{
    public string Size { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public int ProductId { get; init; }
}

public class UpdateProductVariantRequest
{
    public string Size { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public bool IsActive { get; init; }
}
