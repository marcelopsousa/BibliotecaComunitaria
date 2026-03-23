using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;

[Index("LivroId", Name = "IX_Emprestimos_LivroId")]
public partial class EmprestimoEntity
{
    [Key]
    public Guid Id { get; set; }

    public Guid LivroId { get; set; }

    public DateTime DataEmprestimo { get; set; }

    public DateTime? DataDevolucao { get; set; }

    public int Status { get; set; }

    [ForeignKey("LivroId")]
    [InverseProperty("Emprestimos")]
    public virtual LivroEntity Livro { get; set; } = null!;
}
