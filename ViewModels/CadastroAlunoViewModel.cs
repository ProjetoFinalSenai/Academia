
using System.ComponentModel.DataAnnotations;

namespace Academia.ViewModels;

public class CadastroAlunoViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe seu CPF.")]
    [StringLength(11, MinimumLength = 11)]
    public string Cpf { get; set; } = string.Empty;

    public string? Telefone { get; set; }

    [Required(ErrorMessage = "Selecione um plano.")]
    public int PlanoId { get; set; }

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe uma senha.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme sua senha.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não coincidem.")]
    public string ConfirmarSenha { get; set; } = string.Empty;
}
