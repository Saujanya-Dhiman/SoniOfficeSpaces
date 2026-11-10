
using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Application.Models;

public class CreatePropertyRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;

    public string? AddressLine { get; set; }

    public string City { get; set; } = "Mohali";

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public FurnishingType FurnishingType { get; set; }

    public int? AreaSqFt { get; set; }

    public int SeatingCapacity { get; set; }

    public decimal PricePerMonth { get; set; }

    public decimal MaintenanceCharges { get; set; }

    public decimal? SecurityDeposit { get; set; }

    public short MinLeaseMonths { get; set; } = 11;

    public bool IsAvailable { get; set; } = true;

    public bool IsFeatured { get; set; }

    public int DisplayOrder { get; set; }

    public string? GoogleMapsUrl { get; set; }
}
