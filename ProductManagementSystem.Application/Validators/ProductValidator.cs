using FluentValidation;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Validators
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name cannot exceed 100 characters.");

            RuleFor(x => x.QuantityPerUnit)
                .IsInEnum().WithMessage("Quantity per unit must be a valid enum value.");

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be non-negative.");

            RuleFor(x => x.SupplierId)
                .GreaterThan(0).WithMessage("Supplier ID must be greater than 0.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price must be greater than 0.");

            RuleFor(x => x.UnitsInStock)
                .GreaterThanOrEqualTo(0).WithMessage("Units in stock must be non-negative.");

            RuleFor(x => x.UnitsOnOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Units on order must be non-negative.");
        }
    }
} 