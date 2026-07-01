namespace ClothingStore.Application.Features.Products.DTOs;

public class CreateProductRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int BrandId { get; init; }
    public int CategoryId { get; init; }
    public List<string> ImageUrls { get; init; } = [];
    public List<CreateVariantRequest> Variants { get; init; } = [];
}

public class CreateVariantRequest
{
    public string Size { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
}
