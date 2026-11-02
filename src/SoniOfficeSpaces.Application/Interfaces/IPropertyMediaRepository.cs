using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IPropertyMediaRepository
{
    Task<IReadOnlyList<PropertyMedia>> GetByPropertyIdAsync(
        Guid propertyId,
        CancellationToken cancellationToken = default);
}
