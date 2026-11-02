using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Domain.Enums;
public enum FurnishingType
{
    FullyFurnished = 1,
    SemiFurnished = 2,
    Unfurnished = 3
}

public enum MediaType
{
    Image = 1,
    Video = 2
}

public enum InquiryStatus
{
    New = 1,
    Contacted = 2,
    Qualified = 3,
    SiteVisitScheduled = 4,
    Won = 5,
    Lost = 6
}

public enum InquirySource
{
    WebForm = 1,
    Calculator = 2,
    Quote = 3,
    SiteVisit = 4,
    WhatsApp = 5,
    Call = 6
}

public enum AdminRole
{
    Admin = 1,
    Sales = 2
}
