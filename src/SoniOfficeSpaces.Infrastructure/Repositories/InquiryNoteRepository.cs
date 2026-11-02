
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Infrastructure.Persistence;

namespace SoniOfficeSpaces.Infrastructure.Repositories;

public class InquiryNoteRepository : IInquiryNoteRepository
{
    private readonly SoniDbContext _context;

    public InquiryNoteRepository(SoniDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<InquiryNote>> GetByInquiryIdAsync(
        Guid inquiryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.InquiryNotes
            .AsNoTracking()
            .Where(note => note.InquiryId == inquiryId)
            .OrderByDescending(note => note.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InquiryNote inquiryNote,
        CancellationToken cancellationToken = default)
    {
        await _context.InquiryNotes.AddAsync(
            inquiryNote,
            cancellationToken);
    }
}
