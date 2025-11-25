using System;
using System.Collections.Generic;

namespace _241103050_alparslan_gülsever.Models;

public partial class Masalar
{
    public int Id { get; set; }

    public string MasaAdi { get; set; } = null!;

    public virtual ICollection<Hesaplar> Hesaplars { get; set; } = new List<Hesaplar>();
}
