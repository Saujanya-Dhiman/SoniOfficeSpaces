
using Microsoft.Extensions.DependencyInjection;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Infrastructure.Repositories;

namespace SoniOfficeSpaces.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IAmenityRepository, AmenityRepository>();
        services.AddScoped<IInquiryRepository, InquiryRepository>();
        services.AddScoped<IPropertyMediaRepository, PropertyMediaRepository>();
        services.AddScoped<IInquiryNoteRepository, InquiryNoteRepository>();
        services.AddScoped<IAdminUserRepository, AdminUserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
