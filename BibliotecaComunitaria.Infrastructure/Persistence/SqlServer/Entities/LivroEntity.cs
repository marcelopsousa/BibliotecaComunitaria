using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;

public partial class LivroEntity
{
    [Key]
    public Guid Id { get; set; }

    [StringLength(200)]
    public string Titulo { get; set; } = null!;

    [StringLength(150)]
    public string Autor { get; set; } = null!;

    public int AnoPublicacao { get; set; }

    public int QuantidadeDisponivel { get; set; }

    [InverseProperty("Livro")]
    public virtual ICollection<EmprestimoEntity> Emprestimos { get; set; } = new List<EmprestimoEntity>();
}
