
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Infrastructure.Persistence.Configurations;

public class PropertyMediaConfiguration : IEntityTypeConfiguration<PropertyMedia>
{
    public void Configure(EntityTypeBuilder<PropertyMedia> builder)
    {
        builder.ToTable("property_media", table =>
        {
            table.HasCheckConstraint(
                "ck_property_media_media_type",
                "media_type IN ('Image', 'Video')");

            table.HasCheckConstraint(
                "ck_property_media_cover_image_type",
                "is_cover_image = FALSE OR media_type = 'Image'");
        });

        builder.HasKey(pm => pm.Id);

        builder.Property(pm => pm.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(pm => pm.PropertyId)
            .HasColumnName("property_id")
            .IsRequired();

        builder.Property(pm => pm.MediaType)
            .HasColumnName("media_type")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(pm => pm.MediaUrl)
            .HasColumnName("media_url")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(pm => pm.AltText)
            .HasColumnName("alt_text")
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(pm => pm.SortOrder)
            .HasColumnName("sort_order")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(pm => pm.IsCoverImage)
            .HasColumnName("is_cover_image")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(pm => pm.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne(pm => pm.Property)
            .WithMany(p => p.Media)
            .HasForeignKey(pm => pm.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pm => pm.PropertyId)
            .HasDatabaseName("ix_property_media_property_id");

        builder.HasIndex(pm => pm.PropertyId)
            .IsUnique()
            .HasFilter("is_cover_image = TRUE")
            .HasDatabaseName("ux_property_media_one_cover_per_property");
    }
}
