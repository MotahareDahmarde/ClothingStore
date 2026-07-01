using FluentAssertions;
using ClothingStore.Application.Features.Brands.Commands.CreateBrand;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Features.Brands.Commands.UpdateBrand;

namespace ClothingStore.Tests.UnitTests.Validators;

public class BrandValidatorTests
{
    [Fact]
    public void CreateBrandValidator_EmptyName_ShouldFail()
    {
        var validator = new CreateBrandValidator();
        var command = new CreateBrandCommand(new CreateBrandRequest { Name = "" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Request.Name");
    }

    [Fact]
    public void CreateBrandValidator_NameTooLong_ShouldFail()
    {
        var validator = new CreateBrandValidator();
        var command = new CreateBrandCommand(new CreateBrandRequest { Name = new string('A', 101) });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateBrandValidator_ValidName_ShouldPass()
    {
        var validator = new CreateBrandValidator();
        var command = new CreateBrandCommand(new CreateBrandRequest { Name = "Nike" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void UpdateBrandValidator_EmptyName_ShouldFail()
    {
        var validator = new UpdateBrandValidator();
        var command = new UpdateBrandCommand(1, new UpdateBrandRequest { Name = "" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
