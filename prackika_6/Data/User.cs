using System;
using System.Collections.Generic;

namespace prackika_6.Data;

public partial class User
{
    public int IdUser { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNum { get; set; } = null!;

    public string? Description { get; set; }

    public int RoleId { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
