using System;
using System.Collections.Generic;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;

public partial class BibliotecaSqlContext : DbContext
{
    public BibliotecaSqlContext(DbContextOptions<BibliotecaSqlContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmprestimoEntity> Emprestimos { get; set; }

    public virtual DbSet<LivroEntity> Livros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmprestimoEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Emprestimos");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Livro).WithMany(p => p.Emprestimos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Emprestimos_Livros");
        });

        modelBuilder.Entity<LivroEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Livros");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
