using System;
using System.Collections.Generic;

namespace ClienWebApp;

public partial class VwRequestsWithUserPhone
{
    public int IdRequest { get; set; }

    public DateTime RequestDate { get; set; }

    public string Address { get; set; } = null!;

    public string UserPhone { get; set; } = null!;

    public int CountersNumber { get; set; }

    public string? Comment { get; set; }

    public string? Master { get; set; }

    public string Status { get; set; } = null!;
}
