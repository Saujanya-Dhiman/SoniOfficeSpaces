using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Domain.Entities;

public class InquiryNote
{
    public Guid Id { get; set; }

    public Guid InquiryId { get; set; }

    public Guid? AdminUserId { get; set; }

    public string Note { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public Inquiry Inquiry { get; set; } = null!;
}
