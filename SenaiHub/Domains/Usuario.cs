using System;
using System.Collections.Generic;

namespace SenaiHub.Domains;

public partial class Usuario
{
    public Guid UsuarioID { get; set; }

    public string? NomeUsuario { get; set; }

    public string? Email { get; set; }

    public byte[]? Senha { get; set; }

    public int? TipoUsuarioID { get; set; }

    public virtual ICollection<Projetos> Projetos { get; set; } = new List<Projetos>();

    public virtual TipoUsuario? TipoUsuario { get; set; }
}
