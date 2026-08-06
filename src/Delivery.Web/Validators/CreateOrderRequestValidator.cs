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
            .WithMessage("Sender city is required.")
            .MaximumLength(100)
            .WithMessage("Sender city must not exceed 100 characters.")
            .Matches(@"^[А-Яа-яA-Za-z\s\-]+$")
            .WithMessage("Sender city can contain only letters, spaces, and hyphens.");


        RuleFor(x => x.ReceiverCity)
            .NotEmpty()
            .WithMessage("Receiver city is required.")
            .MaximumLength(100)
            .WithMessage("Receiver city must not exceed 100 characters.")
            .Matches(@"^[А-Яа-яA-Za-z\s\-]+$")
            .WithMessage("Receiver city can contain only letters, spaces, and hyphens.");


        RuleFor(x => x.SenderAddress)
            .NotEmpty()
            .WithMessage("Sender address is required.")
            .MinimumLength(5)
            .WithMessage("Sender address must be at least 5 characters long.")
            .MaximumLength(200)
            .WithMessage("Sender address must not exceed 200 characters.")
            .Matches(@"^[А-Яа-яA-Za-z0-9\s\.,\-\/]+$")
            .WithMessage("Sender address contains invalid characters.");


        RuleFor(x => x.ReceiverAddress)
            .NotEmpty()
            .WithMessage("Receiver address is required.")
            .MinimumLength(5)
            .WithMessage("Receiver address must be at least 5 characters long.")
            .MaximumLength(200)
            .WithMessage("Receiver address must not exceed 200 characters.")
            .Matches(@"^[А-Яа-яA-Za-z0-9\s\.,\-\/]+$")
            .WithMessage("Receiver address contains invalid characters.");


        RuleFor(x => x.Weight)
            .GreaterThan(0)
            .WithMessage("Weight must be greater than zero.")
            .LessThanOrEqualTo(10000)
            .WithMessage("Weight must not exceed 10000.");


        RuleFor(x => x.PickupDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Pickup date cannot be in the past.");
    }
}