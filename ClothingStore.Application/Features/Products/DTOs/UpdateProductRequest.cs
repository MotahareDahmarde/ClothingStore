namespace ClothingStore.Application.Features.Products.DTOs;

public class UpdateProductRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int BrandId { get; init; }
    public bool IsActive { get; init; }
    public int CategoryId { get; init; }
}
