using System;
using System.Collections.Generic;

namespace FlyWay.API.Models;

public partial class User
{
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public sbyte IsAdmin { get; set; }

    public sbyte IsActive { get; set; }

    public virtual ICollection<Colet> Colets { get; set; } = new List<Colet>();

    public virtual ICollection<Miscari> Miscaris { get; set; } = new List<Miscari>();
}
