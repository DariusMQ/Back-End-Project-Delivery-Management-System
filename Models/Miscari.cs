using System;
using System.Collections.Generic;

namespace FlyWay.API.Models;

public partial class Miscari
{
    public int Id { get; set; }

    public long Awb { get; set; }

    public string IdCurier { get; set; } = null!;

    public int IdTipMiscare { get; set; }

    public DateTime DataOra { get; set; }

    public virtual Colet AwbNavigation { get; set; } = null!;

    public virtual User IdCurierNavigation { get; set; } = null!;

    public virtual TipMiscare IdTipMiscareNavigation { get; set; } = null!;
}
