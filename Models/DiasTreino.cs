using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Academia.Models;

[Table("DiasTreino")]
public partial class DiasTreino
{
    [Key]
    public int DiaTreinoId { get; set; }

    public int FichaId { get; set; }

    [StringLength(50)]
    public string Nome { get; set; } = null!;

    public int Ordem { get; set; }

    [ForeignKey("FichaId")]
    [InverseProperty("DiasTreinos")]
    public virtual FichasTreino Ficha { get; set; } = null!;

    [InverseProperty("DiaTreino")]
    public virtual ICollection<FichaExercicio> FichaExercicios { get; set; } = new List<FichaExercicio>();
}
