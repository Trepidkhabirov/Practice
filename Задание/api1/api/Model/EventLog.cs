using System;
using System.Collections.Generic;

namespace api.Model;

public partial class EventLog
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }

    public string EventType { get; set; } = null!;

    public int? OldStateId { get; set; }

    public int? NewStateId { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public int UserId { get; set; }

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual State? NewState { get; set; }

    public virtual State? OldState { get; set; }

    public virtual User User { get; set; } = null!;
}
