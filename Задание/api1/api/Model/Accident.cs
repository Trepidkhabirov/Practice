using System;
using System.Collections.Generic;

namespace api.Model;

public partial class Accident
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }

    public string Description { get; set; } = null!;

    public string Severity { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime RegisteredAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int RegisteredBy { get; set; }

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual User RegisteredByNavigation { get; set; } = null!;
}
