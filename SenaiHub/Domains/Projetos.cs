using System;
using System.Collections.Generic;

namespace SenaiHub.Domains;

public partial class Projetos
{
    public Guid ProjetoID { get; set; }

    public string? NomeProjeto { get; set; }

    public string? Descricao { get; set; }

    public byte[]? Imagem { get; set; }

    public Guid? UsuarioID { get; set; }

    public int? CategoriaID { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
