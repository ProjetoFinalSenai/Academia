using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

public partial class Exercicio
{
    [Key]
    public int ExercicioId { get; set; }

    [StringLength(100)]
    public string Nome { get; set; } = null!;

    [StringLength(60)]
    public string GrupoMuscular { get; set; } = null!;

    [StringLength(300)]
    public string? Descricao { get; set; }

    public bool? Ativo { get; set; }

    [InverseProperty("Exercicio")]
    public virtual ICollection<FichaExercicio> FichaExercicios { get; set; } = new List<FichaExercicio>();
}
