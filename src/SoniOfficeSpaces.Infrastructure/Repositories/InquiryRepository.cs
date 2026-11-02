
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class InquiryRepository : IInquiryRepository
{
    private readonly SoniDbContext _context;

    public InquiryRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Inquiry>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries
            .AsNoTracking()
            .OrderByDescending(i => i.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Inquiry?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries
            .AsNoTracking()
            .Include(i => i.Property)
            .FirstOrDefaultAsync(
                i => i.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        Inquiry inquiry,
        CancellationToken cancellationToken = default)
    {
        await _context.Inquiries.AddAsync(
            inquiry,
            cancellationToken);
    }
}
