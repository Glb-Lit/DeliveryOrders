using Delivery.Web.DTOs;
using FluentValidation;

namespace Delivery.Web.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.SenderCity)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.SenderAddress)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.ReceiverCity)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ReceiverAddress)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Weight)
            .GreaterThan(0);

        RuleFor(x => x.PickupDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today));
    }
}