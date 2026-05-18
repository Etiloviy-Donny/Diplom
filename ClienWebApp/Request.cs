using System;
using System.Collections.Generic;

namespace ClienWebApp;

public partial class Request
{
    public int IdRequest { get; set; }

    public DateTime RequestDate { get; set; }

    public string Address { get; set; } = null!;

    public string TelephoneNumber { get; set; } = null!;

    public int? IdUser { get; set; }

    public int CountersNumber { get; set; }

    public string? Comment { get; set; }

    public string? Master { get; set; }

    public string Status { get; set; } = null!;

    public virtual User? IdUserNavigation { get; set; }
}
