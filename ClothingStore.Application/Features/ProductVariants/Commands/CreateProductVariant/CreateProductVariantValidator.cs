using FluentValidation;

namespace ClothingStore.Application.Features.ProductVariants.Commands.CreateProductVariant;

public class CreateProductVariantValidator : AbstractValidator<CreateProductVariantCommand>
{
    public CreateProductVariantValidator()
    {
        RuleFor(x => x.Request.Size)
            .NotEmpty().WithMessage("Size is required.")
            .MaximumLength(20).WithMessage("Size must not exceed 20 characters.");

        RuleFor(x => x.Request.Color)
            .NotEmpty().WithMessage("Color is required.")
            .MaximumLength(50).WithMessage("Color must not exceed 50 characters.");

        RuleFor(x => x.Request.Sku)
            .NotEmpty().WithMessage("SKU is required.")
            .MaximumLength(100).WithMessage("SKU must not exceed 100 characters.");

        RuleFor(x => x.Request.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");

        RuleFor(x => x.Request.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");

        RuleFor(x => x.Request.ProductId)
            .GreaterThan(0).WithMessage("A valid product is required.");
    }
}
