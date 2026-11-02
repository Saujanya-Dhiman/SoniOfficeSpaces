using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Domain.Entities;

public class Amenity
{
    public short Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Icon { get; set; }
}
