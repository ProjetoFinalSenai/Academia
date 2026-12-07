using System.ComponentModel.DataAnnotations;

namespace Academia.ViewModels;

public class AlunoCadastroViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe seu CPF.")]
    [StringLength(11, MinimumLength = 11,
        ErrorMessage = "O CPF deve conter 11 números.")]
    public string Cpf { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefone { get; set; }

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe uma senha.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme sua senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não coincidem.")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione um plano.")]
    public int PlanoId { get; set; }
}