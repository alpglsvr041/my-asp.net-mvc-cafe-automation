using System;
using System.Collections.Generic;

namespace _241103050_alparslan_gülsever.Models;

public partial class Hesaplar
{
    public int Id { get; set; }

    public int? MasaId { get; set; }

    public decimal? ToplamTutar { get; set; }

    public virtual Masalar? Masa { get; set; }
}
