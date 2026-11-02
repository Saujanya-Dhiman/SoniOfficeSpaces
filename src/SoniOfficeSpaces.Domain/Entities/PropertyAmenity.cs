using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Domain.Entities;

public class PropertyAmenity
{
    public Guid PropertyId { get; set; }

    public short AmenityId { get; set; }

    public Property Property { get; set; } = null!;

    public Amenity Amenity { get; set; } = null!;
}
