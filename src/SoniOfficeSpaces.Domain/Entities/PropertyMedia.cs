using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Domain.Entities;

public class PropertyMedia
{
    public Guid Id { get; set; }

    public Guid PropertyId { get; set; }

    public MediaType MediaType { get; set; }

    public string MediaUrl { get; set; } = string.Empty;

    public string? AltText { get; set; }

    public int SortOrder { get; set; }

    public bool IsCoverImage { get; set; }

    public DateTime CreatedAt { get; set; }

    public Property Property { get; set; } = null!;
}
