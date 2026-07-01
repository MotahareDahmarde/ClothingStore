using ClothingStore.Domain.Entities;
using ClothingStore.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Tests.Infrastructure;

public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }

    public static async Task SeedTestData(AppDbContext context)
    {
        var brand = new Brand { Id = 1, Name = "Nike", CreatedAt = DateTime.UtcNow };
        var category = new Category { Id = 1, Name = "Shoes", CreatedAt = DateTime.UtcNow };

        context.Brands.Add(brand);
        context.Categories.Add(category);

        var product = new Product
        {
            Id = 1,
            Name = "Air Max 90",
            Description = "Classic Nike shoes",
            Price = 129.99m,
            IsActive = true,
            BrandId = 1,
            CategoryId = 1,
            CreatedAt = DateTime.UtcNow
        };
        context.Products.Add(product);

        var image = new ProductImage
        {
            Id = 1,
            ImageUrl = "https://example.com/image.jpg",
            ProductId = 1,
            CreatedAt = DateTime.UtcNow
        };
        context.ProductImages.Add(image);

        var variant = new ProductVariant
        {
            Id = 1,
            Size = "10",
            Color = "White",
            Sku = "AM90-WHT-10",
            Price = 129.99m,
            StockQuantity = 50,
            IsActive = true,
            ProductId = 1,
            CreatedAt = DateTime.UtcNow
        };
        context.ProductVariants.Add(variant);

        await context.SaveChangesAsync();
    }
}
