using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Application.Models;

public class PropertyListResponse
{
    public Guid Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public int? AreaSqFt { get; set; }

    public int SeatingCapacity { get; set; }

    public decimal PricePerMonth { get; set; }

    public decimal MaintenanceCharges { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsAvailable { get; set; }

    public string? CoverImageUrl { get; set; }
}
