using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

[Index("UsuarioId", Name = "UQ__Alunos__2B3DE7B9FD5DED97", IsUnique = true)]
[Index("Cpf", Name = "UQ__Alunos__C1FF9309100E2C31", IsUnique = true)]
public partial class Aluno
{
    [Key]
    public int AlunoId { get; set; }

    public string UsuarioId { get; set; } = null!;

    [StringLength(120)]
    public string Nome { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string Cpf { get; set; } = null!;

    [StringLength(20)]
    public string? Telefone { get; set; }

    public int PlanoId { get; set; }

    public DateOnly? DataMatricula { get; set; }

    public bool? Ativo { get; set; }

    [InverseProperty("Aluno")]
    public virtual ICollection<FichasTreino> FichasTreinos { get; set; } = new List<FichasTreino>();

    [InverseProperty("Aluno")]
    public virtual ICollection<PersonalAluno> PersonalAlunos { get; set; } = new List<PersonalAluno>();

    [ForeignKey("PlanoId")]
    [InverseProperty("Alunos")]
    public virtual Plano Plano { get; set; } = null!;
}
