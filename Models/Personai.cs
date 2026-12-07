using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

[Index("UsuarioId", Name = "UQ__Personai__2B3DE7B9BF1545EB", IsUnique = true)]
[Index("Cref", Name = "UQ__Personai__AD7150F6E027FC3D", IsUnique = true)]
public partial class Personai
{
    [Key]
    public int PersonalId { get; set; }

    public string UsuarioId { get; set; } = null!;

    [StringLength(120)]
    public string Nome { get; set; } = null!;

    [StringLength(20)]
    public string Cref { get; set; } = null!;

    [StringLength(100)]
    public string? Especialidade { get; set; }

    public bool? Ativo { get; set; }

    [InverseProperty("Personal")]
    public virtual ICollection<FichasTreino> FichasTreinos { get; set; } = new List<FichasTreino>();

    [InverseProperty("Personal")]
    public virtual ICollection<PersonalAluno> PersonalAlunos { get; set; } = new List<PersonalAluno>();
}
