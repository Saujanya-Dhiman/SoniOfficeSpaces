using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IInquiryRepository
{
    Task<IReadOnlyList<Inquiry>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Inquiry?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Inquiry inquiry,
        CancellationToken cancellationToken = default);
}