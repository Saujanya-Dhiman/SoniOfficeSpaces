
using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SoniDbContext _context;

    public UnitOfWork(SoniDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
