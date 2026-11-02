
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly SoniDbContext _context;

    public AdminUserRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<AdminUser?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.AdminUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Id == id,
                cancellationToken);
    }

    public async Task<AdminUser?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim().ToLower();

        return await _context.AdminUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Username.ToLower() == normalizedUsername,
                cancellationToken);
    }

    public async Task UpdateAsync(
        AdminUser user,
        CancellationToken cancellationToken = default)
    {
        _context.AdminUsers.Update(user);

        await _context.SaveChangesAsync(cancellationToken);
    }

}
