using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Common;
using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Domain.Entities;

public class Property : BaseEntity, ISoftDeletable
{
    public string Slug { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;

    public string? AddressLine { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public string City { get; set; } = "Mohali";

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public FurnishingType FurnishingType { get; set; }

    public int? AreaSqFt { get; set; }

    public int SeatingCapacity { get; set; }

    public decimal PricePerMonth { get; set; }

    public decimal PricePerSeat { get; private set; }

    public decimal MaintenanceCharges { get; set; }

    public decimal? SecurityDeposit { get; set; }

    public short MinLeaseMonths { get; set; } = 11;

    public bool IsAvailable { get; set; } = true;

    public bool IsFeatured { get; set; }

    public int DisplayOrder { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }


    public DateTime? DeletedAt { get; set; }

    public ICollection<PropertyAmenity> PropertyAmenities { get; set; }
    = new List<PropertyAmenity>();

    public ICollection<PropertyMedia> Media { get; set; }
        = new List<PropertyMedia>();
}
