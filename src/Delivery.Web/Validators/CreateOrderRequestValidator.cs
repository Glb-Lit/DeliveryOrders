using FluentValidation;
using Delivery.Web.DTOs;

namespace Delivery.Web.Validators;

public class CreateOrderRequestValidator
    : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.SenderCity)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(@"^[А-Яа-яA-Za-z\s\-]+$")
            .WithMessage("The city name can contain only letters, spaces, and hyphens");


        RuleFor(x => x.ReceiverCity)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(@"^[А-Яа-яA-Za-z\s\-]+$")
            .WithMessage("The city name can contain only letters, spaces, and hyphens");


        RuleFor(x => x.SenderAddress)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(200)
            .Matches(@"^[А-Яа-яA-Za-z0-9\s\.,\-\/]+$")
            .WithMessage("Invalid characters in the address");


        RuleFor(x => x.ReceiverAddress)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(200)
            .Matches(@"^[А-Яа-яA-Za-z0-9\s\.,\-\/]+$")
            .WithMessage("Invalid characters in the address");


        RuleFor(x => x.Weight)
            .GreaterThan(0)
            .LessThanOrEqualTo(10000);


        RuleFor(x => x.PickupDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Pickup date cannot be in the past");
    }
}