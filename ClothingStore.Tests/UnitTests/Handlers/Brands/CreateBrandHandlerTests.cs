using FluentAssertions;
using ClothingStore.Application.Common.Mappings;
using ClothingStore.Application.Features.Brands.Commands.CreateBrand;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Persistence.Context;
using ClothingStore.Persistence.Repositories;
using ClothingStore.Tests.Infrastructure;
using MediatR;

namespace ClothingStore.Tests.UnitTests.Handlers.Brands;

public class CreateBrandHandlerTests : IDisposable
{
    private readonly AppDbContext _context;

    public CreateBrandHandlerTests()
    {
        _context = TestDbContextFactory.Create();
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesBrandAndReturnsDto()
    {
        var handler = new CreateBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<BrandProfile>()).CreateMapper());

        var command = new CreateBrandCommand(new CreateBrandRequest { Name = "Adidas" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("Adidas");
    }

    [Fact]
    public async Task Handle_ValidRequest_BrandExistsInDatabase()
    {
        var handler = new CreateBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<BrandProfile>()).CreateMapper());

        var command = new CreateBrandCommand(new CreateBrandRequest { Name = "Puma" });

        await handler.Handle(command, CancellationToken.None);

        _context.Brands.Should().Contain(b => b.Name == "Puma");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
