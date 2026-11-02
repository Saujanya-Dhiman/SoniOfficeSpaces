
using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IPropertyRepository
{
    Task<IReadOnlyList<Property>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Property?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Property?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Property property,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Property property,
        CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Property?> GetByIdForUpdateAsync(
    Guid id,
    CancellationToken cancellationToken = default);

    Task AddMediaAsync(
    PropertyMedia media,
    CancellationToken cancellationToken = default);
}
