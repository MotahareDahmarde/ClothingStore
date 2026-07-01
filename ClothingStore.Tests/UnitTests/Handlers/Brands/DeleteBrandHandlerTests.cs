using FluentAssertions;
using ClothingStore.Application.Features.Brands.Commands.DeleteBrand;
using ClothingStore.Domain.Exceptions;
using ClothingStore.Persistence.Context;
using ClothingStore.Persistence.Repositories;
using ClothingStore.Tests.Infrastructure;
using MediatR;

namespace ClothingStore.Tests.UnitTests.Handlers.Brands;

public class DeleteBrandHandlerTests : IDisposable
{
    private readonly AppDbContext _context;

    public DeleteBrandHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        TestDbContextFactory.SeedTestData(_context).Wait();
    }

    [Fact]
    public async Task Handle_NonExistentBrand_ThrowsNotFoundException()
    {
        var handler = new DeleteBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context));

        var command = new DeleteBrandCommand(999);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_BrandWithProducts_ThrowsExceptionDueToRestrict()
    {
        var handler = new DeleteBrandHandler(
            new BrandRepository(_context),
            new UnitOfWork(_context));

        var command = new DeleteBrandCommand(1);

        await Assert.ThrowsAnyAsync<Exception>(() => handler.Handle(command, CancellationToken.None));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
