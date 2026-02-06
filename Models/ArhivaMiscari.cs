using System;
using System.Collections.Generic;

namespace FlyWay.API.Models;

public partial class ArhivaMiscari
{
    public int Id { get; set; }

    public long Awb { get; set; }

    public string IdEfectuator { get; set; } = null!;

    public int IdMiscare { get; set; }

    public DateTime DataOra { get; set; }
}
