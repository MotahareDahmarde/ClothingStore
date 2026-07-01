namespace ClothingStore.Application.Features.Products.DTOs;

public record ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsActive { get; init; }
    public string Brand { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public List<ProductImageDto> Images { get; init; } = [];
    public List<ProductVariantDto> Variants { get; init; } = [];
}

public record ProductImageDto
{
    public int Id { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
}

public record ProductVariantDto
{
    public int Id { get; init; }
    public string Size { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public bool IsActive { get; init; }
}
