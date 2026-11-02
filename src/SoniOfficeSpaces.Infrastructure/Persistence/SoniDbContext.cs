using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Infrastructure.Persistence;

public class SoniDbContext : DbContext
{
    public SoniDbContext(DbContextOptions<SoniDbContext> options)
        : base(options)
    {
    }

    public DbSet<Property> Properties => Set<Property>();

    public DbSet<Amenity> Amenities => Set<Amenity>();

    public DbSet<PropertyAmenity> PropertyAmenities =>
        Set<PropertyAmenity>();

    public DbSet<PropertyMedia> PropertyMedia => Set<PropertyMedia>();

    public DbSet<Inquiry> Inquiries => Set<Inquiry>();

    public DbSet<InquiryNote> InquiryNotes => Set<InquiryNote>();

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SoniDbContext).Assembly);
    }
}