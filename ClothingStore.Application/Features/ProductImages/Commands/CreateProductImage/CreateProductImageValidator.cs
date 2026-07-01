using FluentValidation;

namespace ClothingStore.Application.Features.ProductImages.Commands.CreateProductImage;

public class CreateProductImageValidator : AbstractValidator<CreateProductImageCommand>
{
    public CreateProductImageValidator()
    {
        RuleFor(x => x.Request.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.")
            .MaximumLength(500).WithMessage("Image URL must not exceed 500 characters.");

        RuleFor(x => x.Request.ProductId)
            .GreaterThan(0).WithMessage("A valid product is required.");
    }
}
