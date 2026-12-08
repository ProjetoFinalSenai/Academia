
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academia.ViewModels;

public class FichaTreinoViewModel
{
    public int FichaId { get; set; }

    [Required(ErrorMessage = "Selecione um aluno.")]
    public int AlunoId { get; set; }

    public int PersonalId { get; set; }

    [Required(ErrorMessage = "Informe o título da ficha.")]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    public string? NomeAluno { get; set; }
    public string? NomePersonal { get; set; }
    public DateTime? DataCriacao { get; set; }
    public bool? Ativa { get; set; }

    public List<SelectListItem> AlunosDisponiveis { get; set; } = new();
    public List<SelectListItem> PersonaisDisponiveis { get; set; } = new();
    public List<SelectListItem> ExerciciosDisponiveis { get; set; } = new();

    public List<DiaTreinoViewModel> Dias { get; set; } = new();
}

public class DiaTreinoViewModel
{
    [Required(ErrorMessage = "Informe o nome do dia de treino.")]
    public string Nome { get; set; } = string.Empty;

    public int Ordem { get; set; }

    public List<ExercicioTreinoViewModel> Exercicios { get; set; } = new();
}

public class ExercicioTreinoViewModel
{
    [Required(ErrorMessage = "Selecione um exercício.")]
    public int ExercicioId { get; set; }

    [Range(1, 30, ErrorMessage = "Informe uma quantidade válida de séries.")]
    public int Series { get; set; } = 3;

    [Required]
    [StringLength(50)]
    public string Repeticoes { get; set; } = "12";

    [Range(0, 1000)]
    public decimal? CargaKg { get; set; }

    [Range(0, 3600)]
    public int? IntervaloSegundos { get; set; } = 60;
}
