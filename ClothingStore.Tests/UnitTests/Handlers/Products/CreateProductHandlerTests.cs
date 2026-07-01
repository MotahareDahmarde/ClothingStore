using FluentAssertions;
using ClothingStore.Application.Common.Mappings;
using ClothingStore.Application.Features.Products.Commands.CreateProduct;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Domain.Entities;
using ClothingStore.Domain.Exceptions;
using ClothingStore.Persistence.Context;
using ClothingStore.Persistence.Repositories;
using ClothingStore.Tests.Infrastructure;
using MediatR;

namespace ClothingStore.Tests.UnitTests.Handlers.Products;

public class CreateProductHandlerTests : IDisposable
{
    private readonly AppDbContext _context;

    public CreateProductHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(_context).Wait();
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesProduct()
    {
        var handler = new CreateProductHandler(
            new ProductRepository(_context),
            new Repository<Category>(_context),
            new Repository<Brand>(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
            }).CreateMapper());

        var request = new CreateProductRequest
        {
            Name = "New Shoes",
            Description = "Brand new shoes",
            Price = 99.99m,
            BrandId = 1,
            CategoryId = 1,
            ImageUrls = new List<string> { "https://example.com/new.jpg" },
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "9", Color = "Black", Sku = "NS-BLK-9", Price = 99.99m, StockQuantity = 10 }
            }
        };

        var command = new CreateProductCommand(request);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("New Shoes");
    }

    [Fact]
    public async Task Handle_NonExistentCategory_ThrowsNotFoundException()
    {
        var handler = new CreateProductHandler(
            new ProductRepository(_context),
            new Repository<Category>(_context),
            new Repository<Brand>(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
            }).CreateMapper());

        var request = new CreateProductRequest
        {
            Name = "Bad Product",
            Description = "No category",
            Price = 50m,
            BrandId = 1,
            CategoryId = 999,
            ImageUrls = new List<string>(),
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "10", Color = "Red", Sku = "BP-RED-10", Price = 50m, StockQuantity = 5 }
            }
        };

        var command = new CreateProductCommand(request);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NonExistentBrand_ThrowsNotFoundException()
    {
        var handler = new CreateProductHandler(
            new ProductRepository(_context),
            new Repository<Category>(_context),
            new Repository<Brand>(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
            }).CreateMapper());

        var request = new CreateProductRequest
        {
            Name = "Bad Product",
            Description = "No brand",
            Price = 50m,
            BrandId = 999,
            CategoryId = 1,
            ImageUrls = new List<string>(),
            Variants = new List<CreateVariantRequest>
            {
                new() { Size = "10", Color = "Red", Sku = "BP-RED-10", Price = 50m, StockQuantity = 5 }
            }
        };

        var command = new CreateProductCommand(request);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
