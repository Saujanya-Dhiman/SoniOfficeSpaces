using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Domain.Entities;

public class Inquiry
{
    public Guid Id { get; set; }

    public Guid? PropertyId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Message { get; set; }

    public short? TeamSize { get; set; }

    public decimal? BudgetMax { get; set; }

    public DateTime? PreferredVisitAt { get; set; }

    public InquirySource Source { get; set; } = InquirySource.WebForm;

    public string? UtmSource { get; set; }

    public string? UtmMedium { get; set; }

    public string? UtmCampaign { get; set; }

    public string? IpHash { get; set; }

    public InquiryStatus Status { get; set; } = InquiryStatus.New;

    public Guid? AssignedTo { get; set; }

    public DateTime? ContactedAt { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Property? Property { get; set; }
}
