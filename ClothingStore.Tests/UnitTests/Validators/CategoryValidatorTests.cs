using FluentAssertions;
using ClothingStore.Application.Features.Categories.Commands.CreateCategory;
using ClothingStore.Application.Features.Categories.Commands.UpdateCategory;
using ClothingStore.Application.Features.Categories.DTOs;

namespace ClothingStore.Tests.UnitTests.Validators;

public class CategoryValidatorTests
{
    [Fact]
    public void CreateCategoryValidator_EmptyName_ShouldFail()
    {
        var validator = new CreateCategoryValidator();
        var command = new CreateCategoryCommand(new CreateCategoryRequest { Name = "" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Request.Name");
    }

    [Fact]
    public void CreateCategoryValidator_NameTooLong_ShouldFail()
    {
        var validator = new CreateCategoryValidator();
        var command = new CreateCategoryCommand(new CreateCategoryRequest { Name = new string('A', 101) });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateCategoryValidator_ValidName_ShouldPass()
    {
        var validator = new CreateCategoryValidator();
        var command = new CreateCategoryCommand(new CreateCategoryRequest { Name = "Shoes" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void UpdateCategoryValidator_EmptyName_ShouldFail()
    {
        var validator = new UpdateCategoryValidator();
        var command = new UpdateCategoryCommand(1, new UpdateCategoryRequest { Name = "" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
