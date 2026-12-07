using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

[PrimaryKey("PersonalId", "AlunoId")]
public partial class PersonalAluno
{
    [Key]
    public int PersonalId { get; set; }

    [Key]
    public int AlunoId { get; set; }

    public bool? Ativo { get; set; }

    [ForeignKey("AlunoId")]
    [InverseProperty("PersonalAlunos")]
    public virtual Aluno Aluno { get; set; } = null!;

    [InverseProperty("PersonalAluno")]
    public virtual ICollection<FichasTreino> FichasTreinos { get; set; } = new List<FichasTreino>();

    [ForeignKey("PersonalId")]
    [InverseProperty("PersonalAlunos")]
    public virtual Personal Personal { get; set; } = null!;
}
