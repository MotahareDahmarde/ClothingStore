using FluentValidation;

namespace ClothingStore.Application.Features.Products.Commands.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");

        RuleFor(x => x.Request.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");

        RuleFor(x => x.Request.CategoryId)
            .GreaterThan(0).WithMessage("A valid category is required.");

        RuleFor(x => x.Request.BrandId)
            .GreaterThan(0).WithMessage("A valid brand is required.");

        RuleFor(x => x.Request.Variants)
            .NotEmpty().WithMessage("At least one variant is required.");

        RuleForEach(x => x.Request.Variants).ChildRules(variant =>
        {
            variant.RuleFor(v => v.Sku)
                .NotEmpty().WithMessage("SKU is required.")
                .MaximumLength(100).WithMessage("SKU must not exceed 100 characters.");

            variant.RuleFor(v => v.Price)
                .GreaterThan(0).WithMessage("Variant price must be greater than 0.");

            variant.RuleFor(v => v.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");
        });
    }
}
