using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Application.Models;

public class CreateInquiryRequest
{
    public Guid? PropertyId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Message { get; set; }

    public short? TeamSize { get; set; }

    public decimal? BudgetMax { get; set; }

    public DateTime? PreferredVisitAt { get; set; }
}
