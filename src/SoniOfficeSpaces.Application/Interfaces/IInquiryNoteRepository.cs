using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IInquiryNoteRepository
{
    Task<IReadOnlyList<InquiryNote>> GetByInquiryIdAsync(
        Guid inquiryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InquiryNote inquiryNote,
        CancellationToken cancellationToken = default);
}
