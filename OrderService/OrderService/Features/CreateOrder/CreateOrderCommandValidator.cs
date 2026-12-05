using FluentValidation;
using OrderService.Shared.Validation;

namespace OrderService.Features.CreateOrder
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {

        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required.")
                .NoHTMLTags().NoNullBytes();
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required.")
                .NoHTMLTags().NoNullBytes();
            RuleFor(x => x.ShippingAddress)
                .NotNull().WithMessage("Shipping address is required.")
                    .ChildRules(address =>
                    {
                        address.RuleFor(a => a.StreetNumber)
                           .NotEmpty().WithMessage("Street number is required.");
                        address.RuleFor(a => a.Street)
                            .NotEmpty().WithMessage("Street is required.");

                        address.RuleFor(a => a.City)
                            .NotEmpty().WithMessage("City is required.");


                        address.RuleFor(a => a.ZipCode)
                            .NotEmpty().WithMessage("Zip code is required.");
                        address.RuleFor(a => a.Country)
                           .NotEmpty().WithMessage("Country is required.");
                    });

            RuleFor(x => x.BillingAddress)
                .NotNull().WithMessage("Billing address is required.")
                    .ChildRules(address =>
                    {
                        address.RuleFor(a => a.StreetNumber)
                            .NotEmpty().WithMessage("Street number is required.");
                        address.RuleFor(a => a.Street)
                            .NotEmpty().WithMessage("Street is required.");

                        address.RuleFor(a => a.City)
                            .NotEmpty().WithMessage("City is required.");


                        address.RuleFor(a => a.ZipCode)
                            .NotEmpty().WithMessage("Zip code is required.");
                        address.RuleFor(a => a.Country)
                           .NotEmpty().WithMessage("Country is required.");
                    });

        }
    }       
}
