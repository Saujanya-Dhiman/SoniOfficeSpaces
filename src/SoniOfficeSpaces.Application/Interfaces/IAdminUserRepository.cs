using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Application.Interfaces;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminUser?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);
    Task UpdateAsync(
    AdminUser user,
    CancellationToken cancellationToken = default);

}
