using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SenaiHub.Domains;

namespace SenaiHub.Contexts;

public partial class SenaiHubContext : DbContext
{
    public SenaiHubContext()
    {
    }

    public SenaiHubContext(DbContextOptions<SenaiHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<Projetos> Projetos { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuario { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=SenaiHub;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.CategoriaID).HasName("PK__Categori__F353C1C541C71DF7");

            entity.Property(e => e.CategoriaID).ValueGeneratedNever();
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Projetos>(entity =>
        {
            entity.HasKey(e => e.ProjetoID).HasName("PK__Projetos__F7594DFD49C7B33E");

            entity.Property(e => e.ProjetoID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Descricao).IsUnicode(false);
            entity.Property(e => e.NomeProjeto)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Categoria).WithMany(p => p.Projetos)
                .HasForeignKey(d => d.CategoriaID)
                .HasConstraintName("FK__Projetos__Catego__5441852A");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Projetos)
                .HasForeignKey(d => d.UsuarioID)
                .HasConstraintName("FK__Projetos__Usuari__534D60F1");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.TipoUsuarioID).HasName("PK__TipoUsua__7F22C702DFC1D44F");

            entity.Property(e => e.TipoUsuarioID).ValueGeneratedNever();
            entity.Property(e => e.NomeTipo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioID).HasName("PK__Usuario__2B3DE79850ADDCEB");

            entity.Property(e => e.UsuarioID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NomeUsuario)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha).HasMaxLength(32);

            entity.HasOne(d => d.TipoUsuario).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.TipoUsuarioID)
                .HasConstraintName("FK__Usuario__TipoUsu__4D94879B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
