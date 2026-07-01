using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using ClothingStore.Application.Features.ProductImages.DTOs;
using Xunit;

namespace ClothingStore.Tests.IntegrationTests;

public class ProductsApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ProductsApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateProduct_WithoutAuth_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var request = new CreateProductRequest
        {
            Name = "Test Product",
            Description = "Test",
            Price = 100,
            BrandId = 1,
            CategoryId = 1
        };

        var response = await client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateProduct_WithAuth_ReturnsCreated()
    {
        var client = _factory.CreateAuthenticatedClient();
        var request = new CreateProductRequest
        {
            Name = "Authenticated Product",
            Description = "Created by authenticated user",
            Price = 79.99m,
            BrandId = 1,
            CategoryId = 1,
            ImageUrls = new List<string> { "https://example.com/auth-product.jpg" },
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "M", Color = "Blue", Sku = "AUTH-BLU-M", Price = 79.99m, StockQuantity = 25 }
            }
        };

        var response = await client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Authenticated Product");
    }

    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetProductById_AfterCreate_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Fetch Test Product",
            Description = "For get by id test",
            Price = 59.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "L", Color = "Red", Sku = "FETCH-RED-L", Price = 59.99m, StockQuantity = 15 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        locationHeader.Should().NotBeNull();

        var getResponse = await client.GetAsync(locationHeader);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetProductById_NonExistent_ReturnsNotFound()
    {
        var client = _factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/products/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateProduct_AfterCreate_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Update Test Product",
            Description = "Will be updated",
            Price = 49.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "S", Color = "Green", Sku = "UPD-GRN-S", Price = 49.99m, StockQuantity = 10 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var updateRequest = new UpdateProductRequest
        {
            Name = "Updated Product",
            Description = "Updated description",
            Price = 59.99m,
            BrandId = 1,
            CategoryId = 1,
            IsActive = true
        };

        var updateResponse = await client.PutAsJsonAsync($"/api/products/{productId}", updateRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteProduct_AfterCreate_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Delete Test Product",
            Description = "Will be deleted",
            Price = 39.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "XL", Color = "Yellow", Sku = "DEL-YLW-XL", Price = 39.99m, StockQuantity = 5 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var deleteResponse = await client.DeleteAsync($"/api/products/{productId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetVariants_AfterCreate_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Variant Test Product",
            Description = "For variants test",
            Price = 89.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "M", Color = "Black", Sku = "VAR-BLK-M", Price = 89.99m, StockQuantity = 20 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var getVariantsResponse = await client.GetAsync($"/api/products/{productId}/variants");
        getVariantsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateVariant_AfterCreateProduct_ReturnsCreated()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Create Variant Test",
            Description = "For create variant test",
            Price = 69.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "M", Color = "Blue", Sku = "CV-BLU-M", Price = 69.99m, StockQuantity = 10 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var variantRequest = new CreateProductVariantRequest
        {
            ProductId = int.Parse(productId!),
            Size = "L",
            Color = "Black",
            Sku = "CV-BLK-L",
            Price = 79.99m,
            StockQuantity = 15
        };

        var variantResponse = await client.PostAsJsonAsync("/api/products/variants", variantRequest);
        variantResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetImages_AfterCreate_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Image Test Product",
            Description = "For images test",
            Price = 99.99m,
            BrandId = 1,
            CategoryId = 1,
            ImageUrls = new List<string> { "https://example.com/image1.jpg" },
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "M", Color = "White", Sku = "IMG-WHT-M", Price = 99.99m, StockQuantity = 10 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var getImagesResponse = await client.GetAsync($"/api/products/{productId}/images");
        getImagesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateImage_AfterCreateProduct_ReturnsCreated()
    {
        var client = _factory.CreateAuthenticatedClient();

        var createRequest = new CreateProductRequest
        {
            Name = "Create Image Test",
            Description = "For create image test",
            Price = 109.99m,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "M", Color = "Red", Sku = "CI-RED-M", Price = 109.99m, StockQuantity = 10 }
            }
        };
        var createResponse = await client.PostAsJsonAsync("/api/products", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var locationHeader = createResponse.Headers.Location?.ToString();
        var productId = locationHeader?.Split('/').Last();

        var imageRequest = new CreateProductImageRequest
        {
            ProductId = int.Parse(productId!),
            ImageUrl = "https://example.com/new-image.jpg"
        };

        var imageResponse = await client.PostAsJsonAsync("/api/products/images", imageRequest);
        imageResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
