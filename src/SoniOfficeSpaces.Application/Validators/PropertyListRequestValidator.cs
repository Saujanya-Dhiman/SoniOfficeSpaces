using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

using SoniOfficeSpaces.Application.Models;

namespace SoniOfficeSpaces.Application.Validators;

public class PropertyListRequestValidator
    : AbstractValidator<PropertyListRequest>
{
    public PropertyListRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }
}
