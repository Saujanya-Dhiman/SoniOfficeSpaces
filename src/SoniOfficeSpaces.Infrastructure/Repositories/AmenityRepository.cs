
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class AmenityRepository : IAmenityRepository
{
    private readonly SoniDbContext _context;

    public AmenityRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Amenity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Amenities
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }
}
