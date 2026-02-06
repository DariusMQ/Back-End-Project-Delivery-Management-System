using System;
using System.Collections.Generic;

namespace FlyWay.API.Models;

public partial class TipMiscare
{
    public int IdTipMiscare { get; set; }

    public string Denumire { get; set; } = null!;

    public virtual ICollection<Miscari> Miscaris { get; set; } = new List<Miscari>();
}
