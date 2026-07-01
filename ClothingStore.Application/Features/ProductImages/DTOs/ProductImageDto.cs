namespace ClothingStore.Application.Features.ProductImages.DTOs;

public record ProductImageDto
{
    public int Id { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public int ProductId { get; init; }
}

public class CreateProductImageRequest
{
    public string ImageUrl { get; init; } = string.Empty;
    public int ProductId { get; init; }
}

public class UpdateProductImageRequest
{
    public string ImageUrl { get; init; } = string.Empty;
}
