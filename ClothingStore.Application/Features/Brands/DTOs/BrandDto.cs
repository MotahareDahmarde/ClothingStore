namespace ClothingStore.Application.Features.Brands.DTOs;

public record BrandDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
