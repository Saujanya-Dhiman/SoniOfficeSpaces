using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly SoniDbContext _context;

    public PropertyRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Property>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Include(p => p.PropertyAmenities)
                .ThenInclude(pa => pa.Amenity)
            .Include(p => p.Media)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Property?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Include(p => p.PropertyAmenities)
                .ThenInclude(pa => pa.Amenity)
            .Include(p => p.Media)
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }

    public async Task<Property?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Include(p => p.PropertyAmenities)
                .ThenInclude(pa => pa.Amenity)
            .Include(p => p.Media)
            .FirstOrDefaultAsync(
                p => p.Slug == slug,
                cancellationToken);
    }

    public async Task AddAsync(
        Property property,
        CancellationToken cancellationToken = default)
    {
        await _context.Properties.AddAsync(property, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }



    public async Task UpdateAsync(
        Property property,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(property);

        await _context.SaveChangesAsync(cancellationToken);
    }



    public async Task<bool> SoftDeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var property = await _context.Properties
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (property is null)
        {
            return false;
        }

        property.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<Property?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .Include(p => p.PropertyAmenities)
                .ThenInclude(pa => pa.Amenity)
            .Include(p => p.Media)
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }


    public async Task AddMediaAsync(
        PropertyMedia media,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(media);

        await _context.PropertyMedia.AddAsync(
            media,
            cancellationToken);
    }


}
