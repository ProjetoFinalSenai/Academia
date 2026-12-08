
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academia.ViewModels;

public class PersonalAlunoViewModel
{
    public int PersonalId { get; set; }

    [Required(ErrorMessage = "Selecione um aluno.")]
    public int AlunoId { get; set; }

    public string? NomePersonal { get; set; }

    public string? NomeAluno { get; set; }

    public bool? Ativo { get; set; }

    public List<SelectListItem> PersonaisDisponiveis { get; set; } = new();

    public List<SelectListItem> AlunosDisponiveis { get; set; } = new();
}
