using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

public partial class FichaExercicio
{
    [Key]
    public int FichaExercicioId { get; set; }

    public int DiaTreinoId { get; set; }

    public int ExercicioId { get; set; }

    public int Series { get; set; }

    [StringLength(30)]
    public string Repeticoes { get; set; } = null!;

    [Column(TypeName = "decimal(7, 2)")]
    public decimal? CargaKg { get; set; }

    public int? IntervaloSegundos { get; set; }

    [ForeignKey("DiaTreinoId")]
    [InverseProperty("FichaExercicios")]
    public virtual DiasTreino DiaTreino { get; set; } = null!;

    [ForeignKey("ExercicioId")]
    [InverseProperty("FichaExercicios")]
    public virtual Exercicio Exercicio { get; set; } = null!;
}
