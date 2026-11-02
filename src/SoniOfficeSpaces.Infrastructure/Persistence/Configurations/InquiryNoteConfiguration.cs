using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Infrastructure.Persistence.Configurations;

public class InquiryNoteConfiguration : IEntityTypeConfiguration<InquiryNote>
{
    public void Configure(EntityTypeBuilder<InquiryNote> builder)
    {
        builder.ToTable("inquiry_notes");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(n => n.InquiryId)
            .HasColumnName("inquiry_id")
            .IsRequired();

        builder.Property(n => n.AdminUserId)
            .HasColumnName("admin_user_id")
            .IsRequired(false);

        builder.Property(n => n.Note)
            .HasColumnName("note")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(n => n.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne(n => n.Inquiry)
            .WithMany()
            .HasForeignKey(n => n.InquiryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => n.InquiryId)
            .HasDatabaseName("ix_inquiry_notes_inquiry_id");
    }
}