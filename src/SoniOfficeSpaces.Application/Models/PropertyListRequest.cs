using System;
using System.Collections.Generic;
using System.Text;

using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Application.Models;

public class PropertyListRequest
{
    public string? Search { get; set; }

    public string? Sector { get; set; }

    public FurnishingType? FurnishingType { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 12;
}