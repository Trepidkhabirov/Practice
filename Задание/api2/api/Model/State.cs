using System;
using System.Collections.Generic;

namespace api.Model;

public partial class State
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<EventLog> EventLogNewStates { get; set; } = new List<EventLog>();

    public virtual ICollection<EventLog> EventLogOldStates { get; set; } = new List<EventLog>();
}
