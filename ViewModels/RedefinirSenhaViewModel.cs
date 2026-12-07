using System.ComponentModel.DataAnnotations;

namespace Academia.ViewModels;

public class RedefinirSenhaViewModel
{
    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public string? Email { get; set; }

    [Required(ErrorMessage = "Informe a nova senha.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string NovaSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a nova senha.")]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não coincidem.")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;
}