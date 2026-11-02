
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class PropertyMediaRepository : IPropertyMediaRepository
{
    private readonly SoniDbContext _context;

    public PropertyMediaRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PropertyMedia>> GetByPropertyIdAsync(
        Guid propertyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PropertyMedia
            .AsNoTracking()
            .Where(media => media.PropertyId == propertyId)
            .OrderBy(media => media.SortOrder)
            .ThenBy(media => media.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
