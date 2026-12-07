using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

[Table("FichasTreino")]
public partial class FichasTreino
{
    [Key]
    public int FichaId { get; set; }

    public int AlunoId { get; set; }

    public int PersonalId { get; set; }

    [StringLength(450)]
    public string CriadoPorUsuarioId { get; set; } = null!;

    [StringLength(100)]
    public string Titulo { get; set; } = null!;

    public DateTime? DataCriacao { get; set; }

    public bool? Ativa { get; set; }

    [ForeignKey("AlunoId")]
    [InverseProperty("FichasTreinos")]
    public virtual Aluno Aluno { get; set; } = null!;

    [InverseProperty("Ficha")]
    public virtual ICollection<DiasTreino> DiasTreinos { get; set; } = new List<DiasTreino>();

    [ForeignKey("PersonalId")]
    [InverseProperty("FichasTreinos")]
    public virtual Personal Personal { get; set; } = null!;

    [ForeignKey("PersonalId, AlunoId")]
    [InverseProperty("FichasTreinos")]
    public virtual PersonalAluno PersonalAluno { get; set; } = null!;
}
