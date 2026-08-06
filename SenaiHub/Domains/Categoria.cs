using System;
using System.Collections.Generic;

namespace SenaiHub.Domains;

public partial class Categoria
{
    public int CategoriaID { get; set; }

    public string? NomeCategoria { get; set; }

    public virtual ICollection<Projetos> Projetos { get; set; } = new List<Projetos>();
}
