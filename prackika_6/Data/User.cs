using System;
using System.Collections.Generic;

namespace prackika_6.Data;

public partial class User
{
    public int IdUser { get; set; }

    public string? FullName { get; set; }

    public string? PhoneNum { get; set; }

    public string? Description { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();

    public virtual Role Role { get; set; } = null!;
}
