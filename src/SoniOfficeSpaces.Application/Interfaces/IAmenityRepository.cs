using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IAmenityRepository
{
    Task<IReadOnlyList<Amenity>> GetAllAsync(
        CancellationToken cancellationToken = default);
}