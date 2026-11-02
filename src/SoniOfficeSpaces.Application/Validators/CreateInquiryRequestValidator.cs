using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

using SoniOfficeSpaces.Application.Models;

namespace SoniOfficeSpaces.Application.Validators;

public class CreateInquiryRequestValidator
    : AbstractValidator<CreateInquiryRequest>
{
    public CreateInquiryRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .Matches(@"^\+[1-9][0-9]{9,14}$")
            .WithMessage("Phone must be in E.164 format, for example +917696410928.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .MaximumLength(150);

        RuleFor(x => x.Message)
            .MaximumLength(5000);

        RuleFor(x => x.TeamSize)
            .GreaterThan((short)0)
            .When(x => x.TeamSize.HasValue);

        RuleFor(x => x.BudgetMax)
            .GreaterThanOrEqualTo(0)
            .When(x => x.BudgetMax.HasValue);
    }
}