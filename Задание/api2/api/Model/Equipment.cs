using System;
using System.Collections.Generic;

namespace api.Model;

public partial class Equipment
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int CurrentStateId { get; set; }

    public virtual ICollection<Accident> Accidents { get; set; } = new List<Accident>();

    public virtual State CurrentState { get; set; } = null!;

    public virtual ICollection<EventLog> EventLogs { get; set; } = new List<EventLog>();
}
