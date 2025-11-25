using System;
using System.Collections.Generic;

namespace _241103050_alparslan_gülsever.Models;

public partial class Menuler
{
    public int Id { get; set; }

    public string UrunAdi { get; set; } = null!;

    public decimal Fiyat { get; set; }
}
