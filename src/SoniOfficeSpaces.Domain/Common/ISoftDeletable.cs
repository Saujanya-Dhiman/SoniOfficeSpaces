using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Domain.Common;

public interface ISoftDeletable
{
    DateTime? DeletedAt { get; set; }

}
