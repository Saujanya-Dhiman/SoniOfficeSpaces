
using FluentValidation;

using SoniOfficeSpaces.Application.Models;
using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Application.Validators;

public class CreatePropertyRequestValidator
    : AbstractValidator<CreatePropertyRequest>
{
    public CreatePropertyRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(5000);

        RuleFor(x => x.Sector)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.AddressLine)
            .MaximumLength(250);

        RuleFor(x => x.GoogleMapsUrl)
    .Must(url =>
        string.IsNullOrWhiteSpace(url) ||
        (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
         uri.Scheme == Uri.UriSchemeHttps))
    .WithMessage("Please enter a valid HTTPS Google Maps URL.");

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m)
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m)
            .When(x => x.Longitude.HasValue);

        RuleFor(x => x.FurnishingType)
            .IsInEnum();

        RuleFor(x => x.AreaSqFt)
            .GreaterThan(0)
            .When(x => x.AreaSqFt.HasValue);

        RuleFor(x => x.SeatingCapacity)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.PricePerMonth)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.MaintenanceCharges)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.SecurityDeposit)
            .GreaterThanOrEqualTo(0)
            .When(x => x.SecurityDeposit.HasValue);

        RuleFor(x => x.MinLeaseMonths)
            .GreaterThan((short)0);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}
