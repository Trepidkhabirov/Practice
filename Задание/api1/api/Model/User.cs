using System;
using System.Collections.Generic;

namespace api.Model;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int RoleId { get; set; }

    public virtual ICollection<Accident> Accidents { get; set; } = new List<Accident>();

    public virtual ICollection<EventLog> EventLogs { get; set; } = new List<EventLog>();

    public virtual Role Role { get; set; } = null!;
}
