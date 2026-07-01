using FluentAssertions;
using ClothingStore.Application.Features.Products.Commands.CreateProduct;
using ClothingStore.Application.Features.Products.DTOs;

namespace ClothingStore.Tests.UnitTests.Validators;

public class ProductValidatorTests
{
    [Fact]
    public void CreateProductValidator_EmptyName_ShouldFail()
    {
        var validator = new CreateProductValidator();
        var command = new CreateProductCommand(new CreateProductRequest
        {
            Name = "",
            Price = 100,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "10", Color = "Red", Sku = "SKU1", Price = 100, StockQuantity = 1 }
            }
        });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateProductValidator_ZeroPrice_ShouldFail()
    {
        var validator = new CreateProductValidator();
        var command = new CreateProductCommand(new CreateProductRequest
        {
            Name = "Test Product",
            Price = 0,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "10", Color = "Red", Sku = "SKU1", Price = 100, StockQuantity = 1 }
            }
        });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Request.Price");
    }

    [Fact]
    public void CreateProductValidator_NoVariants_ShouldFail()
    {
        var validator = new CreateProductValidator();
        var command = new CreateProductCommand(new CreateProductRequest
        {
            Name = "Test Product",
            Price = 100,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>()
        });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateProductValidator_ValidRequest_ShouldPass()
    {
        var validator = new CreateProductValidator();
        var command = new CreateProductCommand(new CreateProductRequest
        {
            Name = "Test Product",
            Price = 100,
            BrandId = 1,
            CategoryId = 1,
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "10", Color = "Red", Sku = "SKU1", Price = 100, StockQuantity = 10 }
            }
        });

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
