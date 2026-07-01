using FluentAssertions;
using ClothingStore.Application.Common.Mappings;
using ClothingStore.Application.Features.Brands.Commands.UpdateBrand;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Domain.Exceptions;
using ClothingStore.Persistence.Context;
using ClothingStore.Persistence.Repositories;
using ClothingStore.Tests.Infrastructure;
using MediatR;

namespace ClothingStore.Tests.UnitTests.Handlers.Brands;

public class UpdateBrandHandlerTests : IDisposable
{
    private readonly AppDbContext _context;

    public UpdateBrandHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(_context).Wait();
    }

    [Fact]
    public async Task Handle_ExistingBrand_UpdatesName()
    {
        var handler = new UpdateBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<BrandProfile>()).CreateMapper());

        var command = new UpdateBrandCommand(1, new UpdateBrandRequest { Name = "Nike Updated" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Nike Updated");
    }

    [Fact]
    public async Task Handle_NonExistentBrand_ThrowsNotFoundException()
    {
        var handler = new UpdateBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<BrandProfile>()).CreateMapper());

        var command = new UpdateBrandCommand(999, new UpdateBrandRequest { Name = "Ghost" });

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
