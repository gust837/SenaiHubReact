using System;
using System.Collections.Generic;

namespace SenaiHub.Domains;

public partial class TipoUsuario
{
    public int TipoUsuarioID { get; set; }

    public string? NomeTipo { get; set; }

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
