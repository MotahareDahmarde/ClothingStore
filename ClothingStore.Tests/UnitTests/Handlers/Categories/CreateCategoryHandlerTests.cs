using FluentAssertions;
using ClothingStore.Application.Common.Mappings;
using ClothingStore.Application.Features.Categories.Commands.CreateCategory;
using ClothingStore.Application.Features.Categories.DTOs;
using ClothingStore.Domain.Entities;
using ClothingStore.Persistence.Context;
using ClothingStore.Persistence.Repositories;
using ClothingStore.Tests.Infrastructure;
using MediatR;

namespace ClothingStore.Tests.UnitTests.Handlers.Categories;

public class CreateCategoryHandlerTests : IDisposable
{
    private readonly AppDbContext _context;

    public CreateCategoryHandlerTests()
    {
        _context = TestDbContextFactory.Create();
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesCategoryAndReturnsDto()
    {
        var handler = new CreateCategoryHandler(
            new Repository<Category>(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<CategoryProfile>()).CreateMapper());

        var command = new CreateCategoryCommand(new CreateCategoryRequest { Name = "T-Shirts" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("T-Shirts");
    }

    [Fact]
    public async Task Handle_ValidRequest_CategoryExistsInDatabase()
    {
        var handler = new CreateCategoryHandler(
            new Repository<Category>(_context),
            new UnitOfWork(_context),
            new AutoMapper.MapperConfiguration(cfg =>
                cfg.AddProfile<CategoryProfile>()).CreateMapper());

        var command = new CreateCategoryCommand(new CreateCategoryRequest { Name = "Jackets" });

        await handler.Handle(command, CancellationToken.None);

        _context.Categories.Should().Contain(c => c.Name == "Jackets");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
