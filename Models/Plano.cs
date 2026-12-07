using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

public partial class Plano
{
    [Key]
    public int PlanoId { get; set; }

    [StringLength(80)]
    public string Nome { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal ValorMensal { get; set; }

    public int DuracaoMeses { get; set; }

    public bool? Ativo { get; set; }

    [InverseProperty("Plano")]
    public virtual ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
}
