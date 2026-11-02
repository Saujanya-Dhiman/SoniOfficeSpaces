
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Infrastructure.Persistence.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(p => p.Slug)
            .HasColumnName("slug")
            .HasMaxLength(220)
            .IsRequired();

        builder.HasIndex(p => p.Slug)
            .IsUnique()
            .HasDatabaseName("ux_properties_slug");

        builder.Property(p => p.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(p => p.Sector)
            .HasColumnName("sector")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.AddressLine)
            .HasColumnName("address_line")
            .HasMaxLength(300);

        builder.Property(p => p.City)
            .HasColumnName("city")
            .HasMaxLength(100)
            .HasDefaultValue("Mohali")
            .IsRequired();

        builder.Property(p => p.Latitude)
            .HasColumnName("latitude")
            .HasPrecision(9, 6);

        builder.Property(p => p.Longitude)
            .HasColumnName("longitude")
            .HasPrecision(9, 6);

        builder.Property(p => p.FurnishingType)
            .HasColumnName("furnishing_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.AreaSqFt)
            .HasColumnName("area_sqft");

        builder.Property(p => p.SeatingCapacity)
            .HasColumnName("seating_capacity")
            .IsRequired();

        builder.Property(p => p.PricePerMonth)
            .HasColumnName("price_per_month")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(p => p.PricePerSeat)
            .HasColumnName("price_per_seat")
            .HasPrecision(12, 2)
            .HasComputedColumnSql(
                "round(price_per_month / seating_capacity, 2)",
                stored: true);

        builder.Property(p => p.MaintenanceCharges)
            .HasColumnName("maintenance_charges")
            .HasPrecision(12, 2)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(p => p.SecurityDeposit)
            .HasColumnName("security_deposit")
            .HasPrecision(12, 2);

        builder.Property(p => p.MinLeaseMonths)
            .HasColumnName("min_lease_months")
            .HasDefaultValue((short)11)
            .IsRequired();

        builder.Property(p => p.IsAvailable)
            .HasColumnName("is_available")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(p => p.IsFeatured)
            .HasColumnName("is_featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(p => p.DisplayOrder)
            .HasColumnName("display_order")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(p => p.CreatedBy)
            .HasColumnName("created_by");

        builder.Property(p => p.UpdatedBy)
            .HasColumnName("updated_by");

        builder.Property(p => p.DeletedAt)
            .HasColumnName("deleted_at")
            .HasColumnType("timestamp with time zone");

        // Automatically exclude soft-deleted properties from normal queries.
        builder.HasQueryFilter(p => p.DeletedAt == null);
    }
}
