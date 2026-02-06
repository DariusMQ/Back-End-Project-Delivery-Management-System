using System;
using System.Collections.Generic;

namespace FlyWay.API.Models;

public partial class Colet
{
    public long Awb { get; set; }

    public string ExpeditorNume { get; set; } = null!;

    public string ExpeditorCnp { get; set; } = null!;

    public string ExpeditorAdresa { get; set; } = null!;

    public string ExpeditorTelefon { get; set; } = null!;

    public string DestinatarNume { get; set; } = null!;

    public string DestinatarCnp { get; set; } = null!;

    public string DestinatarAdresa { get; set; } = null!;

    public string DestinatarTelefon { get; set; } = null!;

    public decimal Pret { get; set; }

    public decimal Greutate { get; set; }

    public string Descriere { get; set; } = null!;

    public sbyte Fragil { get; set; }

    public string? IdCurier { get; set; }

    public short Status { get; set; }

    public virtual User? IdCurierNavigation { get; set; }

    public virtual ICollection<Miscari> Miscaris { get; set; } = new List<Miscari>();
}
