using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Infrastructure.Persistence.Configurations;

public class InquiryConfiguration : IEntityTypeConfiguration<Inquiry>
{
    public void Configure(EntityTypeBuilder<Inquiry> builder)
    {
        builder.ToTable("inquiries", table =>
        {
            table.HasCheckConstraint(
                "ck_inquiries_phone_format",
                "phone ~ '^\\+[1-9][0-9]{9,14}$'");

            table.HasCheckConstraint(
                "ck_inquiries_team_size",
                "team_size IS NULL OR team_size > 0");

            table.HasCheckConstraint(
                "ck_inquiries_status",
                "status IN ('New', 'Contacted', 'Qualified', 'SiteVisitScheduled', 'Won', 'Lost')");

            table.HasCheckConstraint(
                "ck_inquiries_source",
                "source IN ('WebForm', 'Calculator', 'Quote', 'SiteVisit', 'WhatsApp', 'Call')");
        });

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(i => i.PropertyId)
            .HasColumnName("property_id");

        builder.Property(i => i.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(i => i.Email)
            .HasColumnName("email")
            .HasMaxLength(150);

        builder.Property(i => i.Message)
            .HasColumnName("message")
            .HasColumnType("text");

        builder.Property(i => i.TeamSize)
            .HasColumnName("team_size");

        builder.Property(i => i.BudgetMax)
            .HasColumnName("budget_max")
            .HasPrecision(12, 2);

        builder.Property(i => i.PreferredVisitAt)
            .HasColumnName("preferred_visit_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.Source)
            .HasColumnName("source")
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(InquirySource.WebForm)
            .IsRequired();

        builder.Property(i => i.UtmSource)
            .HasColumnName("utm_source")
            .HasMaxLength(100);

        builder.Property(i => i.UtmMedium)
            .HasColumnName("utm_medium")
            .HasMaxLength(100);

        builder.Property(i => i.UtmCampaign)
            .HasColumnName("utm_campaign")
            .HasMaxLength(100);

        builder.Property(i => i.IpHash)
            .HasColumnName("ip_hash")
            .HasMaxLength(64);

        builder.Property(i => i.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(InquiryStatus.New)
            .IsRequired();

        builder.Property(i => i.AssignedTo)
            .HasColumnName("assigned_to");

        builder.Property(i => i.ContactedAt)
            .HasColumnName("contacted_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(i => i.SubmittedAt)
            .HasColumnName("submitted_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(i => i.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne(i => i.Property)
            .WithMany()
            .HasForeignKey(i => i.PropertyId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(i => i.PropertyId)
            .HasDatabaseName("ix_inquiries_property_id");

        builder.HasIndex(i => i.Status)
            .HasDatabaseName("ix_inquiries_status");

        builder.HasIndex(i => i.SubmittedAt)
            .HasDatabaseName("ix_inquiries_submitted_at");
    }
}